namespace Clinic_Mangement_system.Entities
{
    public class BaseEntity<TKey>
    {
        public TKey Id { get; set; }
        public DateTime CreatedAt {  get; set; }= DateTime.Now;
    }
}
