using System.ComponentModel.DataAnnotations;
using Lab2.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Lab3.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CarController(CarDbContext db) : ControllerBase
{
    [HttpGet]
    public Task<Car[]> GetCars(CancellationToken cancellationToken) =>
        db.Cars.AsNoTracking().OrderBy(car => car.Id).ToArrayAsync(cancellationToken);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Car>> GetCar(int id, CancellationToken cancellationToken)
    {
        var car = await db.Cars.FindAsync([id], cancellationToken);
        return car is null ? NotFound() : Ok(car);
    }

    [HttpPost]
    [ProducesResponseType<Car>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Car>> Post(CarRequest request, CancellationToken cancellationToken)
    {
        var car = new Car
        {
            Brand = request.Brand,
            Model = request.Model,
            Year = request.Year,
            OwnerId = request.OwnerId
        };
        db.Cars.Add(car);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: 547 })
        {
            return InvalidOwner();
        }

        return CreatedAtAction(nameof(GetCar), new { id = car.Id }, car);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateCar(int id, CarRequest request, CancellationToken cancellationToken)
    {
        var car = await db.Cars.FindAsync([id], cancellationToken);
        if (car is null)
        {
            return NotFound();
        }

        car.Brand = request.Brand;
        car.Model = request.Model;
        car.Year = request.Year;
        car.OwnerId = request.OwnerId;
        db.Cars.Update(car);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound();
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: 547 })
        {
            return InvalidOwner();
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteCar(int id, CancellationToken cancellationToken)
    {
        var deleted = await db.Cars.Where(car => car.Id == id).ExecuteDeleteAsync(cancellationToken);
        return deleted == 0 ? NotFound() : NoContent();
    }

    private BadRequestObjectResult InvalidOwner() =>
        BadRequest(new ValidationProblemDetails(new Dictionary<string, string[]>
        {
            ["ownerId"] = ["The owner does not exist."]
        }) { Status = StatusCodes.Status400BadRequest });

    public sealed class CarRequest
    {
        [Required, StringLength(100)]
        public required string Brand { get; init; }

        [Required, StringLength(100)]
        public required string Model { get; init; }

        [Range(1900, 2030)]
        public int Year { get; init; }

        [Range(1, int.MaxValue)]
        public int OwnerId { get; init; }
    }
}
