using AutoMapper;
using Clinic_Mangement_system.DTOs.ClinicsDto;
using Clinic_Mangement_system.DTOs.DocorsDto;
using Clinic_Mangement_system.Entities;

namespace Clinic_Mangement_system.Profiles
{
    public class MappingProfiles:Profile
    {
        public MappingProfiles() 
        {
           
            CreateMap<Clinics, ClinicDto>();
            CreateMap<CreateClinicDto, Clinics>();
            CreateMap<CreateDoctorDto, Doctors>();

        }
    }
}
