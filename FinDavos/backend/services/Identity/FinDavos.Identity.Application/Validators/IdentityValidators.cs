using FinDavos.Identity.Contracts;
using FinDavos.Shared.Contracts.Security;
using FluentValidation;

namespace FinDavos.Identity.Application.Validators;

public class UpdateProfileDtoValidator : AbstractValidator<UpdateProfileDto>
{
    public UpdateProfileDtoValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty()
            .MaximumLength(150);
    }
}

public class AssignRoleDtoValidator : AbstractValidator<AssignRoleDto>
{
    public AssignRoleDtoValidator()
    {
        RuleFor(x => x.RoleName)
            .NotEmpty()
            .Must(r => HealthcareRoles.GlobalIdentityRoles.Contains(r, StringComparer.OrdinalIgnoreCase))
            .WithMessage("RoleName must be a global identity role. Use a healthcare access grant for scoped roles.");
    }
}

public class AssignHealthcareAccessGrantRequestValidator : AbstractValidator<AssignHealthcareAccessGrantRequest>
{
    public AssignHealthcareAccessGrantRequestValidator()
    {
        RuleFor(x => x.RoleName)
            .NotEmpty()
            .Must(role => HealthcareRoles.Scoped.Contains(role, StringComparer.OrdinalIgnoreCase))
            .WithMessage("RoleName must be a healthcare role that can be scoped to a hospital.");

        RuleFor(x => x.HospitalId)
            .NotEmpty();

        RuleFor(x => x.BranchId)
            .Must(id => id is null || id != Guid.Empty)
            .WithMessage("BranchId must be a non-empty identifier when supplied.");

        RuleFor(x => x.DepartmentId)
            .Must(id => id is null || id != Guid.Empty)
            .WithMessage("DepartmentId must be a non-empty identifier when supplied.");

        RuleFor(x => x.PatientId)
            .Must(id => id is null || id != Guid.Empty)
            .WithMessage("PatientId must be a non-empty identifier when supplied.");

        RuleFor(x => x.PatientId)
            .NotNull()
            .When(x => string.Equals(x.RoleName, HealthcareRoles.Patient, StringComparison.OrdinalIgnoreCase))
            .WithMessage("A Patient role grant must be restricted to a patient.");
    }
}
