using Domain.Enums;
using MediatR;
using Shared.ResultService;

namespace Application.Features.Alarm.Commands.CreateRule;

public record AlarmRuleCreateCommand(string Name, SensorType? SensorType, Operator? Operator, double Threshold) : IRequest<Result>;
