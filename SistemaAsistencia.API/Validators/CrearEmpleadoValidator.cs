using FluentValidation;
using SistemaAsistencia.API.DTOs;

namespace SistemaAsistencia.API.Validators
{
    public class CrearEmpleadoValidator : AbstractValidator<CrearEmpleadoDto>
    {
        public CrearEmpleadoValidator()
        {
            RuleFor(x => x.NumeroEmpleado)
                .NotEmpty().WithMessage("El número de empleado es obligatorio.")
                .MaximumLength(20).WithMessage("No puede exceder los 20 caracteres.");

            RuleFor(x => x.NombreCompleto)
                .NotEmpty().WithMessage("El nombre completo es obligatorio.")
                .MaximumLength(100).WithMessage("El nombre no puede exceder los 100 caracteres.");

            RuleFor(x => x.DepartamentoId)
                .GreaterThan(0).WithMessage("Debe seleccionar un departamento válido.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("La contraseña es obligatoria para los nuevos registros.")
                .MinimumLength(5).WithMessage("La contraseña debe tener al menos 5 caracteres.");
        }
    }
}