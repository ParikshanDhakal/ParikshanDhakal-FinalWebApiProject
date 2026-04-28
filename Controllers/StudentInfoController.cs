using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinalWebApi.Data;
using FinalWebApi.Models;

namespace FinalWebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentInfoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentInfoController(AppDbContext context)
        {
            _context = context;
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create(StudentInfo student)
        {
            _context.StudentInfos.Add(student);
            await _context.SaveChangesAsync();
            return Ok(student);
        }

        // READ 
        [HttpGet]
        public async Task<IActionResult> Get(int? id)
        {
            if (id == null || id == 0)
            {
                var top5 = await _context.StudentInfos.Take(5).ToListAsync();
                return Ok(top5);
            }

            var student = await _context.StudentInfos.FindAsync(id);
            return Ok(student);
        }

        // UPDATE
        [HttpPut]
        public async Task<IActionResult> Update(StudentInfo student)
        {
            _context.StudentInfos.Update(student);
            await _context.SaveChangesAsync();
            return Ok(student);
        }

        // DELETE
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _context.StudentInfos.FindAsync(id);
            _context.StudentInfos.Remove(student);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}