using AutoMapper;
using ClinicMangementSystem.DTOs.Clinics;
using ClinicMangementSystem.DTOs.Doctors;
using ClinicMangementSystem.DTOs.Patients;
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
            CreateMap<UpdateClinicDTo, Clinic>();
            //Doctors
            CreateMap<Doctor, DoctorDto>().ForMember(d => d.clinicName, opt => opt.MapFrom(s => s.clinic.Name))
                .ForMember(d => d.title, opt => opt.MapFrom(s => s.title.ToString()));
            CreateMap<CreateDoctorDTo, Doctor>().ForMember(d=>d.title,opt => opt.MapFrom(s => Enum.Parse<Entities.Enums.Title>(s.title)));
            CreateMap<UpdateDoctorsDTo, Doctor>().ForMember(d => d.title, opt => opt.MapFrom(s => Enum.Parse<Entities.Enums.Title>(s.title)));

            //patients
            CreateMap<Patient, PatientDTO>();
            CreateMap<PatientDTO, Patient>();
            CreateMap<CreatePatientDTO, Patient>();
            CreateMap<UpdatePatientDTO, Patient>();
        }
    }
}
