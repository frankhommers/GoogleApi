using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GoogleApi.Entities.PlacesNew.Common.Enums;

/// <summary>
/// The Place type values in Table B may be returned as part of a Place Autocomplete (New) response.
/// These types are also supported by includedPrimaryTypes for Place Autocomplete (New) requests.
/// https://developers.google.com/maps/documentation/places/web-service/place-types#table-b
/// </summary>
[JsonConverter(typeof(PlaceLocationTypeBJsonConverter))]
public readonly struct PlaceLocationTypeB : IEquatable<PlaceLocationTypeB>
{
    private readonly string value;

    /// <summary>
    /// Initializes a new instance of the <see cref="PlaceLocationTypeB"/> struct.
    /// </summary>
    /// <param name="value">The Google Places type string value (e.g. "hotel").</param>
    public PlaceLocationTypeB(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Place location type value cannot be null or whitespace.", nameof(value));

        this.value = value.Trim();
    }

    /// <summary>
    /// The underlying Google Places API string value.
    /// </summary>
    public string Value => this.value ?? string.Empty;

    /// <summary>
    /// Administrative Area Level 3.
    /// </summary>
    public static PlaceLocationTypeB AdministrativeAreaLevel3 { get; } = new("administrative_area_level_3");

    /// <summary>
    /// Administrative Area Level 4.
    /// </summary>
    public static PlaceLocationTypeB AdministrativeAreaLevel4 { get; } = new("administrative_area_level_4");

    /// <summary>
    /// Administrative Area Level 5.
    /// </summary>
    public static PlaceLocationTypeB AdministrativeAreaLevel5 { get; } = new("administrative_area_level_5");

    /// <summary>
    /// Administrative Area Level 6.
    /// </summary>
    public static PlaceLocationTypeB AdministrativeAreaLevel6 { get; } = new("administrative_area_level_6");

    /// <summary>
    /// Administrative Area Level 7.
    /// </summary>
    public static PlaceLocationTypeB AdministrativeAreaLevel7 { get; } = new("administrative_area_level_7");

    /// <summary>
    /// Archipelago.
    /// </summary>
    public static PlaceLocationTypeB Archipelago { get; } = new("archipelago");

    /// <summary>
    /// Colloquial Area.
    /// </summary>
    public static PlaceLocationTypeB ColloquialArea { get; } = new("colloquial_area");

    /// <summary>
    /// Continent.
    /// </summary>
    public static PlaceLocationTypeB Continent { get; } = new("continent");

    /// <summary>
    /// Establishment.
    /// </summary>
    public static PlaceLocationTypeB Establishment { get; } = new("establishment");

    /// <summary>
    /// Finance.
    /// </summary>
    public static PlaceLocationTypeB Finance { get; } = new("finance");

    /// <summary>
    /// Floor.
    /// </summary>
    public static PlaceLocationTypeB Floor { get; } = new("floor");

    /// <summary>
    /// Food.
    /// </summary>
    public static PlaceLocationTypeB Food { get; } = new("food");

    /// <summary>
    /// General Contractor.
    /// </summary>
    public static PlaceLocationTypeB GeneralContractor { get; } = new("general_contractor");

    /// <summary>
    /// Geocode.
    /// </summary>
    public static PlaceLocationTypeB Geocode { get; } = new("geocode");

    /// <summary>
    /// Health.
    /// </summary>
    public static PlaceLocationTypeB Health { get; } = new("health");

    /// <summary>
    /// Intersection.
    /// </summary>
    public static PlaceLocationTypeB Intersection { get; } = new("intersection");

    /// <summary>
    /// Landmark.
    /// </summary>
    public static PlaceLocationTypeB Landmark { get; } = new("landmark");

    /// <summary>
    /// Natural Feature.
    /// </summary>
    public static PlaceLocationTypeB NaturalFeature { get; } = new("natural_feature");

    /// <summary>
    /// Neighborhood.
    /// </summary>
    public static PlaceLocationTypeB Neighborhood { get; } = new("neighborhood");

    /// <summary>
    /// Place of Worship.
    /// </summary>
    public static PlaceLocationTypeB PlaceOfWorship { get; } = new("place_of_worship");

    /// <summary>
    /// Plus Code.
    /// </summary>
    public static PlaceLocationTypeB PlusCode { get; } = new("plus_code");

    /// <summary>
    /// Point of Interest.
    /// </summary>
    public static PlaceLocationTypeB PointOfInterest { get; } = new("point_of_interest");

    /// <summary>
    /// Political.
    /// </summary>
    public static PlaceLocationTypeB Political { get; } = new("political");

    /// <summary>
    /// Post Box.
    /// </summary>
    public static PlaceLocationTypeB PostBox { get; } = new("post_box");

    /// <summary>
    /// Postal Code Prefix.
    /// </summary>
    public static PlaceLocationTypeB PostalCodePrefix { get; } = new("postal_code_prefix");

    /// <summary>
    /// Postal Code Suffix.
    /// </summary>
    public static PlaceLocationTypeB PostalCodeSuffix { get; } = new("postal_code_suffix");

    /// <summary>
    /// Postal Town.
    /// </summary>
    public static PlaceLocationTypeB PostalTown { get; } = new("postal_town");

    /// <summary>
    /// Premise.
    /// </summary>
    public static PlaceLocationTypeB Premise { get; } = new("premise");

    /// <summary>
    /// Room.
    /// </summary>
    public static PlaceLocationTypeB Room { get; } = new("room");

    /// <summary>
    /// Route.
    /// </summary>
    public static PlaceLocationTypeB Route { get; } = new("route");

    /// <summary>
    /// Street Address.
    /// </summary>
    public static PlaceLocationTypeB StreetAddress { get; } = new("street_address");

    /// <summary>
    /// Street Number.
    /// </summary>
    public static PlaceLocationTypeB StreetNumber { get; } = new("street_number");

    /// <summary>
    /// Sublocality.
    /// </summary>
    public static PlaceLocationTypeB Sublocality { get; } = new("sublocality");

    /// <summary>
    /// Sublocality Level 1.
    /// </summary>
    public static PlaceLocationTypeB SublocalityLevel1 { get; } = new("sublocality_level_1");

    /// <summary>
    /// Sublocality Level 2.
    /// </summary>
    public static PlaceLocationTypeB SublocalityLevel2 { get; } = new("sublocality_level_2");

    /// <summary>
    /// Sublocality Level 3.
    /// </summary>
    public static PlaceLocationTypeB SublocalityLevel3 { get; } = new("sublocality_level_3");

    /// <summary>
    /// Sublocality Level 4.
    /// </summary>
    public static PlaceLocationTypeB SublocalityLevel4 { get; } = new("sublocality_level_4");

    /// <summary>
    /// Sublocality Level 5.
    /// </summary>
    public static PlaceLocationTypeB SublocalityLevel5 { get; } = new("sublocality_level_5");

    /// <summary>
    /// Subpremise.
    /// </summary>
    public static PlaceLocationTypeB Subpremise { get; } = new("subpremise");

    /// <summary>
    /// Town Square.
    /// </summary>
    public static PlaceLocationTypeB TownSquare { get; } = new("town_square");

    /// <summary>
    /// All known Google Places API values for <see cref="PlaceLocationTypeB"/>.
    /// </summary>
    public static IReadOnlyList<PlaceLocationTypeB> KnownValues { get; } =
    [
        AdministrativeAreaLevel3,
        AdministrativeAreaLevel4,
        AdministrativeAreaLevel5,
        AdministrativeAreaLevel6,
        AdministrativeAreaLevel7,
        Archipelago,
        ColloquialArea,
        Continent,
        Establishment,
        Finance,
        Floor,
        Food,
        GeneralContractor,
        Geocode,
        Health,
        Intersection,
        Landmark,
        NaturalFeature,
        Neighborhood,
        PlaceOfWorship,
        PlusCode,
        PointOfInterest,
        Political,
        PostBox,
        PostalCodePrefix,
        PostalCodeSuffix,
        PostalTown,
        Premise,
        Room,
        Route,
        StreetAddress,
        StreetNumber,
        Sublocality,
        SublocalityLevel1,
        SublocalityLevel2,
        SublocalityLevel3,
        SublocalityLevel4,
        SublocalityLevel5,
        Subpremise,
        TownSquare,
    ];

    private static readonly Dictionary<string, PlaceLocationTypeB> KnownByName = BuildKnownByName();

    private static Dictionary<string, PlaceLocationTypeB> BuildKnownByName()
    {
        var map = new Dictionary<string, PlaceLocationTypeB>(StringComparer.OrdinalIgnoreCase);
        foreach (var item in KnownValues)
        {
            map[item.Value] = item;
            map[item.Value.Replace("_", string.Empty)] = item;
        }
        return map;
    }

    /// <summary>
    /// Parses a string into a <see cref="PlaceLocationTypeB"/>, matching known values (snake_case or PascalCase) or accepting custom Google type strings.
    /// </summary>
    /// <param name="value">The place type string.</param>
    /// <param name="result">The parsed place type.</param>
    /// <returns><c>true</c> if the value is non-empty; otherwise <c>false</c>.</returns>
    public static bool TryParse(string value, out PlaceLocationTypeB result)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            result = default;
            return false;
        }

        var trimmed = value.Trim();
        if (KnownByName.TryGetValue(trimmed, out result))
            return true;

        var normalized = trimmed.Replace("-", string.Empty).Replace("_", string.Empty);
        if (KnownByName.TryGetValue(normalized, out result))
            return true;

        result = new PlaceLocationTypeB(trimmed);
        return true;
    }

    /// <summary>
    /// Implicitly converts a string to a <see cref="PlaceLocationTypeB"/>.
    /// </summary>
    /// <param name="value">The Google Places type string value.</param>
    public static implicit operator PlaceLocationTypeB(string value) => new(value);

    /// <summary>
    /// Implicitly converts a <see cref="PlaceLocationTypeB"/> to its string value.
    /// </summary>
    /// <param name="type">The place location type.</param>
    public static implicit operator string(PlaceLocationTypeB type) => type.Value;

    /// <summary>
    /// Determines whether two <see cref="PlaceLocationTypeB"/> values are equal.
    /// </summary>
    public static bool operator ==(PlaceLocationTypeB left, PlaceLocationTypeB right) => left.Equals(right);

    /// <summary>
    /// Determines whether two <see cref="PlaceLocationTypeB"/> values are not equal.
    /// </summary>
    public static bool operator !=(PlaceLocationTypeB left, PlaceLocationTypeB right) => !left.Equals(right);

    /// <inheritdoc />
    public bool Equals(PlaceLocationTypeB other) => StringComparer.OrdinalIgnoreCase.Equals(this.Value, other.Value);

    /// <inheritdoc />
    public override bool Equals(object obj) => obj is PlaceLocationTypeB other && this.Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(this.Value);

    /// <inheritdoc />
    public override string ToString() => this.Value;
}

internal sealed class PlaceLocationTypeBJsonConverter : JsonConverter<PlaceLocationTypeB>
{
    public override PlaceLocationTypeB Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
            return default;

        if (reader.TokenType == JsonTokenType.String)
        {
            var str = reader.GetString();
            if (string.IsNullOrWhiteSpace(str))
                return default;

            return PlaceLocationTypeB.TryParse(str, out var parsed) ? parsed : new PlaceLocationTypeB(str);
        }

        throw new JsonException($"Unexpected token {reader.TokenType} when parsing PlaceLocationTypeB.");
    }

    public override void Write(Utf8JsonWriter writer, PlaceLocationTypeB value, JsonSerializerOptions options)
    {
        if (string.IsNullOrEmpty(value.Value))
        {
            writer.WriteNullValue();
            return;
        }

        writer.WriteStringValue(value.Value);
    }
}
