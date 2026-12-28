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
    public class GuestController : ControllerBase
    {
        private readonly IGuest _repo;
        private readonly IMapper _mapper;
        public GuestController(IGuest repo,IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        [HttpPost("AddGuest")]
        public async Task<IActionResult> AddGuest(CreateGuestDTO dto)
        {
            var guest = _mapper.Map<Guest>(dto);
            await _repo.Add(guest);
            await _repo.Save();

            return Ok(guest);
        }
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllGuests()
        {
            var guest = await _repo.GetAllGuests();
            var res = _mapper.Map<ICollection<GuestDTO>>(guest);

            return Ok(res);
        }
        [HttpPut("UpdateGuest")]
        public async Task<IActionResult> UpdateGuest(UpdateGuestDTO dto, int id)
        {
            var guest = await _repo.GetById(id);
            if(guest == null)
            {
                return NotFound("Guest Not Found");
            }

            var res = _mapper.Map(dto,guest);

            await _repo.Save();

            return Ok(res);
        }
        [HttpDelete("DeleteGuest")]
        public async Task<IActionResult> DeleteGuest(int id)
        {
            var guest = await _repo.GetById(id);
            if (guest == null)
            {
                return NotFound("Guest Not Found");
            }


            _repo.Delete(guest);
            await _repo.Save();

            return Ok();
        }
    }
}
