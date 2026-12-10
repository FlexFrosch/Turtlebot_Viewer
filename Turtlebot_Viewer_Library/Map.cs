
using System.Text.Json.Serialization;

namespace Turtlebot_Viewer_Library
{
    // The Map Class
    // Usage: Represents a single map received from the FastAPI Backend
    // This class mirrors the backend class in the FastAPI, so the JSON can be easily deserialized
    // and can be used in the viewer
    public class Map
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = "";

        [JsonPropertyName("created_at")]
        public string CreatedAt { get; set; } = "";

        [JsonPropertyName("source")]
        public string Source { get; set; } = "";

        [JsonPropertyName("frame")]
        public string Frame { get; set; } = "";

        [JsonPropertyName("resolution")]
        public double Resolution { get; set; }

        [JsonPropertyName("width")]
        public int Width { get; set; }

        [JsonPropertyName("height")]
        public int Height { get; set; }

        [JsonPropertyName("origin_x")]
        public double OriginX { get; set; }

        [JsonPropertyName("origin_y")]
        public double OriginY { get; set; }

        [JsonPropertyName("origin_yaw")]
        public double OriginYaw { get; set; }

        [JsonPropertyName("data")]
        public int[] Data { get; set; } = new int[0];
    }
}
