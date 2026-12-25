using MediatR;
using BabyMonitor.API.Common.Behaviors;

namespace BabyMonitor.API.Features.SensorReadings.Commands.Create
{
    public class CreateSensorReadingCommand
        : IRequest<int>, IWriteRequest
    {
        public int SensorId { get; set; }
        public double? Value { get; set; }
        // ESP32 šalje true kada lokalno detektuje novi zvučni događaj > 2 s.
        public bool LongSoundDetected { get; set; }
    }
}