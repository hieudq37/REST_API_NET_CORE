using FluentValidation;
using Learn_.Net.DTOs;

namespace Learn_.Net.Validations
{
    public class CreateCatagoryValidation : AbstractValidator<CreateCategoryDTO>
    {
        public CreateCatagoryValidation()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Không được để trống")
                .MaximumLength(100).WithMessage("Không vượt quá 100 kí tự");
        }
    }


    public class UpdateCategoryValidation : AbstractValidator<UpdateCategoryDTO>
    {
        public UpdateCategoryValidation()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Không được để trống")
                .MaximumLength(100).WithMessage("Không vượt quá 100 kí tự");
        }
    }
}
