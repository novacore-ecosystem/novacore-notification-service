using NovaCore.Notifications.Domain.Campaigns.Enums;
using NovaCore.Notifications.Domain.Campaigns.ValueObjects;

namespace NovaCore.Notifications.Domain.Campaigns;

public sealed class NotificationCampaign : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Longest name.</summary>
    public const int MaxNameLength = 200;

    /// <summary>Name shown to operators.</summary>
    public string Name { get; private set; } = string.Empty;
    /// <summary>What the campaign is for.</summary>
    public string Description { get; private set; } = string.Empty;
    /// <summary>Audience of the campaign.</summary>
    public Guid GroupId { get; private set; }
    /// <summary>Lifecycle state.</summary>
    public CampaignStatus Status { get; private set; }
    /// <summary>When it runs.</summary>
    public CampaignSchedule Schedule { get; private set; } = new();
    /// <summary>What it sends.</summary>
    public List<NotificationTarget> Targets { get; private set; } = [];
    /// <summary>Moment of the last run.</summary>
    public DateTime? LastExecutedAt { get; private set; }
    /// <summary>Moment of the next run.</summary>
    public DateTime? NextExecutionAt { get; private set; }

    private NotificationCampaign()
    {
    }

    #region Definition

    // What is sent, to whom and when.

    /// <summary>
    /// Creates a draft campaign.
    /// </summary>
    /// <param name="name">Name</param>
    /// <param name="description">Description</param>
    /// <param name="groupId">Audience group</param>
    /// <param name="schedule">Schedule</param>
    /// <param name="targets">Targets</param>
    /// <returns>The campaign</returns>
    public static NotificationCampaign Create(
        string name,
        string? description,
        Guid groupId,
        CampaignSchedule schedule,
        IEnumerable<NotificationTarget> targets)
    {
        var campaign = new NotificationCampaign
        {
            Id = Guid.CreateVersion7(),
            Status = CampaignStatus.Draft,
        };
        campaign.Update(
            name,
            description,
            groupId,
            schedule,
            targets);

        return campaign;
    }

    /// <summary>
    /// Replaces the definition of a campaign that is not running.
    /// </summary>
    /// <param name="name">Name</param>
    /// <param name="description">Description</param>
    /// <param name="groupId">Audience group</param>
    /// <param name="schedule">Schedule</param>
    /// <param name="targets">Targets</param>
    public void Update(
        string name,
        string? description,
        Guid groupId,
        CampaignSchedule schedule,
        IEnumerable<NotificationTarget> targets)
    {
        if (Status is not (CampaignStatus.Draft or CampaignStatus.Paused))
            throw ExceptionFactory.InvalidStatus($"A campaign in {Status} status cannot change.");

        if (groupId == Guid.Empty)
            throw ExceptionFactory.RequiredField("A campaign needs a group.");

        Name = Guard.Required(
            name,
            MaxNameLength,
            "Name");
        Description = description?.Trim() ?? string.Empty;
        GroupId = groupId;
        Schedule = schedule;
        Targets = NotificationTarget.Validate(targets);
        NextExecutionAt = schedule.StartAt;
    }

    #endregion

    #region Lifecycle

    // Moving the campaign between its states.

    /// <summary>
    /// Starts or resumes the schedule.
    /// </summary>
    public void Activate()
    {
        if (Status is not (CampaignStatus.Draft or CampaignStatus.Paused))
            throw ExceptionFactory.InvalidStatus($"Cannot activate a campaign in {Status} status.");

        Status = CampaignStatus.Active;
    }

    /// <summary>
    /// Stops the schedule for now.
    /// </summary>
    public void Pause()
    {
        if (Status != CampaignStatus.Active)
            throw ExceptionFactory.InvalidStatus($"Cannot pause a campaign in {Status} status.");

        Status = CampaignStatus.Paused;
    }

    /// <summary>
    /// Retires the campaign.
    /// </summary>
    public void Disable()
    {
        if (Status == CampaignStatus.Disabled)
            throw ExceptionFactory.InvalidStatus("The campaign is already disabled.");

        Status = CampaignStatus.Disabled;
        NextExecutionAt = null;
    }

    #endregion

    #region Execution

    // Recording runs.

    /// <summary>
    /// Whether a run is due.
    /// </summary>
    /// <param name="now">Current time in UTC</param>
    /// <returns>True when due</returns>
    public bool IsDue(DateTime now)
        => Status == CampaignStatus.Active && NextExecutionAt <= now;

    /// <summary>
    /// Records a run and plans the next one; with none inside the window the campaign completes.
    /// </summary>
    /// <param name="executedAt">Moment of the run</param>
    /// <param name="nextAt">Next moment of the schedule, if any</param>
    public void RecordExecution(
        DateTime executedAt,
        DateTime? nextAt)
    {
        LastExecutedAt = executedAt;

        var isOver = nextAt is null || nextAt > Schedule.EndAt;
        NextExecutionAt = isOver
            ? null
            : nextAt;

        if (isOver)
            Status = CampaignStatus.Completed;
    }

    #endregion
}
