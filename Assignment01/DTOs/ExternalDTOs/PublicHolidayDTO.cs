namespace Assignment04.DTOs.ExternalDTOs
{
    public record PublicHolidayDTO(DateOnly Date, string Name, string[]? HolidayTypes);
}
