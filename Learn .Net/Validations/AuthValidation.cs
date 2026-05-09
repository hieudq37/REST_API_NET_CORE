using FluentValidation;
using Learn_.Net.DTOs;

namespace Learn_.Net.Validations
{
    public class RegisterValidation: AbstractValidator<RegisterDTO>
    {
        public RegisterValidation()
        {
            RuleFor(x => x.Email).NotEmpty().WithMessage("Email không được để trống")
                .EmailAddress().WithMessage("Cần nhập đúng định dạng Email");

            RuleFor(x => x.Password).NotEmpty().WithMessage("Không được để trống password")
                .MinimumLength(5).WithMessage("Password tối thiểu 5 kí tự");

            RuleFor(x => x.Name).NotEmpty().WithMessage("Không được để trống Name")
                .MaximumLength(100).WithMessage("Name quá 100 kí tự");

            RuleFor(x => x.PasswordConfirm).Equal(x => x.Password).WithMessage("PasswordConfirm không khớp");

        }
    }

    public class LoginValidation: AbstractValidator<LoginDTO>
    {
        public LoginValidation()
        {
            RuleFor(x => x.Email).NotEmpty().WithMessage("Email không được để trống")
               .EmailAddress().WithMessage("Cần nhập đúng định dạng Email");

            RuleFor(x => x.Password).NotEmpty().WithMessage("Không được để trống password");
        }
    }
}
