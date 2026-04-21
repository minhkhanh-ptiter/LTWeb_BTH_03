using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyFirstAPI.Data;

namespace MyFirstAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MoviesController : ControllerBase
{
    private readonly AppDbContext _context;
    public MoviesController(AppDbContext context) => _context = context;

    [HttpGet] // GET: api/movies
    public async Task<ActionResult> GetAll() => Ok(await _context.Movies.ToListAsync());

    [HttpPost] // POST: api/movies
    public async Task<ActionResult> Create(Movie movie) {
        _context.Movies.Add(movie);
        await _context.SaveChangesAsync();
        return Ok(movie);
    }

    [HttpPut("{id}")] // PUT: api/movies/5
    public async Task<ActionResult> Update(int id, Movie movie) {
        if (id != movie.Id) return BadRequest();
        _context.Entry(movie).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")] // DELETE: api/movies/5
    public async Task<ActionResult> Delete(int id) {
        var movie = await _context.Movies.FindAsync(id);
        if (movie == null) return NotFound();
        _context.Movies.Remove(movie);
        await _context.SaveChangesAsync();
        return Ok();
    }
}