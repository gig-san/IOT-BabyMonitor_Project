namespace BabyMonitor.API.Features.SensorReadings.Query.GetLatest
{
    public record GetLatestSensorReadingDto(
     int SensorId,
     string SensorName,
     string Unit,
     double? Value,
     DateTime? RecordedAt,
     int? LastLongSoundEventId,
     DateTime? LastLongSoundEventAt
 );
}
