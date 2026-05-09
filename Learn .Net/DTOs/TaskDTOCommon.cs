using System.ComponentModel.DataAnnotations;

namespace Learn_.Net.DTOs
{
    
        public class TaskDTO
        {
            public int Id { get; set; }
            public string Title { get; set; } = "";
            public string Description { get; set; } = "";
            public DateTime DueDate { get; set; }
            public bool IsCompleted { get; set; }
            public string CategoryName { get; set; } = "";

            public int CategoryId { get; set; }
        }

        public class CreateTaskDTO
        {
            public string Title { get; set; } = "";

            public string Description { get; set; } = "";

            public DateTime? DueDate { get; set; }

            public int CategoryId { get; set; }

            public bool IsCompleted { get; set; }
        }

        public class UpdateTaskDTO
        {
            public string Title { get; set; } = "";

            public string Description { get; set; } = "";

            public DateTime DueDate { get; set; }

            public int CategoryId { get; set; }

            public bool IsCompleted { get; set; }

            public string? Reason { get; set; }
    }

    public class QuickUpdateTaskDTO
    {
        public DateTime DueDate { get; set; }

        public bool IsCompleted { get; set; }

        public string? Reason { get; set; }

    }


}
