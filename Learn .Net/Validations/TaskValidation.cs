using FluentValidation;
using Learn_.Net.DTOs;

namespace Learn_.Net.Validations
{
    public class CreateTaskValidation: AbstractValidator<CreateTaskDTO>
    {
        public CreateTaskValidation()
        {
            RuleFor(x => x.Title).NotEmpty().WithMessage("Không được để trống")
                .MaximumLength(100).WithMessage("Không vượt quá 100 kí tự");

            RuleFor(x => x.Description).NotEmpty().WithMessage("Không được để trống")
                .MaximumLength(500).WithMessage("Không vượt quá 500 kí tự");

            RuleFor(x => x.DueDate).NotEmpty().WithMessage("Không được để trống");

            RuleFor(x => x.CategoryId).GreaterThan(0).WithMessage("Cần chọn category");

        }
    }

    public class UpdateTaskValidation : AbstractValidator<UpdateTaskDTO>
    {
        public UpdateTaskValidation()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title không được để trống")
                .MaximumLength(100).WithMessage("Title tối đa 100 ký tự");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description không được để trống")
                .MaximumLength(500).WithMessage("Description tối đa 500 ký tự");

            RuleFor(x => x.DueDate)
                .NotEmpty().WithMessage("DueDate không được để trống");

            RuleFor(x => x.CategoryId)
                .GreaterThan(0).WithMessage("Cần chọn category");

            RuleFor(x => x.Reason)
                .MaximumLength(500).WithMessage("Lý do tối đa 500 ký tự");
        }
    }

    public class QuickUpdateTaskValidation: AbstractValidator<QuickUpdateTaskDTO>
    {
        public QuickUpdateTaskValidation()
        {
            RuleFor(x => x.DueDate)
                .NotEmpty().WithMessage("DueDate không được để trống");

            RuleFor(x => x.Reason)
                .MaximumLength(500).WithMessage("Lý do tối đa 500 ký tự");
        }
    }
}
