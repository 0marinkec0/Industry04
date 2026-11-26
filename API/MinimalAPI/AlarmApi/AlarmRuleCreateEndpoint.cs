using API.Extensions;
using Application.Features.Alarm.Commands.CreateRule;
using Carter;
using MediatR;

namespace API.MinimalAPI.AlarmAPI;

public class AlarmRuleCreateEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("alarm-rules/create", async (AlarmRuleCreateCommand command, IMediator mediator) =>
        {
            var result = await mediator.Send(command);

            if (result.IsFailure)
            {
                return FailureHandler.HandleFailure(result);
            }

            return Results.Ok();

        }).RequireAuthorization();
    }
}
