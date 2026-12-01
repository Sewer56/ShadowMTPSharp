using System.Text.Json.Serialization;

namespace MTPLib
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum MtpPlatform
    {
        GameCube,
        Xbox
    }

    public static class MtpPlatformExtensions
    {
        public static bool IsBigEndian(this MtpPlatform platform) => platform == MtpPlatform.GameCube;
    }
}
