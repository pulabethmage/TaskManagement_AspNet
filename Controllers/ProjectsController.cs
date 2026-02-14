using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TaskManagement.API.Models;
using TaskManagementSaas.API.Data;
using TaskManagementSaas.API.DTOs;
//using TaskManagementSaas.API.Models;

namespace TaskManagementSaas.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProjectsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProjectsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateProject(ProjectCreateDto dto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            var project = new Project
            {
                Name = dto.Name,
                Description = dto.Description,
                CreatedBy = userId
            };

            _context.Projects.Add(project);
            await _context.SaveChangesAsync();

            return Ok(project);
        }


        [HttpGet]
        public async Task<IActionResult> GetMyProjects()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            var projects = await _context.Projects
                .Where(p => p.CreatedBy == userId)
                .ToListAsync();

            return Ok(projects);
        }
    }
}
