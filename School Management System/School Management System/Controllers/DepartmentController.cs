using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using School_Management_System.DTOs;
using School_Management_System.Models;
using School_Management_System.Repos.Interfaces;

namespace School_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IGenericRepo<Department> _repo;
        private readonly IMapper _mapper;
        public DepartmentController(IGenericRepo<Department> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        [HttpPost("AddDepartment")]
        public async Task<IActionResult> AddDepartment(CreateDepartmentDTO dto)
        {
            var department = _mapper.Map<Department>(dto);
            await _repo.Add(department);
            await _repo.Save();
            return Ok(department);
        }
    }
}
