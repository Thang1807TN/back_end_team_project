using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RandomTravelApi.Data;
using RandomTravelApi.Models;

namespace RandomTravelApi.Controllers
{
	[ApiController]
	[Route("destinations")]
	public class DestinationsController : ControllerBase
	{
		private readonly TravelDbContext _context;

		public DestinationsController(TravelDbContext context)
		{
			_context = context;
		}

		// GET /destinations
		// GET /destinations?type=beach
		[HttpGet]
		public async Task<ActionResult<IEnumerable<Destination>>> GetDestinations([FromQuery] string? type)
		{
			IQueryable<Destination> query = _context.Destinations;

			if (!string.IsNullOrWhiteSpace(type) && type.ToLower() != "all")
			{
				var normalizedType = type.Trim().ToLower();
				query = query.Where(d => d.Type.ToLower() == normalizedType);
			}

			var destinations = await query.ToListAsync();
			return Ok(destinations);
		}

		// GET /destinations/random
		// GET /destinations/random?type=beach
		[HttpGet("random")]
		public async Task<ActionResult<Destination>> GetRandomDestination([FromQuery] string? type)
		{
			IQueryable<Destination> query = _context.Destinations;

			if (!string.IsNullOrWhiteSpace(type) && type.ToLower() != "all")
			{
				var normalizedType = type.Trim().ToLower();
				query = query.Where(d => d.Type.ToLower() == normalizedType);
			}

			var destinations = await query.ToListAsync();

			if (destinations.Count == 0)
			{
				return NotFound(new { message = "No destinations found for this filter." });
			}

			var random = new Random();
			var selected = destinations[random.Next(destinations.Count)];

			return Ok(selected);
		}

		// GET /destinations/5
		[HttpGet("{id:int}")]
		public async Task<ActionResult<Destination>> GetDestinationById(int id)
		{
			var destination = await _context.Destinations.FindAsync(id);

			if (destination == null)
			{
				return NotFound(new { message = "Destination not found." });
			}

			return Ok(destination);
		}

		// Optional: POST /destinations
		[HttpPost]
		public async Task<ActionResult<Destination>> CreateDestination(Destination destination)
		{
			_context.Destinations.Add(destination);
			await _context.SaveChangesAsync();

			return CreatedAtAction(nameof(GetDestinationById), new { id = destination.Id }, destination);
		}

		// Optional: PUT /destinations/5
		[HttpPut("{id:int}")]
		public async Task<IActionResult> UpdateDestination(int id, Destination updated)
		{
			var existing = await _context.Destinations.FindAsync(id);

			if (existing == null)
			{
				return NotFound(new { message = "Destination not found." });
			}

			existing.Name = updated.Name;
			existing.Country = updated.Country;
			existing.Type = updated.Type;
			existing.Description = updated.Description;
			existing.Budget = updated.Budget;
			existing.ImageUrl = updated.ImageUrl;

			await _context.SaveChangesAsync();
			return NoContent();
		}

		// Optional: DELETE /destinations/5
		[HttpDelete("{id:int}")]
		public async Task<IActionResult> DeleteDestination(int id)
		{
			var destination = await _context.Destinations.FindAsync(id);

			if (destination == null)
			{
				return NotFound(new { message = "Destination not found." });
			}

			_context.Destinations.Remove(destination);
			await _context.SaveChangesAsync();

			return NoContent();
		}
	}
}