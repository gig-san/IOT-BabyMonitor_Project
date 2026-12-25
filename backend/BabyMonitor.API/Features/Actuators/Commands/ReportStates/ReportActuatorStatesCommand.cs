using BabyMonitor.API.Common.Behaviors;
using MediatR;

namespace BabyMonitor.API.Features.Actuators.Commands.ReportStates;

public sealed class ReportActuatorStatesCommand : IRequest<Unit>, IWriteRequest
{
    public List<ReportedActuatorState> States { get; set; } = [];
}

public sealed class ReportedActuatorState
{
    public int ActuatorId { get; set; }
    // Ako isOn nedostaje, zahtjev treba odbiti umjesto da se upiše false.
    public bool? IsOn { get; set; }
}
