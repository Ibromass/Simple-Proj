using Microsoft.AspNetCore.Mvc;
using Simple_Proj.DTOs;
using Simple_Proj.Entities;
using Simple_Proj.Interface.Service;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Simple_Proj.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarController : ControllerBase
    {

        private readonly ICarService _service;
        public CarController(ICarService service) => _service = service;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CarDTO>>> GetAll()
        {
            var cars = await _service.GetAllCarsAsync();
            if (cars == null)
                return NotFound(new { message = "No car found." });
            return Ok(cars);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CarDTO>> GetById(Guid id)
        {
            var car = await _service.GetCarByIdAsync(id);

            if (car == null)
                return NotFound(new { message = $"Cars with ID {id} not found." });

            return Ok(car);
        }

        [HttpPost]
        public async Task<ActionResult<CarDTO>> Create([FromBody] CreateRequestModel dto)
        {

            var car = await _service.CreateCarAsync(dto);
            return Ok(new
            {
                message = "Car added successfully",
                data = car
            });
        }

        
        [HttpPut("{id}")]
        public async Task<ActionResult<CarDTO>> Update(Guid id, [FromBody] UpdateRequestModel dto)
        {

            var car = await _service.UpdateAsync(id, dto);

            if (car == null)
                return NotFound(new { message = $"Car with ID {id} not found." });

            return Ok(new
            {
                message = "Car updated successfully",
                data = car
            });
        }
        

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteCarAsync(id);

            if (!result)
                return NotFound(new { message = $"Car with ID {id} not found." });

            return Ok(new { message = "Car has been deleted successfully." });
        }
    }
}
