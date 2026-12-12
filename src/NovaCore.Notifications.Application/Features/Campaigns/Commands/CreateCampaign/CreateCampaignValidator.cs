using NovaCore.Notifications.Application.Features.Campaigns.Common;

namespace NovaCore.Notifications.Application.Features.Campaigns.Commands.CreateCampaign;

public sealed class CreateCampaignValidator : AbstractValidator<CreateCampaignCommand>
{
    public CreateCampaignValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.CronExpression)
            .Must(CampaignCron.IsValid)
            .WithMessage("The cron expression is not valid.");

        RuleFor(x => x.Targets)
            .NotEmpty();
    }
}
