using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Learn_.Net.Models
{
    public class Task
    {
        [Key]
        public int Id { get; set; }

        public int CategoryId { get; set; }

        public string Title { get; set; } = "";

        public string Description { get; set; } = "";

        public DateTime? DueDate { get; set; }

        public bool IsCompleted { get; set; }

        public string ReasonUpdate { get; set; } = "";

        public int UserId { get; set; }

        public User? User { get; set; }

        public  Category? Category { get; set; }

        [NotMapped]
        public List<SelectListItem>? Categories { get; set; }

    }
}
