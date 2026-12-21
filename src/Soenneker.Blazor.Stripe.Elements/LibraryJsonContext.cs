// Enum-value converters in referenced assemblies are file-local; explicit metadata below handles them.
using Soenneker.Blazor.Stripe.Elements.Configuration.Card;
using Soenneker.Blazor.Stripe.Elements.Configuration.Checkout;
using Soenneker.Blazor.Stripe.Elements.Configuration;
using System.Text.Json.Serialization.Metadata;
using System.Text.Json.Serialization;
using System.Text.Json;
using System;

namespace Soenneker.Blazor.Stripe.Elements;

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull, ReadCommentHandling = JsonCommentHandling.Skip, UseStringEnumConverter = true, Converters = new[] { typeof(StripeAddressAutocompleteModeMetadataConverter), typeof(StripeAddressDisplayNameOptionMetadataConverter), typeof(StripeAddressFieldsPhoneOptionMetadataConverter), typeof(StripeAddressModeMetadataConverter), typeof(StripeAddressValidationPhoneRequiredMetadataConverter), typeof(StripeBillingAddressFieldOptionMetadataConverter), typeof(StripeCardElementIconStyleMetadataConverter), typeof(StripeDeveloperAssistantEnabledMetadataConverter), typeof(StripeElementsCaptureMethodMetadataConverter), typeof(StripeElementsLoaderMetadataConverter), typeof(StripeElementsModeMetadataConverter), typeof(StripeElementsSetupFutureUsageMetadataConverter), typeof(StripeElementsThemeMetadataConverter), typeof(StripeInputsModeMetadataConverter), typeof(StripeLabelsModeMetadataConverter), typeof(StripePaymentElementLayoutTypeMetadataConverter), typeof(StripeSyncAddressCheckboxOptionMetadataConverter), typeof(StripeTermsDisplayOptionMetadataConverter), typeof(StripeWalletDisplayOptionMetadataConverter) })]
[JsonSerializable(typeof(StripeCardBillingDetails))]
[JsonSerializable(typeof(StripeCheckoutConfirmOptions))]
[JsonSerializable(typeof(StripeElementsConfiguration))]
[JsonSerializable(typeof(object))]
[JsonSerializable(typeof(string))]
[JsonSerializable(typeof(bool))]
[JsonSerializable(typeof(int))]
[JsonSerializable(typeof(long))]
[JsonSerializable(typeof(double))]
[JsonSerializable(typeof(decimal))]
[JsonSerializable(typeof(float))]
[JsonSerializable(typeof(System.Text.Json.JsonElement))]
[JsonSerializable(typeof(System.Collections.Generic.Dictionary<string, object?>))]
[JsonSerializable(typeof(System.Collections.Generic.List<object?>))]
[JsonSerializable(typeof(string[]))]
[JsonSerializable(typeof(object[]))]
internal partial class LibraryJsonContext : JsonSerializerContext
{
    // The metadata context needs a visible converter declaration before enum source generation.
    internal static T ReadEnum<T>(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options, JsonConverter<T> converter, string error)
    {
        try
        {
            return converter.Read(ref reader, type, options)!;
        }
        catch (JsonException)
        {
            throw new JsonException(error);
        }
    }

    internal static JsonTypeInfo<T> Get<T>() =>
        (JsonTypeInfo<T>)MetadataOptionsHolder.Value.GetTypeInfo(typeof(T));

    private static class MetadataOptionsHolder
    {
        internal static readonly JsonSerializerOptions Value = CreateMetadataOptions();
    }

    private static JsonSerializerOptions CreateMetadataOptions()
    {
        var options = new JsonSerializerOptions(Default.Options) { TypeInfoResolver = new MetadataResolver() };
        options.Converters.Add(new CurrencyCodeMetadataConverter());
        options.MakeReadOnly();
        return options;
    }

