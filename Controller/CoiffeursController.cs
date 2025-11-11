namespace coif.Controller;

using coif.Dtos;
using coif.Service;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

[ApiController]
[Route("api/coiffeurs")]
public class CoiffeursController : ControllerBase
{
    private readonly IServiceCoiffeurs _serviceCoiffeurs;

    public CoiffeursController(IServiceCoiffeurs serviceCoiffeurs)
    {
        _serviceCoiffeurs = serviceCoiffeurs;
    }

    // GET: api/coiffeurs
    [HttpGet]
    public async Task<ActionResult<List<CoiffeurDto>>> GetAllCoiffeurs()
    {
        var coiffeurs = await _serviceCoiffeurs.GetAllCoiffeursAsync();
        return Ok(coiffeurs);
    }

    // GET: api/coiffeurs/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<CoiffeurDto>> GetCoiffeurById(int id)
    {
        var coiffeur = await _serviceCoiffeurs.GetCoiffeurByIdAsync(id);
        if (coiffeur is null)
            return NotFound();

        return Ok(coiffeur);
    }

    // POST: api/coiffeurs
    [HttpPost]
    public async Task<ActionResult<CoiffeurDto>> CreateCoiffeur([FromBody] CreateCoiffeurDto newCoiffeur)
    {
        var createdCoiffeur = await _serviceCoiffeurs.CreateCoiffeurAsync(newCoiffeur);
        return CreatedAtAction(nameof(GetCoiffeurById), new { id = createdCoiffeur.Id }, createdCoiffeur);
    }

    // PUT: api/coiffeurs/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCoiffeur(int id, [FromBody] UpdatedCoiffeurDto updatedCoiffeur)
    {
        var existing = await _serviceCoiffeurs.GetCoiffeurByIdAsync(id);
        if (existing is null)
            return NotFound();

        await _serviceCoiffeurs.UpdateCoiffeurAsync(id, updatedCoiffeur);
        return NoContent();
    }

    // DELETE: api/coiffeurs/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCoiffeur(int id)
    {
        var existing = await _serviceCoiffeurs.GetCoiffeurByIdAsync(id);
        if (existing is null)
            return NotFound();

        await _serviceCoiffeurs.DeleteCoiffeurAsync(id);
        return NoContent();
    }
}


   
