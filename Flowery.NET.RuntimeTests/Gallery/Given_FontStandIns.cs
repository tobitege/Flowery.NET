using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Reflection.Emit;
using Avalonia.Media;
using Avalonia.Media.Fonts;
using Avalonia.Platform;
using Flowery.NET.Gallery;
using Flowery.Skia;
using Xunit;

namespace Flowery.NET.RuntimeTests.Gallery;

/// <summary>
/// The Gallery's Noto fonts have only regular faces and Inter has no italic ones, so bold or italic text needs a
/// stand-in. Avalonia reads the bytes for one through a Skia stream that optimized code (ReadyToRun, NativeAOT, a hot
/// method) can finalize during the read, which ended the app with an access violation.
/// </summary>
public class Given_FontStandIns
{
    private static readonly Uri TestKey = new("fonts:FloweryStandInTest");
    private static readonly Uri OtherKey = new("fonts:FloweryStandInOther");
    private static readonly Uri NotoSource = new("avares://Flowery.NET.Gallery/Assets/Fonts");
    private static readonly Uri InterSource = new("avares://Avalonia.Fonts.Inter/Assets");

    [Fact]
    public void When_The_Gallery_Adds_Its_Fonts_Their_Collections_Make_Their_Stand_Ins_Themselves()
    {
        Assert.IsType<SafeEmbeddedFontCollection>(NotoFontProvider.CreateCollection());
        var inter = SafeEmbeddedFontCollection.CreateInter();
        Assert.Equal("fonts:Inter", inter.Key.ToString().TrimEnd('/'));
    }

    [Fact]
    public void When_A_Bold_Italic_Face_Is_Missing_The_Stand_In_Simulates_Both_And_Is_Kept()
    {
        var collection = new SafeEmbeddedFontCollection(TestKey, NotoSource);
        FontManager.Current.AddFontCollection(collection);
        try
        {
            Assert.True(collection.TryGetGlyphTypeface("Noto Sans", FontStyle.Normal, FontWeight.Normal, FontStretch.Normal, out var regular));
            Assert.True(collection.TryGetGlyphTypeface("Noto Sans", FontStyle.Italic, FontWeight.Bold, FontStretch.Normal, out var boldItalic));

            Assert.Equal(FontSimulations.None, regular.FontSimulations);
            Assert.Equal(FontSimulations.Bold | FontSimulations.Oblique, boldItalic.FontSimulations);
            Assert.NotSame(regular.PlatformTypeface, boldItalic.PlatformTypeface);
            Assert.Equal(regular.GlyphCount, boldItalic.GlyphCount);

            Assert.True(collection.TryGetGlyphTypeface("Noto Sans", FontStyle.Italic, FontWeight.Bold, FontStretch.Normal, out var again));
            Assert.Same(boldItalic, again);
        }
        finally
        {
            FontManager.Current.RemoveFontCollection(TestKey);
        }
    }

    [Fact]
    public void When_Inter_Is_Italic_Its_Oblique_Stand_In_Comes_From_The_Collection()
    {
        var collection = new SafeEmbeddedFontCollection(TestKey, InterSource);
        FontManager.Current.AddFontCollection(collection);
        try
        {
            Assert.True(collection.TryGetGlyphTypeface("Inter", FontStyle.Italic, FontWeight.Normal, FontStretch.Normal, out var italic));
            Assert.Equal(FontSimulations.Oblique, italic.FontSimulations);
        }
        finally
        {
            FontManager.Current.RemoveFontCollection(TestKey);
        }
    }

    [Fact]
    public void When_A_Skia_Typeface_Needs_A_Bold_Stand_In_The_Collection_Copies_The_Font_Without_Avalonias_Stream()
    {
        // Avalonia's SkiaTypeface.TryGetStream copies the whole font, 16 MB here, into a managed array; the collection
        // copies it in native memory.
        using var file = AssetLoader.Open(new Uri(NotoSource.OriginalString + "/NotoSansJP-Regular.otf"));
        var fontLength = file.Length;
        var collection = new SafeEmbeddedFontCollection(TestKey, NotoSource);
        FontManager.Current.AddFontCollection(collection);
        try
        {
            Assert.True(collection.TryGetGlyphTypeface("Noto Sans CJK JP", FontStyle.Normal, FontWeight.Normal, FontStretch.Normal, out var regular));
            Assert.Equal("Avalonia.Skia.SkiaTypeface", regular.PlatformTypeface.GetType().FullName);

            var before = GC.GetAllocatedBytesForCurrentThread();
            Assert.True(collection.TryGetGlyphTypeface("Noto Sans CJK JP", FontStyle.Normal, FontWeight.Bold, FontStretch.Normal, out var bold));
            var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

            Assert.Equal(FontSimulations.Bold, bold.FontSimulations);
            Assert.True(allocated < fontLength / 2, $"{allocated} bytes allocated for a stand-in of a font of {fontLength} bytes.");
        }
        finally
        {
            FontManager.Current.RemoveFontCollection(TestKey);
        }
    }

