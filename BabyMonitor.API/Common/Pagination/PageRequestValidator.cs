using FluentValidation;

namespace BabyMonitor.API.Common.Pagination;

public class PageRequestValidator<T> : AbstractValidator<T>
    where T : PageRequest
{
    public PageRequestValidator()
    {
        RuleFor(x => x.PageNumber)
            .InclusiveBetween(1, int.MaxValue / 100)
            .WithMessage("Broj stranice nije ispravan.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage("Veličina stranice mora biti između 1 i 100.");
    }
}