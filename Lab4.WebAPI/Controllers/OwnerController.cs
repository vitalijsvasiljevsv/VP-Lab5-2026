using Lab2.DataAccess;
using Lab2.DataAccess.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Lab4.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OwnerController(IOwnerRepository repository) : ControllerBase
    {
        [HttpGet]
        public IEnumerable<Owner> GetAll()
        {
            return repository.GetAll();
        }

        [HttpGet("search")]
        public IEnumerable<Owner> Search([FromQuery] string? number, [FromQuery] string? name, [FromQuery] string? surname)
        {
            return repository.Search(number, name, surname);
        }

        [HttpGet("{id:int}")]
        public ActionResult<Owner> GetById(int id)
        {
            var owner = repository.GetById(id);
            return owner == null ? NotFound() : Ok(owner);
        }

        [HttpGet("{id:int}/cars")]
        public IEnumerable<Car> GetCars(int id)
        {
            return repository.GetCarsByOwnerId(id);
        }

        [HttpPost]
        public ActionResult<Owner> Add(Owner owner)
        {
            owner.Id = 0;
            var id = repository.Add(owner);
            return CreatedAtAction(nameof(GetById), new { id }, owner);
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, Owner owner)
        {
            owner.Id = id;
            repository.Update(owner);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            repository.Delete(id);
            return NoContent();
        }
    }
}
