using FluentValidation;
using SistemaAsistencia.API.DTOs;

namespace SistemaAsistencia.API.Validators
{
    public class RegistroAsistenciaValidator : AbstractValidator<RegistroAsistenciaDto>
    {
        public RegistroAsistenciaValidator()
        {
            RuleFor(x => x.NumeroEmpleado)
                .NotEmpty().WithMessage("El número de empleado no puede estar vacío.")
                .MaximumLength(20).WithMessage("El número de empleado no es válido.");
        }
    }
}