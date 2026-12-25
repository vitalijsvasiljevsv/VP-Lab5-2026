using System.ComponentModel.DataAnnotations;
using System.Data;
using Lab2.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab3.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OwnerController(CarDbContext db) : ControllerBase
{
    [HttpGet]
    public Task<Owner[]> GetOwners(CancellationToken cancellationToken) =>
        db.Owners.AsNoTracking().OrderBy(owner => owner.Id).ToArrayAsync(cancellationToken);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Owner>> GetOwner(int id, CancellationToken cancellationToken)
    {
        var owner = await db.Owners.FindAsync([id], cancellationToken);
        return owner is null ? NotFound() : Ok(owner);
    }

    [HttpGet("{id:int}/cars")]
    public async Task<ActionResult<Car[]>> GetCars(int id, CancellationToken cancellationToken)
    {
        var owner = await db.Owners.AsNoTracking()
            .Include(owner => owner.Cars.OrderBy(car => car.Id))
            .SingleOrDefaultAsync(owner => owner.Id == id, cancellationToken);
        return owner is null ? NotFound() : Ok(owner.Cars);
    }

    [HttpPost]
    [ProducesResponseType<Owner>(StatusCodes.Status201Created)]
    public async Task<ActionResult<Owner>> Post(OwnerRequest request, CancellationToken cancellationToken)
    {
        var owner = new Owner
        {
            Name = request.Name,
            Surname = request.Surname,
            Number = request.Number
        };
        db.Owners.Add(owner);
        await db.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetOwner), new { id = owner.Id }, owner);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateOwner(int id, OwnerRequest request, CancellationToken cancellationToken)
    {
        var owner = await db.Owners.FindAsync([id], cancellationToken);
        if (owner is null)
        {
            return NotFound();
        }

        owner.Name = request.Name;
        owner.Surname = request.Surname;
        owner.Number = request.Number;
        db.Owners.Update(owner);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteOwner(int id, CancellationToken cancellationToken)
    {
        // Keep the relationship check and deletion atomic because the foreign key cascades deletes.
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var owners = db.Owners.Where(owner => owner.Id == id);
        if (await owners.Where(owner => !owner.Cars.Any()).ExecuteDeleteAsync(cancellationToken) > 0)
        {
            await transaction.CommitAsync(cancellationToken);
            return NoContent();
        }

        return await owners.AnyAsync(cancellationToken)
            ? Problem(title: "The owner is still assigned to at least one car.", statusCode: StatusCodes.Status409Conflict)
            : NotFound();
    }

    public sealed class OwnerRequest
    {
        [Required, StringLength(50)]
        public required string Name { get; init; }

        [Required, StringLength(50)]
        public required string Surname { get; init; }

        [Required, StringLength(20)]
        public required string Number { get; init; }
    }
}
