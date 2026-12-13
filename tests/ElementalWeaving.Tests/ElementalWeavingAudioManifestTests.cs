using System.Text;
using System.Text.Json;
using Xunit;
namespace TheSingularityWorkshop.Experiences.ElementalWeaving.Tests;
public sealed class ElementalWeavingAudioManifestTests
{
    [Fact]
    public void Every_catalog_audio_identity_resolves_to_an_original_valid_WAV_asset()
    {
        var root = Path.Combine(AppContext.BaseDirectory, "Assets", "Audio");
        using var manifest = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "manifest.json")));
        var assets = manifest.RootElement.GetProperty("assets").EnumerateArray().ToArray();
        Assert.Equal(6, assets.Length);
        Assert.Equal(6, assets.Select(x => x.GetProperty("assetId").GetString()).Distinct(StringComparer.Ordinal).Count());
        foreach (var asset in assets)
        {
            var aspect = Enum.Parse<ElementalAspect>(asset.GetProperty("aspect").GetString()!, ignoreCase: false);
            var identity = ElementalWeavingCatalog.Get(aspect);
            Assert.Equal(identity.Audio.AssetId, asset.GetProperty("assetId").GetString());
            var path = Path.Combine(root, asset.GetProperty("file").GetString()!);
            var bytes = File.ReadAllBytes(path);
            Assert.True(bytes.Length > 44);
            Assert.Equal("RIFF", Encoding.ASCII.GetString(bytes, 0, 4));
            Assert.Equal("WAVE", Encoding.ASCII.GetString(bytes, 8, 4));
            Assert.Equal((ushort)1, BitConverter.ToUInt16(bytes, 22));
            Assert.Equal(22050, BitConverter.ToInt32(bytes, 24));
            Assert.Equal((ushort)16, BitConverter.ToUInt16(bytes, 34));
        }
    }
}
