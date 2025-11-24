using UniversityMultiTable.Models;

namespace UniversityMultiTable.Services
{
    public interface IBaseService<T>
        where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task<T?> GetByIdFullAsync(int id);
        Task<T> AddAsync(CreateDTO createEntity);
        Task UpdateAsync(UpdateDTO updateEntity);
        Task DeleteAsync(int id);
    }
}
