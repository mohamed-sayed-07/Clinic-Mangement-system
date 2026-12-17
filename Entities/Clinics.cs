namespace Clinic_Mangement_system.Entities
{
    public class Clinics:BaseEntity<int>
    {
        public string Name { get; set; } = default!;
        public string Location { get; set; } = default!;
        public string speciality {  get; set; } = default!;
        public string Phone {  get; set; } = default!;
        public bool IsActive {  get; set; }= true;
        public ICollection<Doctors> Doctors { get; set; } = default!;

    }
}
