using BabyMonitor.API.Common.Pagination;
using BabyMonitor.API.Features.SensorReadings.Query.GetHistory;
using FluentValidation;

namespace BabyMonitor.API.Features.SensorReadings.Queries.GetHistory;

public class GetHistorySensorReadingValidator
    : PageRequestValidator<GetHistorySensorReadingQuery>
{
    public GetHistorySensorReadingValidator()
    {
        RuleFor(x => x.SensorId)
            .GreaterThan(0)
            .When(x => x.SensorId.HasValue)
            .WithMessage("ID senzora mora biti veći od 0.");

        RuleFor(x => x.To)
            .Must((request, to) =>
                !request.From.HasValue ||
                !to.HasValue ||
                to.Value >= request.From.Value)
            .WithMessage("Završni datum ne može biti prije početnog.");
    }
}