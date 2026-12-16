using NovaCore.BuildingBlock.Domain.Exceptions;
using NovaCore.Notifications.Application.Abstractions.Persistence.Templates;
using NovaCore.Notifications.Application.Features.Templates.Commands.DeleteTemplate;
using NovaCore.Notifications.Domain.Templates;
using NovaCore.Notifications.Domain.Templates.Catalogs;

namespace NovaCore.Notifications.UnitTests.Application.Features;

public sealed class DeleteTemplateHandlerTests
{
    private readonly INotificationTemplateReadService _templates = Substitute.For<INotificationTemplateReadService>();
    private readonly INotificationTemplateWriteService _templateWrites = Substitute.For<INotificationTemplateWriteService>();

    [Fact]
    public async Task Handle_SystemTemplate_IsKept()
    {
        var definition = SystemTemplates.All[0];
        var template = NotificationTemplate.CreateSystem(
            definition,
            definition.Code,
            null,
            definition.Translations());
        _templates
            .FindAsync(template.Id, Arg.Any<CancellationToken>())
            .Returns(template);

        await Should.ThrowAsync<InvalidStateException>(() => Sut()
            .Handle(new DeleteTemplateCommand(template.Id)));

        await _templateWrites
            .DidNotReceiveWithAnyArgs()
            .DeleteAsync(default, default);
    }

    private DeleteTemplateHandler Sut()
        => new(_templates, _templateWrites);
}
