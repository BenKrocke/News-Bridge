using FluentValidation;
using Infrastructure;
using Microsoft.EntityFrameworkCore;
using NewsIngestionService.Requests;

namespace NewsIngestionService.Validators;

public class ArticleRequestValidator : AbstractValidator<ArticleRequest>
{
    public ArticleRequestValidator(AppDbContext db)
    {
        RuleFor(x => x.AgencyId)
            .NotEmpty()
            .MustAsync(async (agencyId, ct) => await db.Agencies.AnyAsync(a => a.Id == agencyId, ct))
            .WithMessage("Agency not registered.");
        RuleFor(x => x.Title).NotEmpty().MaximumLength(256);
        RuleFor(x => x.Body).NotEmpty().MaximumLength(50_000);
    }
}