    private sealed class MetadataResolver : IJsonTypeInfoResolver
    {
        public JsonTypeInfo? GetTypeInfo(Type type, JsonSerializerOptions options)
        {
            if (type == typeof(Soenneker.Enums.CurrencyCodes.CurrencyCode))
                return JsonMetadataServices.CreateValueInfo<Soenneker.Enums.CurrencyCodes.CurrencyCode>(options, new CurrencyCodeMetadataConverter());
            return ((IJsonTypeInfoResolver)Default).GetTypeInfo(type, options);
        }
    }

    internal static JsonSerializerOptions WithContext(JsonSerializerContext? additionalContext)
    {
        JsonSerializerOptions defaults = Get<object>().Options;
        if (additionalContext is null)
            return defaults;
        var options = new JsonSerializerOptions(defaults)
        {
            TypeInfoResolver = JsonTypeInfoResolver.Combine(defaults.TypeInfoResolver!, additionalContext)
        };
        options.MakeReadOnly();
        return options;
    }
}

internal sealed class StripeAddressAutocompleteModeMetadataConverter : JsonConverter<Soenneker.Blazor.Stripe.Elements.Enums.StripeAddressAutocompleteMode>
{
    private static readonly Soenneker.Blazor.Stripe.Elements.Enums.StripeAddressAutocompleteModeJsonConverter _converter = new();

    public override Soenneker.Blazor.Stripe.Elements.Enums.StripeAddressAutocompleteMode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        LibraryJsonContext.ReadEnum(ref reader, typeToConvert, options, _converter, "Unknown StripeAddressAutocompleteMode value.");

    public override void Write(Utf8JsonWriter writer, Soenneker.Blazor.Stripe.Elements.Enums.StripeAddressAutocompleteMode value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.Value);
}

internal sealed class StripeAddressDisplayNameOptionMetadataConverter : JsonConverter<Soenneker.Blazor.Stripe.Elements.Enums.StripeAddressDisplayNameOption>
{
    private static readonly Soenneker.Blazor.Stripe.Elements.Enums.StripeAddressDisplayNameOptionJsonConverter _converter = new();

    public override Soenneker.Blazor.Stripe.Elements.Enums.StripeAddressDisplayNameOption Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        LibraryJsonContext.ReadEnum(ref reader, typeToConvert, options, _converter, "Unknown StripeAddressDisplayNameOption value.");

    public override void Write(Utf8JsonWriter writer, Soenneker.Blazor.Stripe.Elements.Enums.StripeAddressDisplayNameOption value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.Value);
}

internal sealed class StripeAddressFieldsPhoneOptionMetadataConverter : JsonConverter<Soenneker.Blazor.Stripe.Elements.Enums.StripeAddressFieldsPhoneOption>
{
    private static readonly Soenneker.Blazor.Stripe.Elements.Enums.StripeAddressFieldsPhoneOptionJsonConverter _converter = new();

    public override Soenneker.Blazor.Stripe.Elements.Enums.StripeAddressFieldsPhoneOption Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        LibraryJsonContext.ReadEnum(ref reader, typeToConvert, options, _converter, "Unknown StripeAddressFieldsPhoneOption value.");

    public override void Write(Utf8JsonWriter writer, Soenneker.Blazor.Stripe.Elements.Enums.StripeAddressFieldsPhoneOption value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.Value);
}

internal sealed class StripeAddressModeMetadataConverter : JsonConverter<Soenneker.Blazor.Stripe.Elements.Enums.StripeAddressMode>
{
    private static readonly Soenneker.Blazor.Stripe.Elements.Enums.StripeAddressModeJsonConverter _converter = new();

    public override Soenneker.Blazor.Stripe.Elements.Enums.StripeAddressMode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        LibraryJsonContext.ReadEnum(ref reader, typeToConvert, options, _converter, "Unknown StripeAddressMode value.");

    public override void Write(Utf8JsonWriter writer, Soenneker.Blazor.Stripe.Elements.Enums.StripeAddressMode value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.Value);
}

