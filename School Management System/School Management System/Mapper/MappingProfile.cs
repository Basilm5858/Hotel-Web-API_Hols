using AutoMapper;
using School_Management_System.DTOs;
using School_Management_System.Models;

namespace School_Management_System.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateDepartmentDTO, Department>();

            CreateMap<CreateStaffDTO, Staff>();

            CreateMap<CreateGuestDTO, Guest>();
            CreateMap<UpdateGuestDTO, Guest>();

            CreateMap<Guest, GuestDTO>();
            CreateMap<Staff, StaffDTO>();
            CreateMap<Room, RoomDTOInfo>();
        }
    }
}
