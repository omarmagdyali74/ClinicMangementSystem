using AutoMapper;
using ClinicMangementSystem.DTOs.Clinics;
using ClinicMangementSystem.DTOs.Doctors;
using ClinicMangementSystem.Entities;

namespace ClinicMangementSystem.Mapping
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            //clinic
            CreateMap<Clinic, ClinicDto>();
            CreateMap<CreateClinicDTo, Clinic>();
            CreateMap<UpdateClinicStatusDTo, Clinic>();

            //Doctors
            CreateMap<Doctor, DoctorDto>().ForMember(d => d.clinicName, opt => opt.MapFrom(s => s.clinic.Name))
                .ForMember(d => d.title, opt => opt.MapFrom(s => s.title.ToString()));
            CreateMap<CreateDoctorDTo, Doctor>();

        }
    }
}
