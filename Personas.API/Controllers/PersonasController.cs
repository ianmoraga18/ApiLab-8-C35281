using Microsoft.AspNetCore.Mvc;
using Personas.API.Data;
using Personas.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Personas.API.Controllers
{
   
        [ApiController]
        [Route("api/[controller]")]
        public class PersonasController : ControllerBase
        {
            private readonly AppDbContext _context;

            public PersonasController(AppDbContext context)
            {
                _context = context;
            }

            // GET api/personas
            [HttpGet]
            public async Task<ActionResult<IEnumerable<Persona>>> GetPersonas()
            {
                var personas = await _context.Personas.ToListAsync();
                return Ok(personas);
            }

            // POST api/personas
            [HttpPost]
            public async Task<ActionResult<Persona>> PostPersona(Persona persona)
            {
                if (string.IsNullOrWhiteSpace(persona.Nombre) ||
                    string.IsNullOrWhiteSpace(persona.Telefono))
                {
                    return BadRequest("Nombre y Teléfono son requeridos.");
                }

                _context.Personas.Add(persona);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetPersonas), new { id = persona.Id }, persona);
            }

        }
}