internal sealed class StripeAddressValidationPhoneRequiredMetadataConverter : JsonConverter<Soenneker.Blazor.Stripe.Elements.Enums.StripeAddressValidationPhoneRequired>
{
    private static readonly Soenneker.Blazor.Stripe.Elements.Enums.StripeAddressValidationPhoneRequiredJsonConverter _converter = new();

    public override Soenneker.Blazor.Stripe.Elements.Enums.StripeAddressValidationPhoneRequired Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        LibraryJsonContext.ReadEnum(ref reader, typeToConvert, options, _converter, "Unknown StripeAddressValidationPhoneRequired value.");

    public override void Write(Utf8JsonWriter writer, Soenneker.Blazor.Stripe.Elements.Enums.StripeAddressValidationPhoneRequired value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.Value);
}

internal sealed class StripeBillingAddressFieldOptionMetadataConverter : JsonConverter<Soenneker.Blazor.Stripe.Elements.Enums.StripeBillingAddressFieldOption>
{
    private static readonly Soenneker.Blazor.Stripe.Elements.Enums.StripeBillingAddressFieldOptionJsonConverter _converter = new();

    public override Soenneker.Blazor.Stripe.Elements.Enums.StripeBillingAddressFieldOption Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        LibraryJsonContext.ReadEnum(ref reader, typeToConvert, options, _converter, "Unknown StripeBillingAddressFieldOption value.");

    public override void Write(Utf8JsonWriter writer, Soenneker.Blazor.Stripe.Elements.Enums.StripeBillingAddressFieldOption value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.Value);
}

internal sealed class StripeCardElementIconStyleMetadataConverter : JsonConverter<Soenneker.Blazor.Stripe.Elements.Enums.StripeCardElementIconStyle>
{
    private static readonly Soenneker.Blazor.Stripe.Elements.Enums.StripeCardElementIconStyleJsonConverter _converter = new();

    public override Soenneker.Blazor.Stripe.Elements.Enums.StripeCardElementIconStyle Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        LibraryJsonContext.ReadEnum(ref reader, typeToConvert, options, _converter, "Unknown StripeCardElementIconStyle value.");

    public override void Write(Utf8JsonWriter writer, Soenneker.Blazor.Stripe.Elements.Enums.StripeCardElementIconStyle value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.Value);
}

internal sealed class StripeDeveloperAssistantEnabledMetadataConverter : JsonConverter<Soenneker.Blazor.Stripe.Elements.Enums.StripeDeveloperAssistantEnabled>
{
    private static readonly Soenneker.Blazor.Stripe.Elements.Enums.StripeDeveloperAssistantEnabledJsonConverter _converter = new();

    public override Soenneker.Blazor.Stripe.Elements.Enums.StripeDeveloperAssistantEnabled Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        LibraryJsonContext.ReadEnum(ref reader, typeToConvert, options, _converter, "Unknown StripeDeveloperAssistantEnabled value.");

    public override void Write(Utf8JsonWriter writer, Soenneker.Blazor.Stripe.Elements.Enums.StripeDeveloperAssistantEnabled value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.Value);
}

internal sealed class StripeElementsCaptureMethodMetadataConverter : JsonConverter<Soenneker.Blazor.Stripe.Elements.Enums.StripeElementsCaptureMethod>
{
    private static readonly Soenneker.Blazor.Stripe.Elements.Enums.StripeElementsCaptureMethodJsonConverter _converter = new();

    public override Soenneker.Blazor.Stripe.Elements.Enums.StripeElementsCaptureMethod Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        LibraryJsonContext.ReadEnum(ref reader, typeToConvert, options, _converter, "Unknown StripeElementsCaptureMethod value.");

    public override void Write(Utf8JsonWriter writer, Soenneker.Blazor.Stripe.Elements.Enums.StripeElementsCaptureMethod value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.Value);
}

