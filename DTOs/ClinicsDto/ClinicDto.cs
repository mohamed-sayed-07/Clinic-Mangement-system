namespace Clinic_Mangement_system.DTOs.ClinicsDto
{
    public class ClinicDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string speciality { get; set; } = default!;
        public string Location {  get; set; } = default!;
        public string Phone {  get; set; } = default!;
        public bool IsActive { get; set; } = true;
    }
}