    [Fact]
    public void When_Another_Typeface_Needs_A_Bold_Stand_In_Avalonia_Makes_It_From_Its_Stream()
    {
        var noto = new SafeEmbeddedFontCollection(TestKey, NotoSource);
        var inter = new SafeEmbeddedFontCollection(OtherKey, InterSource);
        FontManager.Current.AddFontCollection(noto);
        FontManager.Current.AddFontCollection(inter);
        try
        {
            Assert.True(noto.TryGetGlyphTypeface("Noto Sans", FontStyle.Normal, FontWeight.Normal, FontStretch.Normal, out var regular));
            var other = new CountingTypeface(regular.PlatformTypeface);

            // The Inter collection has no Noto Sans, so the face of the test is the only one of its family there.
            Assert.True(inter.TryAddGlyphTypeface(new GlyphTypeface(other.Typeface)));
            Assert.True(inter.TryGetGlyphTypeface("Noto Sans", FontStyle.Normal, FontWeight.Bold, FontStretch.Normal, out var bold));

            Assert.Equal(FontSimulations.Bold, bold.FontSimulations);
            Assert.Equal(1, other.StreamReads);
        }
        finally
        {
            FontManager.Current.RemoveFontCollection(OtherKey);
            FontManager.Current.RemoveFontCollection(TestKey);
        }
    }

    /// <summary>
    /// A platform typeface of another kind than Avalonia.Skia's: it forwards to one and counts the reads of its stream.
    /// User code cannot implement <see cref="IPlatformTypeface"/>, whose reference assembly has a member no class can
    /// define, so <see cref="Typeface"/> is a type made at run time that forwards the interface to this object. Since
    /// Avalonia 12.2 the interface also has internal members with default bodies, which a <see cref="DispatchProxy"/>
    /// tries to implement and cannot; the type made here leaves them to their defaults.
    /// </summary>
    public sealed class CountingTypeface
    {
        private static readonly Lazy<Type> ForwardingType = new(CreateForwardingType);
        private readonly IPlatformTypeface _target;

        public CountingTypeface(IPlatformTypeface target)
        {
            _target = target;
            Typeface = (IPlatformTypeface)Activator.CreateInstance(ForwardingType.Value, this)!;
        }

        public IPlatformTypeface Typeface { get; }

        public int StreamReads { get; private set; }

        public string FamilyName => _target.FamilyName;

        public FontWeight Weight => _target.Weight;

        public FontStyle Style => _target.Style;

        public FontStretch Stretch => _target.Stretch;

        public FontSimulations FontSimulations => _target.FontSimulations;

        public bool TryGetStream([NotNullWhen(true)] out Stream? stream)
        {
            StreamReads++;
            return _target.TryGetStream(out stream);
        }

        public bool TryGetTable(OpenTypeTag tag, out ReadOnlyMemory<byte> table) => _target.TryGetTable(tag, out table);

        // The typeface belongs to the Noto collection, which disposes it.
        public void Dispose()
        {
        }

        private static Type CreateForwardingType()
        {
            var module = AssemblyBuilder.DefineDynamicAssembly(new AssemblyName("FloweryCountingTypeface"), AssemblyBuilderAccess.Run)
                .DefineDynamicModule("FloweryCountingTypeface");
            var type = module.DefineType("CountingPlatformTypeface", TypeAttributes.Public | TypeAttributes.Sealed | TypeAttributes.Class,
                typeof(object), [typeof(IPlatformTypeface)]);
            var forwarder = type.DefineField("_forwarder", typeof(CountingTypeface), FieldAttributes.Private | FieldAttributes.InitOnly);

            var constructor = type.DefineConstructor(MethodAttributes.Public, CallingConventions.Standard, [typeof(CountingTypeface)]);
            var il = constructor.GetILGenerator();
            il.Emit(OpCodes.Ldarg_0);
            il.Emit(OpCodes.Call, typeof(object).GetConstructor(Type.EmptyTypes)!);
            il.Emit(OpCodes.Ldarg_0);
            il.Emit(OpCodes.Ldarg_1);
            il.Emit(OpCodes.Stfld, forwarder);
            il.Emit(OpCodes.Ret);

            // Only the public abstract members are implemented; the internal ones keep their default bodies.
            var methods = typeof(IPlatformTypeface).GetInterfaces().Prepend(typeof(IPlatformTypeface))
                .SelectMany(contract => contract.GetMethods()).Where(method => method.IsAbstract);
            foreach (var method in methods)
            {
                var parameters = method.GetParameters().Select(parameter => parameter.ParameterType).ToArray();
                var target = typeof(CountingTypeface).GetMethod(method.Name, parameters)
                    ?? throw new MissingMethodException(nameof(CountingTypeface), method.Name);
                var implementation = type.DefineMethod($"{method.DeclaringType!.Name}.{method.Name}",
                    MethodAttributes.Private | MethodAttributes.Virtual | MethodAttributes.Final | MethodAttributes.HideBySig
                    | MethodAttributes.NewSlot, method.ReturnType, parameters);
                var body = implementation.GetILGenerator();
                body.Emit(OpCodes.Ldarg_0);
                body.Emit(OpCodes.Ldfld, forwarder);
                for (short index = 1; index <= parameters.Length; index++)
                    body.Emit(OpCodes.Ldarg, index);
                body.Emit(OpCodes.Call, target);
                body.Emit(OpCodes.Ret);
                type.DefineMethodOverride(implementation, method);
            }

            return type.CreateType();
        }
    }
}
