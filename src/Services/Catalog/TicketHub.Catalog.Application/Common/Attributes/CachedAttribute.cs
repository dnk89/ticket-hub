namespace TicketHub.Catalog.Application.Common.Attributes;

[AttributeUsage(AttributeTargets.Class)]
public class CachedAttribute(string key, int expireInSeconds = 10) : Attribute
{
    public int ExpireInSeconds { get; } = expireInSeconds;
    public string Key { get; } = key;
}