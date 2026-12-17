using Clinic_Mangement_system.Entities.Enums;

namespace Clinic_Mangement_system.Entities
{
    public class Doctors:BaseEntity<int>
    {
        public string FullName { get; set; } = default!;
        public string Phone {  get; set; } = default!;
        public string Email { get; set; } = default!;
        public int YearsOfExperience { get; set; }= default!;
        public Title title { get; set; } = default!;
        public int ClinicId { get; set; } = default!;
        public Clinics clinic { get; set; }=default!;
    }
}
