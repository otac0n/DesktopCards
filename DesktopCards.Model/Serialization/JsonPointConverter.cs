namespace DesktopCards.Model.Serialization
{
    using System;
    using System.Drawing;
    using System.Text.Json;
    using System.Text.Json.Serialization;

    public sealed class JsonPointConverter : JsonConverter<Point>
    {
        public override Point Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.StartArray)
            {
                reader.Read();
                var x = reader.GetInt32();
                reader.Read();
                var y = reader.GetInt32();

                if (!reader.Read() || reader.TokenType != JsonTokenType.EndArray)
                {
                    throw new JsonException($"Expected end of array for {nameof(Point)}.");
                }

                return new(x, y);
            }

            throw new JsonException($"Expected start of array for {nameof(Point)}.");
        }

        public override void Write(Utf8JsonWriter writer, Point value, JsonSerializerOptions options)
        {
            writer.WriteStartArray();
            writer.WriteNumberValue(value.X);
            writer.WriteNumberValue(value.Y);
            writer.WriteEndArray();
        }
    }
}
