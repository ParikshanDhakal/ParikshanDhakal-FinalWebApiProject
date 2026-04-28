using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinalWebApi.Data;
using FinalWebApi.Models;

namespace FinalWebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HobbyController : ControllerBase
    {
        private readonly AppDbContext _context;

        public HobbyController(AppDbContext context)
        {
            _context = context;
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create(Hobby hobby)
        {
            _context.Hobbies.Add(hobby);
            await _context.SaveChangesAsync();
            return Ok(hobby);
        }

        // READ 
        [HttpGet]
        public async Task<IActionResult> Get(int? id)
        {
            if (id == null || id == 0)
            {
                var top5 = await _context.Hobbies.Take(5).ToListAsync();
                return Ok(top5);
            }

            var hobby = await _context.Hobbies.FindAsync(id);
            return Ok(hobby);
        }

        // UPDATE
        [HttpPut]
        public async Task<IActionResult> Update(Hobby hobby)
        {
            _context.Hobbies.Update(hobby);
            await _context.SaveChangesAsync();
            return Ok(hobby);
        }

        // DELETE
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var hobby = await _context.Hobbies.FindAsync(id);
            _context.Hobbies.Remove(hobby);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}