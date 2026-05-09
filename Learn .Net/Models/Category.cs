using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Learn_.Net.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [DisplayName("Name")]
        [Required(ErrorMessage ="Vui lòng nhập tên")]
        [StringLength(100, ErrorMessage ="Không vượt quá 100 kí tự")]
        public string Name { get; set; } = "";

        public ICollection<Task> Tasks { get; set; } = new List<Task>();
    }
}
