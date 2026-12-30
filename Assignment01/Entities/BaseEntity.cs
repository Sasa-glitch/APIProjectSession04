namespace Assignment04.Entities
{
    public class BaseEntity<TKey>
    {
        public TKey id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
