using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using MTPLib.Structs;

namespace MTPLib
{
    public class MotionPackageAnimationProperties
    {
        /// <summary>
        /// Platform the package was extracted from.
        /// </summary>
        public MtpPlatform Platform { get; set; }

        /// <summary>
        /// Listing of all the files and their properties.
        /// </summary>
        public Dictionary<string, PropertyTuple[]> Files { get; set; } = new Dictionary<string, PropertyTuple[]>();

        /// <summary>
        /// Serialization use only.
        /// </summary>
        public MotionPackageAnimationProperties() { }

        /// <summary>
        /// Creates the properties structure from the MotionPackage.
        /// </summary>
        public MotionPackageAnimationProperties(MotionPackage package)
        {
            Platform = package.Platform;
            foreach (var entry in package.Entries)
            {
                if (entry.Tuples != null)
                    Files[entry.FileName] = entry.Tuples;
            }
        }

        public static MotionPackageAnimationProperties FromJson(string filePath) => JsonSerializer.Deserialize(File.ReadAllBytes(filePath), MotionPackageJsonContext.Default.MotionPackageAnimationProperties);
        public void ToJson(string filePath) => File.WriteAllBytes(filePath, ToJson());
        public byte[] ToJson() => JsonSerializer.SerializeToUtf8Bytes(this, MotionPackageJsonContext.Default.MotionPackageAnimationProperties);
    }

    // AOT Gaming (So we can trim without breaking everything)
    [JsonSourceGenerationOptions(WriteIndented = true)]
    [JsonSerializable(typeof(MotionPackageAnimationProperties))]
    internal partial class MotionPackageJsonContext : JsonSerializerContext { }
}
