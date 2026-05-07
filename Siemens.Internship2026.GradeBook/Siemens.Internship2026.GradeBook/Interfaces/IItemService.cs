using Siemens.Internship2026.GradeBook.DTO;
using Siemens.Internship2026.GradeBook.Models;

namespace Siemens.Internship2026.GradeBook.Interfaces
{
    public interface IItemService
    {
        Task<IEnumerable<Item>> GetTopPassingGradesAsync(int n);

        Task<ItemDto?> GetItemByIdAsync(int id);

        Task<ItemStatisticsResponse> GetActiveItemsWithStatisticsAsync();
    }
}
