namespace BabyMonitor.API.Features.SensorReadings.Query.GetHistory
{
    public record GetHistorySensorReadingDto
    (
        int Id,
        int SensorId,
        double Value,
        DateTime RecordedAt

        );


}
