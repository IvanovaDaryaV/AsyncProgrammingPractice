namespace WebApplication4.Models
{
    public class News
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateOnly Date { get; set; } = DateOnly.MinValue;
    }
}
