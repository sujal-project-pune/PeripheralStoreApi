using Microsoft.EntityFrameworkCore;
using PeripheralStore.Api.Data;
using PeripheralStore.Api.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PeripheralStore.Api.Repositories
{
    public class PeripheralRepository : IPeripheralRepository
    {
        private readonly AppDbContext _db;

        public PeripheralRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Peripheral>> GetAllAsync()
        {
            return await _db.Peripherals.AsNoTracking().ToListAsync();
        }

        public async Task<Peripheral> GetByIdAsync(int id)
        {
            return await _db.Peripherals.FindAsync(id);
        }

        public async Task<Peripheral> AddAsync(Peripheral peripheral)
        {
            await _db.Peripherals.AddAsync(peripheral);
            await _db.SaveChangesAsync();
            return peripheral;
        }

        public async Task<Peripheral> UpdateAsync(Peripheral peripheral)
        {
            var existing = await _db.Peripherals.FindAsync(peripheral.Id);
            if (existing == null) return null;

            existing.Name = peripheral.Name;
            existing.Category = peripheral.Category;
            existing.QuantityInStock = peripheral.QuantityInStock;
            existing.Price = peripheral.Price;
            existing.AddedDate = peripheral.AddedDate; // or keep existing.AddedDate

            _db.Peripherals.Update(existing);
            await _db.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _db.Peripherals.FindAsync(id);
            if (existing == null) return false;
            _db.Peripherals.Remove(existing);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _db.Peripherals.AnyAsync(p => p.Id == id);
        }
    }
}