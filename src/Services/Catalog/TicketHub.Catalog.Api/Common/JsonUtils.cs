using System.Text.Json;

namespace TicketHub.Catalog.Api.Common;

public static class JsonUtils
{
    public static readonly JsonSerializerOptions JsonSerializerWebOptions = new(JsonSerializerDefaults.Web);
}