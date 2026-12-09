using BabyMonitor.API.Data;
using BabyMonitor.API.Entities;
using MediatR;

namespace BabyMonitor.API.Features.Actuators.Commands.Create;

public class CreateActuatorHandler(IAppDbContext db)
    : IRequestHandler<CreateActuatorCommand, int>
{
    public async Task<int> Handle(
        CreateActuatorCommand request,
        CancellationToken cancellationToken)
    {
        var actuator = new Actuator
        {
            Name = request.Name.Trim(),
            Type = request.Type!.Value,
            IsEnabled = false
        };

        db.Actuators.Add(actuator);
        await db.SaveChangesAsync(cancellationToken);

        return actuator.Id;
    }
}