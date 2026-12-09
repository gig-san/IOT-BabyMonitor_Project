using MediatR;
using BabyMonitor.API.Common.Behaviors;

namespace BabyMonitor.API.Features.SensorReadings.Commands.Create
{
    public class CreateSensorReadingCommand
        : IRequest<int>, IWriteRequest
    {
        public int SensorId { get; set; }
        public double? Value { get; set; }
    }
}