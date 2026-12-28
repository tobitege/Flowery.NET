using System.Net;
using System.Text;
using Chaos.NaCl;
using Flowery.NET.DesktopUpdates;
using Xunit;

namespace Flowery.NET.Tests;

public sealed class DesktopUpdateTests
{
    [Theory]
    [InlineData("v4.2.1", "Gallery", "4.2.1.0")]
    [InlineData("v4.2.1-gallery.2", "Gallery", "4.2.1.2")]
    [InlineData("v4.2.1-photos.3", "Photos", "4.2.1.3")]
    [InlineData("v4.2.1-photos.3", "Gallery", null)]
    [InlineData("v4.2.1", "Photos", null)]
    [InlineData("v4.2.1-photos.01", "Photos", null)]
    [InlineData("v4.2.1-alpha-photos.1", "Photos", null)]
    public void ParseTagOnlyAcceptsStableReleasesOfTheSelectedApp(string tag, string app, string? expected)
        => Assert.Equal(expected, UpdateClient.ParseTag(tag, app)?.ToString());

    [Fact]
    public async Task A_Photos_Only_Update_Is_Selected_And_Verified()
    {
        var requests = new List<string>();
        var (http, client) = CreateClient(requests, tampered: false);
        using (http)
        {
            var token = TestContext.Current.CancellationToken;
            var release = Assert.IsType<UpdateRelease>(await client.CheckAsync(new Version(4, 2, 1, 1), token));
            Assert.Equal(new Version(4, 2, 1, 2), release.Version);
            Assert.EndsWith("/v4.2.1-photos.2/Flowery.Photos-Setup-4.2.1.2-arm64.exe", release.Download.AbsoluteUri);
            Assert.Contains(requests, request => request.EndsWith("/Flowery.Photos-arm64-appcast.xml", StringComparison.Ordinal));
            Assert.Null(await client.CheckAsync(new Version(4, 2, 1, 2), token));
        }
    }

    [Fact]
    public async Task A_Feed_Changed_After_Signing_Is_Rejected()
    {
        var (http, client) = CreateClient([], tampered: true);
        using (http)
        {
            var token = TestContext.Current.CancellationToken;
            var error = await Assert.ThrowsAsync<UpdateCheckException>(() => client.CheckAsync(new Version(4, 2, 0), token));
            Assert.Equal(UpdateCheckFailure.Signature, error.Failure);
        }
    }

    private static (HttpClient Http, UpdateClient Client) CreateClient(List<string> requests, bool tampered)
    {
        const string releaseList = """
            [
                {"tag_name":"v9.0.0-gallery.1","draft":false,"prerelease":false,"assets":[]},
                {"tag_name":"v4.2.1-photos.2","draft":false,"prerelease":false,"assets":[
                    {"name":"Flowery.Photos-arm64-appcast.xml"},
                    {"name":"Flowery.Photos-arm64-appcast.xml.signature"},
                    {"name":"Flowery.Photos-Setup-4.2.1.2-arm64.exe"}]}
            ]
            """;
        var seed = Convert.FromBase64String(Ed25519.GeneratePrivateKeySeed());
        var privateKey = Ed25519.ExpandedPrivateKeyFromSeed(seed);
        var installerSignature = Convert.ToBase64String(Ed25519.Sign("installer fixture"u8.ToArray(), privateKey));
        var feed = $$"""
            <rss xmlns:sparkle="http://www.andymatuschak.org/xml-namespaces/sparkle">
              <channel><item><enclosure sparkle:version="4.2.1.2" sparkle:os="windows-arm64" length="17"
                  url="https://github.com/tobitege/Flowery.NET/releases/download/v4.2.1-photos.2/Flowery.Photos-Setup-4.2.1.2-arm64.exe"
                  sparkle:signature="{{installerSignature}}" />
              </item></channel>
            </rss>
            """;
        var signedFeed = Convert.ToBase64String(Ed25519.Sign(Encoding.UTF8.GetBytes(feed), privateKey));
        var http = new HttpClient(new Handler(uri =>
        {
            requests.Add(uri.AbsoluteUri);
            if (uri.Host == "api.github.com")
                return releaseList;
            Assert.Contains("/v4.2.1-photos.2/Flowery.Photos-arm64-appcast.xml", uri.AbsoluteUri);
            if (uri.AbsolutePath.EndsWith(".signature", StringComparison.Ordinal))
                return signedFeed;
            return tampered ? feed + " " : feed;
        }));
        return (http, new UpdateClient(http, Convert.ToBase64String(Ed25519.PublicKeyFromSeed(seed)), "Photos", "arm64"));
    }

    private sealed class Handler(Func<Uri, string> respond) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(respond(request.RequestUri!)) });
    }
}
