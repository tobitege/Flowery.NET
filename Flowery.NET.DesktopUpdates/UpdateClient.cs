using System.Diagnostics;
using System.Globalization;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using NetSparkleUpdater.Enums;
using NetSparkleUpdater.SignatureVerifiers;

namespace Flowery.NET.DesktopUpdates;

internal sealed record UpdateRelease(Version Version, Uri Download, long Length, string Signature);

/// <summary>Downloads the signed stable feed and NSIS payload without reflection or background update checks.</summary>
internal sealed class UpdateClient(HttpClient http, string publicKey, string product, string architecture)
{
    public static string PublicKey { get; } = ReadPublicKey();
    private const string Repository = "tobitege/Flowery.NET";
    private const long MaximumInstallerSize = 512L * 1024 * 1024;
    private static readonly XNamespace Sparkle = "http://www.andymatuschak.org/xml-namespaces/sparkle";

    private static string ReadPublicKey()
    {
        using var stream = typeof(UpdateClient).Assembly.GetManifestResourceStream("Flowery.NET.DesktopUpdates.PublicKey")
            ?? throw new InvalidOperationException("Missing update public key.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd().Trim();
    }

    public async Task<UpdateRelease?> CheckAsync(Version current, CancellationToken cancellationToken)
    {

        var feed = await FindFeedAsync(current, cancellationToken).ConfigureAwait(false);
        if (feed is null)
            return null;

        var data = await ReadMetadataAsync(feed.Value.Feed, "update feed", 1024 * 1024, cancellationToken).ConfigureAwait(false);
        var signatureBytes = await ReadMetadataAsync(new Uri(feed.Value.Feed + ".signature"), "detached feed signature", 1024, cancellationToken).ConfigureAwait(false);
        Verify(data, Encoding.UTF8.GetString(signatureBytes).Trim());

        XDocument document;
        try
        {
            using var input = new MemoryStream(data);
            using var reader = XmlReader.Create(input, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = 1024 * 1024 });
            document = XDocument.Load(reader);
        }
        catch (XmlException ex)
        {
            throw new UpdateCheckException(UpdateCheckFailure.InvalidFeed, "Update feed is not valid XML.", ex);
        }
        if (document.Root?.Name != "rss" || document.Root.Element("channel") is not { } channel)
            throw new UpdateCheckException(UpdateCheckFailure.InvalidFeed, "Update feed is missing an RSS channel.");

        var enclosure = channel.Elements("item").Elements("enclosure").SingleOrDefault()
            ?? throw new UpdateCheckException(UpdateCheckFailure.InvalidFeed, "Expected one installer in the update feed.");
        if (!Version.TryParse((string?)enclosure.Attribute(Sparkle + "version"), out var version) ||
            Normalize(version) != feed.Value.Version ||
            (string?)enclosure.Attribute(Sparkle + "os") != $"windows-{architecture}" ||
            (string?)enclosure.Attribute("url") != feed.Value.Installer.AbsoluteUri ||
            !long.TryParse((string?)enclosure.Attribute("length"), NumberStyles.None, CultureInfo.InvariantCulture, out var length) ||
            length <= 0 || length > MaximumInstallerSize)
            throw new UpdateCheckException(UpdateCheckFailure.InvalidFeed, "The signed feed does not match the selected release.");

        var signature = (string?)enclosure.Attribute(Sparkle + "signature") ?? "";
        if (!HasSignatureEncoding(signature))
            throw new UpdateCheckException(UpdateCheckFailure.InvalidFeed, "Update feed contains an invalid installer signature field.");
        return new UpdateRelease(feed.Value.Version, feed.Value.Installer, length, signature);
    }

    private async Task<(Uri Feed, Uri Installer, Version Version)?> FindFeedAsync(Version current, CancellationToken cancellationToken)
    {
        // Each published release carries its own immutable feeds. Gallery-only and Photos-only releases
        // do not become GitHub's "latest" release, so find the newest supported version for this app.
        (Uri Feed, Uri Installer, Version Version)? newest = null;
        current = Normalize(current);
        for (var page = 1; ; page++)
        {
            var uri = new Uri($"https://api.github.com/repos/{Repository}/releases?per_page=30&page={page}");
            var json = await ReadMetadataAsync(uri, "release list", 4 * 1024 * 1024, cancellationToken).ConfigureAwait(false);
            using var releases = JsonDocument.Parse(json);
            foreach (var release in releases.RootElement.EnumerateArray())
            {
                if (release.GetProperty("draft").GetBoolean() || release.GetProperty("prerelease").GetBoolean())
                    continue;
                var tag = release.GetProperty("tag_name").GetString();
                if (tag is null || ParseTag(tag, product) is not { } version || version <= current ||
                    (newest is { } existing && version <= existing.Version))
                    continue;

                var feedName = $"Flowery.{product}-{architecture}-appcast.xml";
                var installerName = $"Flowery.{product}-Setup-{version}-{architecture}.exe";
                var assets = release.GetProperty("assets").EnumerateArray()
                    .Select(asset => asset.GetProperty("name").GetString()).ToHashSet(StringComparer.Ordinal);
                if (!assets.Contains(feedName) || !assets.Contains(feedName + ".signature") || !assets.Contains(installerName))
                    continue;

                var directory = $"https://github.com/{Repository}/releases/download/{tag}/";
                newest = (new Uri(directory + feedName), new Uri(directory + installerName), version);
            }
            if (releases.RootElement.GetArrayLength() < 30)
                return newest;
        }
    }