internal sealed class StripeElementsLoaderMetadataConverter : JsonConverter<Soenneker.Blazor.Stripe.Elements.Enums.StripeElementsLoader>
{
    private static readonly Soenneker.Blazor.Stripe.Elements.Enums.StripeElementsLoaderJsonConverter _converter = new();

    public override Soenneker.Blazor.Stripe.Elements.Enums.StripeElementsLoader Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        LibraryJsonContext.ReadEnum(ref reader, typeToConvert, options, _converter, "Unknown StripeElementsLoader value.");

    public override void Write(Utf8JsonWriter writer, Soenneker.Blazor.Stripe.Elements.Enums.StripeElementsLoader value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.Value);
}

internal sealed class StripeElementsModeMetadataConverter : JsonConverter<Soenneker.Blazor.Stripe.Elements.Enums.StripeElementsMode>
{
    private static readonly Soenneker.Blazor.Stripe.Elements.Enums.StripeElementsModeJsonConverter _converter = new();

    public override Soenneker.Blazor.Stripe.Elements.Enums.StripeElementsMode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        LibraryJsonContext.ReadEnum(ref reader, typeToConvert, options, _converter, "Unknown StripeElementsMode value.");

    public override void Write(Utf8JsonWriter writer, Soenneker.Blazor.Stripe.Elements.Enums.StripeElementsMode value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.Value);
}

internal sealed class StripeElementsSetupFutureUsageMetadataConverter : JsonConverter<Soenneker.Blazor.Stripe.Elements.Enums.StripeElementsSetupFutureUsage>
{
    private static readonly Soenneker.Blazor.Stripe.Elements.Enums.StripeElementsSetupFutureUsageJsonConverter _converter = new();

    public override Soenneker.Blazor.Stripe.Elements.Enums.StripeElementsSetupFutureUsage Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        LibraryJsonContext.ReadEnum(ref reader, typeToConvert, options, _converter, "Unknown StripeElementsSetupFutureUsage value.");

    public override void Write(Utf8JsonWriter writer, Soenneker.Blazor.Stripe.Elements.Enums.StripeElementsSetupFutureUsage value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.Value);
}

internal sealed class StripeElementsThemeMetadataConverter : JsonConverter<Soenneker.Blazor.Stripe.Elements.Enums.StripeElementsTheme>
{
    private static readonly Soenneker.Blazor.Stripe.Elements.Enums.StripeElementsThemeJsonConverter _converter = new();

    public override Soenneker.Blazor.Stripe.Elements.Enums.StripeElementsTheme Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        LibraryJsonContext.ReadEnum(ref reader, typeToConvert, options, _converter, "Unknown StripeElementsTheme value.");

    public override void Write(Utf8JsonWriter writer, Soenneker.Blazor.Stripe.Elements.Enums.StripeElementsTheme value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.Value);
}

internal sealed class StripeInputsModeMetadataConverter : JsonConverter<Soenneker.Blazor.Stripe.Elements.Enums.StripeInputsMode>
{
    private static readonly Soenneker.Blazor.Stripe.Elements.Enums.StripeInputsModeJsonConverter _converter = new();

    public override Soenneker.Blazor.Stripe.Elements.Enums.StripeInputsMode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        LibraryJsonContext.ReadEnum(ref reader, typeToConvert, options, _converter, "Unknown StripeInputsMode value.");

    public override void Write(Utf8JsonWriter writer, Soenneker.Blazor.Stripe.Elements.Enums.StripeInputsMode value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.Value);
}

internal sealed class StripeLabelsModeMetadataConverter : JsonConverter<Soenneker.Blazor.Stripe.Elements.Enums.StripeLabelsMode>
{
    private static readonly Soenneker.Blazor.Stripe.Elements.Enums.StripeLabelsModeJsonConverter _converter = new();

    public override Soenneker.Blazor.Stripe.Elements.Enums.StripeLabelsMode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        LibraryJsonContext.ReadEnum(ref reader, typeToConvert, options, _converter, "Unknown StripeLabelsMode value.");

