using Microsoft.EntityFrameworkCore;
using Task6_ComputerPeripherals_WebAPI.Models;

namespace Task6_ComputerPeripherals_WebAPI.Repository
{
    public class ComputerRepository:IComputerRepository
    {
                private readonly AppDbContext _context;

        public ComputerRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Peripheral>> GetAllPeripheralsAsync()
        {
            return await _context.Peripherals.ToListAsync();
        }

        public async Task<Peripheral> GetPeripheralByIdAsync(int id)
        {
            return await _context.Peripherals.FindAsync(id);
        }

        public async Task AddPeripheralAsync(Peripheral peripheral)
        {
             _context.Peripherals.AddAsync(peripheral);
            await _context.SaveChangesAsync();
        }

        public async Task DeletePeripheralAsync(int id)
        {
            var peripheral = await _context.Peripherals.FindAsync(id);
            if (peripheral != null)
            {
                _context.Peripherals.Remove(peripheral);
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdatePeripheralAsync(Peripheral peripheral)
        {
            var existingPeripheral = await _context.Peripherals.FindAsync(peripheral.Id);
            if (existingPeripheral != null) {
                existingPeripheral.Name = peripheral.Name;
                existingPeripheral.Category = peripheral.Category;
                existingPeripheral.QuantityInStock = peripheral.QuantityInStock;
                existingPeripheral.Price = peripheral.Price;
                existingPeripheral.AddedDate = peripheral.AddedDate;
            }
            
            await _context.SaveChangesAsync();
        }
    }
}
