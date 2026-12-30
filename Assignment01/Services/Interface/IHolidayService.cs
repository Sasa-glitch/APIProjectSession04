namespace Assignment04.Services.Interface
{
    public interface IHolidayService
    {
        Task<bool> IsPublicHolidayAsync(DateOnly date, CancellationToken ct = default);
    }
}
