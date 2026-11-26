using FluentValidation;

namespace Application.Features.Alarm.Commands.UpdateRule;

public class AlarmRuleUpdateCommandValidator : AbstractValidator<AlarmRuleUpdateCommand>
{
    public AlarmRuleUpdateCommandValidator()
    {
        RuleFor(x => x.Name)
           .NotEmpty()
           .WithMessage("Name of rule is required");

        RuleFor(x => x.Threshold)
            .NotEmpty().WithMessage("Threshold is required")
            .GreaterThan(0).WithMessage("Threshold must be greater then 0");

        RuleFor(x => x.SensorType)
            .NotEmpty()
            .WithMessage("Sensor type is required");

        RuleFor(x => x.Operator)
            .NotEmpty()
            .WithMessage("Operator is required");
    }
}
