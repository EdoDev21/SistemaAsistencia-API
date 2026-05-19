using FluentValidation;
using SistemaAsistencia.API.DTOs;

using FluentValidation;
using SistemaAsistencia.API.DTOs;

namespace SistemaAsistencia.API.Validators
{
    public class LoginRequestValidator : AbstractValidator<LoginRequestDto>
    {
        public LoginRequestValidator()
        {
            RuleFor(x => x.NumeroEmpleado)
                .NotEmpty().WithMessage("El número de empleado es obligatorio.")
                .MaximumLength(20).WithMessage("El número de empleado no puede exceder los 20 caracteres.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("La contraseña es obligatoria.")
                .MinimumLength(5).WithMessage("La contraseña debe tener al menos 5 caracteres.");
        }
    }
}