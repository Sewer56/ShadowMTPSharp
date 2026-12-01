using System.IO;
using System.Linq;
using MTPLib;
using Xunit;
using static MTPLibTest.TestDirectory;

namespace MTPLibTest
{
    public class Platforms
    {
        private static byte[] Shadow(MtpPlatform platform) => platform == MtpPlatform.Xbox ? Assets.Assets.ShadowXbox() : Assets.Assets.Shadow();

        [Fact]
        public void DetectsPlatform()
        {
            Assert.Equal(MtpPlatform.GameCube, MotionPackage.FromMtp(Assets.Assets.Shadow()).Platform);
            Assert.Equal(MtpPlatform.GameCube, MotionPackage.FromMtp(Assets.Assets.BkLarva()).Platform);
            Assert.Equal(MtpPlatform.Xbox, MotionPackage.FromMtp(Assets.Assets.ShadowXbox()).Platform);
        }

        [Fact]
        public void Xbox_Parses()
        {
            var package = MotionPackage.FromMtp(Assets.Assets.ShadowXbox());
            Assert.Equal(158, package.Entries.Length);
            Assert.Equal("sh_run_b", package.Entries[137].FileName);
        }

        [Theory]
        [InlineData(MtpPlatform.GameCube)]
        [InlineData(MtpPlatform.Xbox)]
        public void SameAsOriginal_Export(MtpPlatform platform)
        {
            var originalFile = Shadow(platform);
            var newFile = MotionPackage.FromMtp(originalFile).ToMtp();
            Assert.Equal(originalFile, newFile);
        }

        [Theory]
        [InlineData(MtpPlatform.GameCube)]
        [InlineData(MtpPlatform.Xbox)]
        public void SameAsOriginal_Directory(MtpPlatform platform)
        {
            var originalFile = Shadow(platform);
            var directory = InitializeDirectory(Path.GetFullPath($"Shadow{platform}Export"));

            MotionPackage.FromMtp(originalFile).ToDirectory(directory);
            var newPackage = MotionPackage.FromDirectory(directory);

            Assert.Equal(platform, newPackage.Platform);
            Assert.Equal(originalFile, newPackage.ToMtp());
        }

        [Fact]
        public void SameProperties_GameCubeAndXbox()
        {
            var gc = MotionPackage.FromMtp(Assets.Assets.Shadow());
            var xbox = MotionPackage.FromMtp(Assets.Assets.ShadowXbox());

            for (int x = 0; x < gc.Entries.Length; x++)
            {
                Assert.Equal(gc.Entries[x].FileName, xbox.Entries[x].FileName);
                Assert.Equal(gc.Entries[x].Tuples, xbox.Entries[x].Tuples);
            }
        }

        [Fact]
        public void GameCube_ToXbox()
        {
            var xboxFile = Assets.Assets.ShadowXbox();
            var gc = MotionPackage.FromMtp(Assets.Assets.Shadow());
            var xbox = MotionPackage.FromMtp(xboxFile);

            // MTNs are not converted, so use the Xbox ones
            var entries = gc.Entries.Select((x, i) => new ManagedAnimationEntry(x.FileName, xbox.Entries[i].FileData, x.Tuples)).ToArray();
            var package = new MotionPackage(entries, MtpPlatform.GameCube);

            Assert.Equal(xboxFile, package.ToMtp(MtpPlatform.Xbox));
        }
    }
}
