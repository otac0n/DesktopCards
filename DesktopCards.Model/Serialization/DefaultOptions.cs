namespace DesktopCards.Model.Serialization
{
    using System.Text.Json;
    using System.Text.Json.Serialization;

    public static class DefaultOptions
    {
        public static JsonSerializerOptions Instance { get; } = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Converters =
            {
                new JsonStringEnumConverter(JsonNamingPolicy.CamelCase),
                new JsonGenericDiscriminatorConverter(),
                new JsonPointConverter(),
            },
        };
    }
}