    public override void Write(Utf8JsonWriter writer, Soenneker.Blazor.Stripe.Elements.Enums.StripeLabelsMode value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.Value);
}

internal sealed class StripePaymentElementLayoutTypeMetadataConverter : JsonConverter<Soenneker.Blazor.Stripe.Elements.Enums.StripePaymentElementLayoutType>
{
    private static readonly Soenneker.Blazor.Stripe.Elements.Enums.StripePaymentElementLayoutTypeJsonConverter _converter = new();

    public override Soenneker.Blazor.Stripe.Elements.Enums.StripePaymentElementLayoutType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        LibraryJsonContext.ReadEnum(ref reader, typeToConvert, options, _converter, "Unknown StripePaymentElementLayoutType value.");

    public override void Write(Utf8JsonWriter writer, Soenneker.Blazor.Stripe.Elements.Enums.StripePaymentElementLayoutType value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.Value);
}

internal sealed class StripeSyncAddressCheckboxOptionMetadataConverter : JsonConverter<Soenneker.Blazor.Stripe.Elements.Enums.StripeSyncAddressCheckboxOption>
{
    private static readonly Soenneker.Blazor.Stripe.Elements.Enums.StripeSyncAddressCheckboxOptionJsonConverter _converter = new();

    public override Soenneker.Blazor.Stripe.Elements.Enums.StripeSyncAddressCheckboxOption Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        LibraryJsonContext.ReadEnum(ref reader, typeToConvert, options, _converter, "Unknown StripeSyncAddressCheckboxOption value.");

    public override void Write(Utf8JsonWriter writer, Soenneker.Blazor.Stripe.Elements.Enums.StripeSyncAddressCheckboxOption value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.Value);
}

internal sealed class StripeTermsDisplayOptionMetadataConverter : JsonConverter<Soenneker.Blazor.Stripe.Elements.Enums.StripeTermsDisplayOption>
{
    private static readonly Soenneker.Blazor.Stripe.Elements.Enums.StripeTermsDisplayOptionJsonConverter _converter = new();

    public override Soenneker.Blazor.Stripe.Elements.Enums.StripeTermsDisplayOption Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        LibraryJsonContext.ReadEnum(ref reader, typeToConvert, options, _converter, "Unknown StripeTermsDisplayOption value.");

    public override void Write(Utf8JsonWriter writer, Soenneker.Blazor.Stripe.Elements.Enums.StripeTermsDisplayOption value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.Value);
}

internal sealed class StripeWalletDisplayOptionMetadataConverter : JsonConverter<Soenneker.Blazor.Stripe.Elements.Enums.StripeWalletDisplayOption>
{
    private static readonly Soenneker.Blazor.Stripe.Elements.Enums.StripeWalletDisplayOptionJsonConverter _converter = new();

    public override Soenneker.Blazor.Stripe.Elements.Enums.StripeWalletDisplayOption Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        LibraryJsonContext.ReadEnum(ref reader, typeToConvert, options, _converter, "Unknown StripeWalletDisplayOption value.");

    public override void Write(Utf8JsonWriter writer, Soenneker.Blazor.Stripe.Elements.Enums.StripeWalletDisplayOption value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.Value);
}

internal sealed class CurrencyCodeMetadataConverter : JsonConverter<Soenneker.Enums.CurrencyCodes.CurrencyCode>
{
    private static readonly Soenneker.Enums.CurrencyCodes.CurrencyCodeJsonConverter _converter = new();

    public override Soenneker.Enums.CurrencyCodes.CurrencyCode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        LibraryJsonContext.ReadEnum(ref reader, typeToConvert, options, _converter, "Unknown CurrencyCode value.");

    public override void Write(Utf8JsonWriter writer, Soenneker.Enums.CurrencyCodes.CurrencyCode value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.Value);
}
