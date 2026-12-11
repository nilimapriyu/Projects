using FinDavos.Reporting.Application.DTOs;
using FluentValidation;

namespace FinDavos.Reporting.Application.Validators;

public class CreateFolderDtoValidator : AbstractValidator<CreateFolderDto>
{
    public CreateFolderDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(120);
    }
}

public class UpdateFolderDtoValidator : AbstractValidator<UpdateFolderDto>
{
    public UpdateFolderDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(120);
    }
}

public class CreateReportDtoValidator : AbstractValidator<CreateReportDto>
{
    public CreateReportDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(1000);
        RuleFor(x => x.FolderId).NotEmpty();
    }
}

public class UpdateReportDtoValidator : AbstractValidator<UpdateReportDto>
{
    public UpdateReportDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(1000);
        RuleFor(x => x.FolderId).NotEmpty();
    }
}
