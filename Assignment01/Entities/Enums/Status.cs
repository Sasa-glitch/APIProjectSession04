using System.Text.Json.Serialization;

namespace Assignment04.Entities.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum Status
    {
        Scheduled = 1,
        Completed,
        Cancelled,
        No_Show
    }
}
