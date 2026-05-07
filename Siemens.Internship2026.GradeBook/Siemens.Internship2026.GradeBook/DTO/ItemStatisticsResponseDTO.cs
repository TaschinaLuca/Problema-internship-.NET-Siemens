namespace Siemens.Internship2026.GradeBook.DTO
{
    public record ItemStatisticsResponse(
        IEnumerable<ItemDto> Data,
        int TotalCount,
        decimal AverageValue,
        DateTime RetrievedAt
    );
}
