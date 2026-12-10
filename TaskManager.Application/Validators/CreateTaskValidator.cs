using FluentValidation;
using TaskManager.Application.DTOs.Tasks;

namespace TaskManager.Application.Validators;

public class CreateTaskValidator : AbstractValidator<CreateTaskDto>
{
    public CreateTaskValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Görev başlığı zorunludur.")
            .MaximumLength(200).WithMessage("Görev başlığı en fazla 200 karakter olabilir.");

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("Açıklama en fazla 2000 karakter olabilir.");

        RuleFor(x => x.Period)
            .IsInEnum().WithMessage("Geçerli bir periyot seçiniz (1: Günlük, 2: Haftalık, 3: Aylık).");

        RuleFor(x => x.DueDate)
            .NotEmpty().WithMessage("Tarih bilgisi zorunludur.");
    }
}