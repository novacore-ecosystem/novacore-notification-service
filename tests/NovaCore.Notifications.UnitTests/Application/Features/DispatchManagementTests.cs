using Microsoft.Extensions.Options;
using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.Notifications.Application.Abstractions.Delivery;
using NovaCore.Notifications.Application.Abstractions.Tenancy;
using NovaCore.Notifications.Application.Common.Delivery;
using NovaCore.Notifications.Application.Features.Dispatches.Commands.CancelDispatches;
using NovaCore.Notifications.Application.Features.Dispatches.Commands.PauseDispatches;
using NovaCore.Notifications.Application.Features.Dispatches.Commands.SendDispatchNow;
using NovaCore.Notifications.Application.Features.Dispatches.DTOs;
using NovaCore.Notifications.Domain.Dispatches;
using NovaCore.Notifications.Domain.Dispatches.Definitions;

namespace NovaCore.Notifications.UnitTests.Application.Features;

public sealed class DispatchManagementTests
{
    private readonly IDispatchStore _store = Substitute.For<IDispatchStore>();
    private readonly IDispatchExecutor _executor = Substitute.For<IDispatchExecutor>();
    private readonly ITenantContext _tenant = Substitute.For<ITenantContext>();

    [Fact]
    public async Task Pause_AsATenant_CannotReachAnotherTenant()
    {
        var tenantId = Guid.CreateVersion7();
        _tenant.TenantId.Returns(tenantId);
        var filter = new DispatchFilter
        {
            TenantId = Guid.CreateVersion7(),
        };
        var handler = new PauseDispatchesHandler(_store, _tenant);

        await handler.Handle(new PauseDispatchesCommand(filter, "flood"));

        await _store.Received(1).PauseAsync(
            Arg.Is<DispatchFilter>(x => x!.TenantId == tenantId),
            "flood",
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public void Cancel_WithoutCriteria_IsRefused()
    {
        var command = new CancelDispatchesCommand(new DispatchFilter());

        new CancelDispatchesValidator().Validate(command)
            .IsValid
            .ShouldBeFalse();
    }

    [Fact]
    public async Task SendNow_EntryThatCannotBeClaimed_ThrowsConflict()
    {
        var dispatch = Dispatch();
        _store
            .FindAsync(
                dispatch.Id,
                null,
                Arg.Any<CancellationToken>())
            .Returns(dispatch);

        await Should.ThrowAsync<ConflictException>(() => SendNow()
            .Handle(new SendDispatchNowCommand(dispatch.Id)));
        await _executor
            .DidNotReceiveWithAnyArgs()
            .ForceAsync(default!, default);
    }

    [Fact]
    public async Task SendNow_ClaimedEntry_IsSentAtOnce()
    {
        var dispatch = Dispatch();
        _store
            .FindAsync(
                dispatch.Id,
                null,
                Arg.Any<CancellationToken>())
            .Returns(dispatch);
        _store
            .ClaimAsync(
                dispatch.Id,
                null,
                Arg.Any<TimeSpan>(),
                Arg.Any<CancellationToken>())
            .Returns(dispatch);

        await SendNow().Handle(new SendDispatchNowCommand(dispatch.Id));

        await _executor
            .Received(1)
            .ForceAsync(dispatch, Arg.Any<CancellationToken>());
    }

    private SendDispatchNowHandler SendNow()
        => new(
            _store,
            _executor,
            _tenant,
            Options.Create(new DispatchSettings()));

    private static NotificationDispatch Dispatch()
    {
        var message = new DispatchMessage
        {
            Channel = ChannelType.Email,
            Recipient = "a@b.c",
            Subject = "s",
            Body = "b",
            ReferenceType = "t",
            ReferenceId = "1",
        };

        return NotificationDispatch.Create(
            message,
            DateTime.UtcNow,
            TimeSpan.FromMinutes(1));
    }
}
