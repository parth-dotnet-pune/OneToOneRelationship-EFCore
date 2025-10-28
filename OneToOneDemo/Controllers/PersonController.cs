using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OneToOneDemo.Data;
using OneToOneDemo.Models;


namespace OneToOneDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PersonController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult CreatePerson([FromBody] Person person)
        {
            _context.Persons.Add(person);
            _context.SaveChanges();
            return Ok(person);
        }

        [HttpGet("{id}")]
        public IActionResult GetPerson(int id)
        {
            var person = _context.Persons
                .Include(p => p.Passport)
                .FirstOrDefault(p => p.PersonId == id);

            if (person == null)
                return NotFound();

            return Ok(person);
        }
    }
}
