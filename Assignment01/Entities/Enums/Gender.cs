using System.Text.Json.Serialization;

namespace Assignment04.Entities.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum Gender
    {
        Male = 1,
        Female
    }
}
