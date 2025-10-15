using Task6_ComputerPeripherals_WebAPI.Models;

namespace Task6_ComputerPeripherals_WebAPI.Repository
{
    public interface IComputerRepository
    {
        
        Task<IEnumerable<Peripheral>> GetAllPeripheralsAsync();
        Task<Peripheral> GetPeripheralByIdAsync(int id);
        Task AddPeripheralAsync(Peripheral peripheral);
        Task DeletePeripheralAsync(int id);
        Task UpdatePeripheralAsync(Peripheral peripheral);


    }
}
