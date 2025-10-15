using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Task6_ComputerPeripherals_WebAPI.Repository;

namespace Task6_ComputerPeripherals_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PeripheralsController : ControllerBase
    {
        private readonly IComputerRepository _repository;
        public PeripheralsController(IComputerRepository repository)
        {
            _repository = repository;
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var peripherals = await _repository.GetAllPeripheralsAsync();
            return Ok(peripherals);
        }
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Models.Peripheral peripheral)
        {
            await _repository.AddPeripheralAsync(peripheral);
            return Ok(peripheral);
        }
        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var peripheral = await _repository.GetPeripheralByIdAsync(id);
            if (peripheral == null)
            {
                return NotFound();
            }
            return Ok(peripheral);
        }
        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var peripheral = await _repository.GetPeripheralByIdAsync(id);
            if (peripheral == null)
            {
                return NotFound();
            }
            
            await _repository.DeletePeripheralAsync(id);
            return Ok();

        }
        [HttpPut]
        
        public async Task<IActionResult> Update([FromBody] Models.Peripheral peripheral)
        {
            var existingPeripheral = await _repository.GetPeripheralByIdAsync(peripheral.Id);
            if (existingPeripheral == null)
            {
                return NotFound();
            }
            await _repository.UpdatePeripheralAsync(peripheral);
            return Ok();
        }
        

    }
}
