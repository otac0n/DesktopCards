namespace DesktopCards.Model.Serialization
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using System.Text.Json;
    using System.Text.Json.Serialization;

    public sealed class JsonGenericDiscriminatorConverter : JsonConverterFactory
    {
        private static readonly Dictionary<Type, TypeReg?> ConverterLookup = [];

        /// <inheritdoc/>
        public sealed override bool CanConvert(Type typeToConvert) => GetConverterForType(typeToConvert) != null;

        /// <inheritdoc/>
        public sealed override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options) =>
            (JsonConverter)Activator.CreateInstance(typeof(DiscriminatorConverter<>).MakeGenericType(typeToConvert), GetConverterForType(typeToConvert))!;

        private static TypeReg? GetConverterForType(Type typeToConvert)
        {
            TypeReg? reg = null;
            lock (ConverterLookup)
            {
                if (ConverterLookup.TryGetValue(typeToConvert, out reg))
                {
                    return reg;
                }
            }

            if (typeToConvert.IsGenericType)
            {
                var t = typeToConvert.GetGenericTypeDefinition();
                var attr = t.GetCustomAttributes<JsonGenericPolymorphicAttribute>(inherit: false)?.FirstOrDefault();
                if (attr != null)
                {
                    var typeLookup = t.GetCustomAttributes<JsonGenericDerivedTypeAttribute>(inherit: false).ToDictionary(a => a.TypeDiscriminator, a => a.DerivedType);
                    var discLookup = typeLookup.ToDictionary(k => k.Value, k => k.Key);
                    reg = new TypeReg
                    {
                        DiscriminatorField = attr.TypeDiscriminatorPropertyName ?? "$type",
                        GetDiscriminator = type =>
                        {
                            discLookup.TryGetValue(type, out var disc);
                            return disc;
                        },
                        ResolveType = disc =>
                        {
                            typeLookup.TryGetValue(disc, out var type);
                            return type;
                        },
                    };
                }
            }

            lock (ConverterLookup)
            {
                return ConverterLookup[typeToConvert] = reg;
            }
        }

        private class TypeReg
        {
            public required string DiscriminatorField { get; init; }

            public required Func<string, Type?> ResolveType { get; init; }

            public required Func<Type, string?> GetDiscriminator { get; init; }
        }

        private sealed class DiscriminatorConverter<TOut>(TypeReg parent) : JsonConverter<TOut>
        {
            /// <inheritdoc/>
            public override TOut? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                using var doc = JsonDocument.ParseValue(ref reader);
                if (!doc.RootElement.TryGetProperty(parent.DiscriminatorField, out var disc))
                {
                    throw new JsonException($"Missing '{parent.DiscriminatorField}' discriminator.");
                }

                var key = disc.GetString() ?? throw new JsonException($"'{parent.DiscriminatorField}' was null.");

                if (parent.ResolveType(key) is not Type openType)
                {
                    throw new JsonException($"Unknown '{parent.DiscriminatorField}' discriminator '{key}'.");
                }

                return (TOut?)doc.RootElement.Deserialize(openType.MakeGenericType(typeToConvert.GetGenericArguments()), options);
            }

            /// <inheritdoc/>
            public override void Write(Utf8JsonWriter writer, TOut value, JsonSerializerOptions options)
            {
                var concreteType = value!.GetType();
                var openGeneric = concreteType.GetGenericTypeDefinition();

                if (parent.GetDiscriminator(openGeneric) is not string discriminator)
                {
                    throw new JsonException($"No discriminator registered for '{concreteType.Name}'.");
                }

                static bool IsDefaultIgnored(object? propValue, Type type, JsonSerializerOptions options) =>
                    options.DefaultIgnoreCondition switch
                    {
                        JsonIgnoreCondition.WhenWritingNull => propValue is null,
                        JsonIgnoreCondition.WhenWritingDefault => propValue is null || (type.IsValueType && propValue.Equals(Activator.CreateInstance(type))),
                        _ => false,
                    };

                writer.WriteStartObject();
                writer.WriteString(parent.DiscriminatorField, discriminator);
                var typeInfo = options.GetTypeInfo(concreteType);
                var debuggingName = concreteType.Name;
                foreach (var prop in typeInfo.Properties)
                {
                    if (prop.Get is null)
                    {
                        continue;
                    }

                    var propValue = prop.Get(value);
                    if (IsDefaultIgnored(propValue, prop.PropertyType, options))
                    {
                        continue;
                    }

                    writer.WritePropertyName(prop.Name);
                    JsonSerializer.Serialize(writer, propValue, prop.PropertyType, options);
                }

                writer.WriteEndObject();
            }
        }
    }
}
