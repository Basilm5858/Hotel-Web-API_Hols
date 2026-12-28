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
    public class StaffController : ControllerBase
    {
        private readonly IGenericRepo<Staff> _repo;
        private readonly IGenericRepo<Department> _deprepo;
        private readonly IMapper _mapper;
        public StaffController(IGenericRepo<Staff> repo, IMapper mapper,IGenericRepo<Department> deprepo)
        {
            _repo = repo;
            _mapper = mapper;
            _deprepo = deprepo;
        }
        [HttpPost("AddStaff")]
        public async Task<IActionResult> AddStaff(CreateStaffDTO dto)
        {
            var dep = await _deprepo.GetById(dto.DepartmentId);
            if(dep == null)
            {
                return BadRequest("Department Not Found");
            }

            var staff = _mapper.Map<Staff>(dto);
            await _repo.Add(staff);
            await _repo.Save();

            return Ok(staff);
        }

        [HttpGet("GetStaffById")]
        public async Task<IActionResult> GetById(int id)
        {
            var staff = await _repo.GetById(id);
            if(staff == null)
            {
                return BadRequest("Staff Not Found");
            }

            return Ok(staff);
        }
    }
}
