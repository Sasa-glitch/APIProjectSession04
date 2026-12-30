
using System.Text.Json.Serialization;

namespace Assignment04.Entities.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum Title
    {
        Consultant = 1,
        Specialist,
        Resident

    }
}
