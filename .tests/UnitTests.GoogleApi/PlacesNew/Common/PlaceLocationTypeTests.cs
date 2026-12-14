using System.Linq;
using System.Text.Json;
using GoogleApi.Entities.Common.Converters.Factories;
using GoogleApi.Entities.PlacesNew.Common;
using GoogleApi.Entities.PlacesNew.Common.Enums;
using GoogleApi.Entities.PlacesNew.Search.NearBy.Request;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTests.GoogleApi.PlacesNew.Common;

[TestClass]
public class PlaceLocationTypeTests
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverterFactory() }
    };

    [TestMethod]
    public void RequestSerializesKnownAndCustomStringTypes()
    {
        var request = new PlacesNewNearBySearchRequest
        {
            IncludedTypes = [PlaceLocationTypeA.Hotel, PlaceLocationTypeA.AustrianRestaurant, "future_alpine_hut"]
        };

        var json = JsonSerializer.Serialize(request, SerializerOptions);

        Assert.IsTrue(json.Contains("\"hotel\""), json);
        Assert.IsTrue(json.Contains("\"austrian_restaurant\""), json);
        Assert.IsTrue(json.Contains("\"future_alpine_hut\""), json);
    }

    [TestMethod]
    public void PlaceResponsePreservesUnknownFuturePlaceTypes()
    {
        const string json = """
        {
          "id": "test-place",
          "primaryType": "future_alpine_hut",
          "types": ["hotel", "austrian_restaurant", "future_alpine_hut"]
        }
        """;

        var place = JsonSerializer.Deserialize<Place>(json, SerializerOptions);

        Assert.IsNotNull(place);
        Assert.AreEqual(new PlaceLocationTypeAb("future_alpine_hut"), place.PrimaryType);
        Assert.AreEqual("future_alpine_hut", place.PrimaryType?.Value);

        var types = place.Types.ToList();
        Assert.AreEqual(3, types.Count);
        Assert.AreEqual(PlaceLocationTypeAb.Hotel, types[0]);
        Assert.AreEqual(PlaceLocationTypeAb.AustrianRestaurant, types[1]);
        Assert.AreEqual(new PlaceLocationTypeAb("future_alpine_hut"), types[2]);
    }

    [TestMethod]
    public void EqualityAndTryParseSupportCaseInsensitiveAndPascalCase()
    {
        Assert.AreEqual(PlaceLocationTypeA.BedAndBreakfast, new PlaceLocationTypeA("BED_AND_BREAKFAST"));
        Assert.IsTrue(PlaceLocationTypeA.TryParse("BedAndBreakfast", out var parsedPascal));
        Assert.AreEqual(PlaceLocationTypeA.BedAndBreakfast, parsedPascal);
        Assert.AreEqual("bed_and_breakfast", parsedPascal.Value);

        Assert.IsTrue(PlaceLocationTypeA.TryParse("custom_google_type", out var parsedCustom));
        Assert.AreEqual("custom_google_type", parsedCustom.Value);

        PlaceLocationTypeAb widened = PlaceLocationTypeA.SkiResort;
        Assert.AreEqual(PlaceLocationTypeAb.SkiResort, widened);
    }

    [TestMethod]
    public void KnownValuesCountsMatchGoogleDocumentation()
    {
        Assert.AreEqual(478, PlaceLocationTypeA.KnownValues.Count);
        Assert.AreEqual(40, PlaceLocationTypeB.KnownValues.Count);
        Assert.AreEqual(518, PlaceLocationTypeAb.KnownValues.Count);
    }
}