    internal static Version? ParseTag(string tag, string product)
    {
        if (!tag.StartsWith('v'))
            return null;
        var parts = tag[1..].Split('-', 2);
        if (!Version.TryParse(parts[0], out var version) || version.Build < 0 ||
            version.Revision >= 0 || parts[0] != version.ToString(3))
            return null;
        if (parts.Length == 1)
            return product == "Gallery" ? Normalize(version) : null;

        var prefix = product.ToLowerInvariant() + ".";
        if (!parts[1].StartsWith(prefix, StringComparison.Ordinal) ||
            !int.TryParse(parts[1].AsSpan(prefix.Length), NumberStyles.None, CultureInfo.InvariantCulture, out var revision) ||
            revision <= 0 || parts[1] != prefix + revision.ToString(CultureInfo.InvariantCulture))
            return null;
        return new Version(version.Major, version.Minor, version.Build, revision);
    }

    private static Version Normalize(Version version) =>
        new(version.Major, version.Minor, version.Build, Math.Max(0, version.Revision));

    public async Task<UpdateDownload> DownloadAsync(UpdateRelease release, string stateDirectory, IProgress<double>? progress, CancellationToken cancellationToken)
    {
        UpdateDownload.CleanupAbandoned(stateDirectory);
        var download = UpdateDownload.Create(stateDirectory);
        try
        {
            var path = download.Path;
            using var response = await http.GetAsync(release.Download, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();
            if (response.Content.Headers.ContentLength is { } length && length != release.Length)
                throw new InvalidDataException("Update size mismatch.");
            await using (var source = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false))
            await using (var destination = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, true))
            {
                var buffer = new byte[81920];
                long written = 0;
                int read;
                while ((read = await source.ReadAsync(buffer, cancellationToken).ConfigureAwait(false)) != 0)
                {
                    written += read;
                    if (written > release.Length || written > MaximumInstallerSize)
                        throw new InvalidDataException("Update exceeds expected size.");
                    await destination.WriteAsync(buffer.AsMemory(0, read), cancellationToken).ConfigureAwait(false);
                    progress?.Report(100.0 * written / release.Length);
                }
                if (written != release.Length)
                    throw new InvalidDataException("Incomplete update download.");
                await destination.FlushAsync(cancellationToken).ConfigureAwait(false);
            }
            cancellationToken.ThrowIfCancellationRequested();
            await Task.Run(() => VerifyFile(path, release), cancellationToken).ConfigureAwait(false);
            cancellationToken.ThrowIfCancellationRequested();
            return download;
        }
        catch
        {
            download.Dispose();
            throw;
        }
    }

    public Process StartInstaller(string path, UpdateRelease release, int processId)
    {
        // Keep the verified executable read-only until CreateProcess has opened it.
        using var locked = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        VerifyFile(path, release);
        return Process.Start(new ProcessStartInfo(path)
        {
            UseShellExecute = false,
            Arguments = $"/S /UPDATEPID={processId.ToString(CultureInfo.InvariantCulture)} /RELAUNCH=1"
        }) ?? throw new IOException("Cannot start the update installer.");
    }

    public void VerifyFile(string path, UpdateRelease release)
    {
        if (new FileInfo(path).Length != release.Length)
            throw new InvalidDataException("Update size mismatch.");
        var verifier = new Ed25519Checker(SecurityMode.Strict, publicKey, publicKeyFile: null, readFileBeingVerifiedInChunks: true);
        if (verifier.VerifySignatureOfFile(release.Signature, path) != ValidationResult.Valid)
            throw new InvalidDataException("Update signature verification failed.");
    }

    private void Verify(byte[] bytes, string signature)
    {
        if (!HasSignatureEncoding(signature))
            throw new UpdateCheckException(UpdateCheckFailure.Signature, "Detached feed signature is malformed.");
        var verifier = new Ed25519Checker(SecurityMode.Strict, publicKey, publicKeyFile: null);
        if (verifier.VerifySignature(signature, bytes) != ValidationResult.Valid)
            throw new UpdateCheckException(UpdateCheckFailure.Signature, "Detached feed signature does not match the update feed.");
    }

    private static bool HasSignatureEncoding(string signature)
    {
        Span<byte> decoded = stackalloc byte[64];
        return Convert.TryFromBase64String(signature, decoded, out var length) && length == decoded.Length;
    }

    private async Task<byte[]> ReadMetadataAsync(Uri uri, string resource, int maximum, CancellationToken cancellationToken)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, uri);
            request.Headers.UserAgent.ParseAdd("Flowery.NET-DesktopUpdates");
            using var response = await http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();
            await using var source = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
            using var buffer = new MemoryStream();
            var block = new byte[8192];
            int read;
            while ((read = await source.ReadAsync(block, cancellationToken).ConfigureAwait(false)) != 0)
            {
                if (buffer.Length + read > maximum)
                {
                    throw new UpdateCheckException(UpdateCheckFailure.InvalidFeed, $"The {resource} exceeds its size limit.");
                }
                buffer.Write(block, 0, read);
            }
            return buffer.ToArray();
        }
        catch (HttpRequestException ex)
        {
            var detail = ex.StatusCode is { } status ? $"HTTP {(int)status}" : ex.HttpRequestError.ToString();
            throw new UpdateCheckException(UpdateCheckFailure.Http, $"Could not fetch the {resource}: {detail}.", ex);
        }
        catch (IOException ex)
        {
            var detail = ex is HttpIOException httpError ? httpError.HttpRequestError.ToString() : "response read failed";
            throw new UpdateCheckException(UpdateCheckFailure.Http, $"Could not read the {resource}: {detail}.", ex);
        }
        catch (OperationCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new UpdateCheckException(UpdateCheckFailure.Http, $"The {resource} request was interrupted or timed out.", ex);
        }
    }
}
