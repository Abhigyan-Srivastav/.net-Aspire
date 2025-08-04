using System.ComponentModel.DataAnnotations;

namespace TodojsAspire.ApiService
{
    public class Todo
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; } = default!;
        public bool IsComplete { get; set; } = false;
        [Required]
        public int Position { get; set; } = 0;
    }
}
