using AutoMapper;
using Learn_.Net.DTOs;
using Learn_.Net.Models;
using Task = Learn_.Net.Models.Task;

namespace Learn_.Net.Mappers
{
    public class TaskMapper: Profile
    {
        public TaskMapper()
        {
            CreateMap<Task, TaskDTO>().ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null? src.Category.Name: ""));

            CreateMap<CreateTaskDTO, Task>();

            CreateMap<UpdateTaskDTO, Task>();

            //formember setup property destination
            CreateMap<QuickUpdateTaskDTO, Task>().ForMember(dest=>dest.ReasonUpdate, opt => opt.MapFrom(src=> src.Reason?? ""));
        }
    }
}
