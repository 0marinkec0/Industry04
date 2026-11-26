using Application.Interfaces;
using Domain.Entities;
using MediatR;
using Shared.ResultService;

namespace Application.Features.Alarm.Commands.CreateRule;

public class AlarmRuleCreateCommandHandler : IRequestHandler<AlarmRuleCreateCommand, Result>
{
    private readonly IAppDbContext _iotContext;

    public AlarmRuleCreateCommandHandler(IAppDbContext iotContext)
    {
        _iotContext = iotContext;
    }

    public async Task<Result> Handle(AlarmRuleCreateCommand request, CancellationToken cancellationToken)
    {
        var alarmRule = new AlarmRule
        {
            Name = request.Name,
            SensorType = request.SensorType!.Value,
            Operator = request.Operator!.Value,
            Threshold = request.Threshold,
        };

        await _iotContext.AlarmRules.AddAsync(alarmRule);

        await _iotContext.SaveChangesAsync();

        return Result.Success();
    }
}
