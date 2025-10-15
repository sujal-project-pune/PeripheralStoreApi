using PeripheralStore.Api.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PeripheralStore.Api.Repositories
{
    public interface IPeripheralRepository
    {
        Task<Peripheral> AddAsync(Peripheral peripheral);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<IEnumerable<Peripheral>> GetAllAsync();
        Task<Peripheral> GetByIdAsync(int id);
        Task<Peripheral> UpdateAsync(Peripheral peripheral);
    }
}
