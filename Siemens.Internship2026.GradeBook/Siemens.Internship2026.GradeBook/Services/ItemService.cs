using Siemens.Internship2026.GradeBook.DTO;
using Siemens.Internship2026.GradeBook.Interfaces;
using Siemens.Internship2026.GradeBook.Models;

namespace Siemens.Internship2026.GradeBook.Services
{
    public class ItemService : IItemService
    {
        private readonly IItemReader _repository;

        public ItemService(IItemReader repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Item>> GetTopPassingGradesAsync(int n)
        {
            var allItems = await _repository.GetAllAsync();

            var filteredGrades = allItems
                .Where(item => item.IsActive && item.Value >= 5)
                .Take(n);

            return filteredGrades;
        }

        public async Task<ItemDto?> GetItemByIdAsync(int id)
        {
            var item = await _repository.GetByIdAsync(id);
            if (item == null) return null;

            return new ItemDto(item.Id, item.Value);
        }

        public async Task<ItemStatisticsResponse> GetActiveItemsWithStatisticsAsync()
        {
            var allItems = await _repository.GetAllAsync();
            var activeItems = allItems.Where(i => i.IsActive).ToList();

            var itemDtos = activeItems.Select(i => new ItemDto(
                i.Id,
                i.Value
            )).ToList();

            var totalCount = itemDtos.Count;
            var averageValue = itemDtos.Any() ? itemDtos.Average(i => i.Value) : 0;

            return new ItemStatisticsResponse(
                Data: itemDtos,
                TotalCount: totalCount,
                AverageValue: averageValue,
                RetrievedAt: DateTime.UtcNow
            );
        }
    }
}
