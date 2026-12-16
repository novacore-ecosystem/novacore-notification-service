using System.Text.RegularExpressions;

using NovaCore.BuildingBlock.Domain.Abstractions;
using NovaCore.BuildingBlock.Domain.Attributes;

namespace NovaCore.Notifications.UnitTests.Domain;

public sealed class AuditedSecretTests
{
    private static readonly Regex SecretName = new("Password|Secret|Token|Hash|ApiKey|PrivateKey|ServiceKey|ConnectionString|Credential|Settings$");

    [Fact]
    public void AuditedEntities_IgnoreEveryPropertyThatHoldsASecret()
    {
        var exposed = typeof(NovaCore.Notifications.Domain.Channels.NotificationChannel).Assembly
            .GetTypes()
            .Where(type => typeof(IAuditable).IsAssignableFrom(type))
            .SelectMany(type => type.GetProperties())
            .Where(HoldsSecret)
            .Where(property => !property.IsDefined(
                typeof(AuditIgnoreAttribute),
                inherit: true))
            .Select(property => $"{property.DeclaringType!.Name}.{property.Name}");

        Assert.Empty(exposed);
    }

    private static bool HoldsSecret(System.Reflection.PropertyInfo property) =>
        SecretName.IsMatch(property.Name) && !property.PropertyType.IsValueType && !IsNavigation(
            property.PropertyType);

    private static bool IsNavigation(Type type) =>
        type.IsGenericType && type
            .GetGenericArguments()
            .All(argument => argument.Assembly == typeof(NovaCore.Notifications.Domain.Channels.NotificationChannel).Assembly);
}
