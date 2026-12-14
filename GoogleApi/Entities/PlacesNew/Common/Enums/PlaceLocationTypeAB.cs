using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GoogleApi.Entities.PlacesNew.Common.Enums;

/// <summary>
/// Place Location Type A and B.
/// https://developers.google.com/maps/documentation/places/web-service/place-types#table-a
/// https://developers.google.com/maps/documentation/places/web-service/place-types#table-b
/// </summary>
[JsonConverter(typeof(PlaceLocationTypeAbJsonConverter))]
public readonly struct PlaceLocationTypeAb : IEquatable<PlaceLocationTypeAb>
{
    private readonly string value;

    /// <summary>
    /// Initializes a new instance of the <see cref="PlaceLocationTypeAb"/> struct.
    /// </summary>
    /// <param name="value">The Google Places type string value (e.g. "hotel").</param>
    public PlaceLocationTypeAb(string value)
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
    /// Car Dealer.
    /// </summary>
    public static PlaceLocationTypeAb CarDealer { get; } = new("car_dealer");

    /// <summary>
    /// Car Rental.
    /// </summary>
    public static PlaceLocationTypeAb CarRental { get; } = new("car_rental");

    /// <summary>
    /// Car Repair.
    /// </summary>
    public static PlaceLocationTypeAb CarRepair { get; } = new("car_repair");

    /// <summary>
    /// Car Wash.
    /// </summary>
    public static PlaceLocationTypeAb CarWash { get; } = new("car_wash");

    /// <summary>
    /// Electric Vehicle Charging Station.
    /// </summary>
    public static PlaceLocationTypeAb ElectricVehicleChargingStation { get; } = new("electric_vehicle_charging_station");

    /// <summary>
    /// Gas Station.
    /// </summary>
    public static PlaceLocationTypeAb GasStation { get; } = new("gas_station");

    /// <summary>
    /// Parking.
    /// </summary>
    public static PlaceLocationTypeAb Parking { get; } = new("parking");

    /// <summary>
    /// Rest Stop.
    /// </summary>
    public static PlaceLocationTypeAb RestStop { get; } = new("rest_stop");

    /// <summary>
    /// Corporate Office.
    /// </summary>
    public static PlaceLocationTypeAb CorporateOffice { get; } = new("corporate_office");

    /// <summary>
    /// Farm.
    /// </summary>
    public static PlaceLocationTypeAb Farm { get; } = new("farm");

    /// <summary>
    /// Ranch.
    /// </summary>
    public static PlaceLocationTypeAb Ranch { get; } = new("ranch");

    /// <summary>
    /// Art Gallery.
    /// </summary>
    public static PlaceLocationTypeAb ArtGallery { get; } = new("art_gallery");

    /// <summary>
    /// Art Studio.
    /// </summary>
    public static PlaceLocationTypeAb ArtStudio { get; } = new("art_studio");

    /// <summary>
    /// Auditorium.
    /// </summary>
    public static PlaceLocationTypeAb Auditorium { get; } = new("auditorium");

    /// <summary>
    /// Cultural Landmark.
    /// </summary>
    public static PlaceLocationTypeAb CulturalLandmark { get; } = new("cultural_landmark");

    /// <summary>
    /// Historical Place.
    /// </summary>
    public static PlaceLocationTypeAb HistoricalPlace { get; } = new("historical_place");

    /// <summary>
    /// Monument.
    /// </summary>
    public static PlaceLocationTypeAb Monument { get; } = new("monument");

    /// <summary>
    /// Museum.
    /// </summary>
    public static PlaceLocationTypeAb Museum { get; } = new("museum");

    /// <summary>
    /// Performing Arts Theater.
    /// </summary>
    public static PlaceLocationTypeAb PerformingArtsTheater { get; } = new("performing_arts_theater");

    /// <summary>
    /// Sculpture.
    /// </summary>
    public static PlaceLocationTypeAb Sculpture { get; } = new("sculpture");

    /// <summary>
    /// Library.
    /// </summary>
    public static PlaceLocationTypeAb Library { get; } = new("library");

    /// <summary>
    /// Preschool.
    /// </summary>
    public static PlaceLocationTypeAb Preschool { get; } = new("preschool");

    /// <summary>
    /// Primary School.
    /// </summary>
    public static PlaceLocationTypeAb PrimarySchool { get; } = new("primary_school");

    /// <summary>
    /// School.
    /// </summary>
    public static PlaceLocationTypeAb School { get; } = new("school");

    /// <summary>
    /// Secondary School.
    /// </summary>
    public static PlaceLocationTypeAb SecondarySchool { get; } = new("secondary_school");

    /// <summary>
    /// University.
    /// </summary>
    public static PlaceLocationTypeAb University { get; } = new("university");

    /// <summary>
    /// Adventure Sports Center.
    /// </summary>
    public static PlaceLocationTypeAb AdventureSportsCenter { get; } = new("adventure_sports_center");

    /// <summary>
    /// Amphitheatre.
    /// </summary>
    public static PlaceLocationTypeAb Amphitheatre { get; } = new("amphitheatre");

    /// <summary>
    /// Amusement Center.
    /// </summary>
    public static PlaceLocationTypeAb AmusementCenter { get; } = new("amusement_center");

    /// <summary>
    /// Amusement Park.
    /// </summary>
    public static PlaceLocationTypeAb AmusementPark { get; } = new("amusement_park");

    /// <summary>
    /// Aquarium.
    /// </summary>
    public static PlaceLocationTypeAb Aquarium { get; } = new("aquarium");

    /// <summary>
    /// Banquet Hall.
    /// </summary>
    public static PlaceLocationTypeAb BanquetHall { get; } = new("banquet_hall");

    /// <summary>
    /// Barbecue Area.
    /// </summary>
    public static PlaceLocationTypeAb BarbecueArea { get; } = new("barbecue_area");

    /// <summary>
    /// Botanical Garden.
    /// </summary>
    public static PlaceLocationTypeAb BotanicalGarden { get; } = new("botanical_garden");

    /// <summary>
    /// Bowling Alley.
    /// </summary>
    public static PlaceLocationTypeAb BowlingAlley { get; } = new("bowling_alley");

    /// <summary>
    /// Casino.
    /// </summary>
    public static PlaceLocationTypeAb Casino { get; } = new("casino");

    /// <summary>
    /// Children's Camp.
    /// </summary>
    public static PlaceLocationTypeAb ChildrensCamp { get; } = new("childrens_camp");

    /// <summary>
    /// Comedy Club.
    /// </summary>
    public static PlaceLocationTypeAb ComedyClub { get; } = new("comedy_club");

    /// <summary>
    /// Community Center.
    /// </summary>
    public static PlaceLocationTypeAb CommunityCenter { get; } = new("community_center");

    /// <summary>
    /// Concert Hall.
    /// </summary>
    public static PlaceLocationTypeAb ConcertHall { get; } = new("concert_hall");

    /// <summary>
    /// Convention Center.
    /// </summary>
    public static PlaceLocationTypeAb ConventionCenter { get; } = new("convention_center");

    /// <summary>
    /// Cultural Center.
    /// </summary>
    public static PlaceLocationTypeAb CulturalCenter { get; } = new("cultural_center");

    /// <summary>
    /// Cycling Park.
    /// </summary>
    public static PlaceLocationTypeAb CyclingPark { get; } = new("cycling_park");

    /// <summary>
    /// Dance Hall.
    /// </summary>
    public static PlaceLocationTypeAb DanceHall { get; } = new("dance_hall");

    /// <summary>
    /// Dog Park.
    /// </summary>
    public static PlaceLocationTypeAb DogPark { get; } = new("dog_park");

    /// <summary>
    /// Event Venue.
    /// </summary>
    public static PlaceLocationTypeAb EventVenue { get; } = new("event_venue");

    /// <summary>
    /// Ferris Wheel.
    /// </summary>
    public static PlaceLocationTypeAb FerrisWheel { get; } = new("ferris_wheel");

    /// <summary>
    /// Garden.
    /// </summary>
    public static PlaceLocationTypeAb Garden { get; } = new("garden");

    /// <summary>
    /// Hiking Area.
    /// </summary>
    public static PlaceLocationTypeAb HikingArea { get; } = new("hiking_area");

    /// <summary>
    /// Historical Landmark.
    /// </summary>
    public static PlaceLocationTypeAb HistoricalLandmark { get; } = new("historical_landmark");

    /// <summary>
    /// Internet Cafe.
    /// </summary>
    public static PlaceLocationTypeAb InternetCafe { get; } = new("internet_cafe");

    /// <summary>
    /// Karaoke.
    /// </summary>
    public static PlaceLocationTypeAb Karaoke { get; } = new("karaoke");

    /// <summary>
    /// Marina.
    /// </summary>
    public static PlaceLocationTypeAb Marina { get; } = new("marina");

    /// <summary>
    /// Movie Rental.
    /// </summary>
    public static PlaceLocationTypeAb MovieRental { get; } = new("movie_rental");

    /// <summary>
    /// Movie Theater.
    /// </summary>
    public static PlaceLocationTypeAb MovieTheater { get; } = new("movie_theater");

    /// <summary>
    /// National Park.
    /// </summary>
    public static PlaceLocationTypeAb NationalPark { get; } = new("national_park");

    /// <summary>
    /// Night Club.
    /// </summary>
    public static PlaceLocationTypeAb NightClub { get; } = new("night_club");

    /// <summary>
    /// Observation Deck.
    /// </summary>
    public static PlaceLocationTypeAb ObservationDeck { get; } = new("observation_deck");

    /// <summary>
    /// Off-Roading Area.
    /// </summary>
    public static PlaceLocationTypeAb OffRoadingArea { get; } = new("off_roading_area");

    /// <summary>
    /// Opera House.
    /// </summary>
    public static PlaceLocationTypeAb OperaHouse { get; } = new("opera_house");

    /// <summary>
    /// Park.
    /// </summary>
    public static PlaceLocationTypeAb Park { get; } = new("park");

    /// <summary>
    /// Philharmonic Hall.
    /// </summary>
    public static PlaceLocationTypeAb PhilharmonicHall { get; } = new("philharmonic_hall");

    /// <summary>
    /// Picnic Ground.
    /// </summary>
    public static PlaceLocationTypeAb PicnicGround { get; } = new("picnic_ground");

    /// <summary>
    /// Planetarium.
    /// </summary>
    public static PlaceLocationTypeAb Planetarium { get; } = new("planetarium");

    /// <summary>
    /// Plaza.
    /// </summary>
    public static PlaceLocationTypeAb Plaza { get; } = new("plaza");

    /// <summary>
    /// Roller Coaster.
    /// </summary>
    public static PlaceLocationTypeAb RollerCoaster { get; } = new("roller_coaster");

    /// <summary>
    /// Skateboard Park.
    /// </summary>
    public static PlaceLocationTypeAb SkateboardPark { get; } = new("skateboard_park");

    /// <summary>
    /// State Park.
    /// </summary>
    public static PlaceLocationTypeAb StatePark { get; } = new("state_park");

    /// <summary>
    /// Tourist Attraction.
    /// </summary>
    public static PlaceLocationTypeAb TouristAttraction { get; } = new("tourist_attraction");

    /// <summary>
    /// Video Arcade.
    /// </summary>
    public static PlaceLocationTypeAb VideoArcade { get; } = new("video_arcade");

    /// <summary>
    /// Visitor Center.
    /// </summary>
    public static PlaceLocationTypeAb VisitorCenter { get; } = new("visitor_center");

    /// <summary>
    /// Water Park.
    /// </summary>
    public static PlaceLocationTypeAb WaterPark { get; } = new("water_park");

    /// <summary>
    /// Wedding Venue.
    /// </summary>
    public static PlaceLocationTypeAb WeddingVenue { get; } = new("wedding_venue");

    /// <summary>
    /// Wildlife Park.
    /// </summary>
    public static PlaceLocationTypeAb WildlifePark { get; } = new("wildlife_park");

    /// <summary>
    /// Wildlife Refuge.
    /// </summary>
    public static PlaceLocationTypeAb WildlifeRefuge { get; } = new("wildlife_refuge");

    /// <summary>
    /// Zoo.
    /// </summary>
    public static PlaceLocationTypeAb Zoo { get; } = new("zoo");

    /// <summary>
    /// Public Bath.
    /// </summary>
    public static PlaceLocationTypeAb PublicBath { get; } = new("public_bath");

    /// <summary>
    /// Public Bathroom.
    /// </summary>
    public static PlaceLocationTypeAb PublicBathroom { get; } = new("public_bathroom");

    /// <summary>
    /// Stable.
    /// </summary>
    public static PlaceLocationTypeAb Stable { get; } = new("stable");

    /// <summary>
    /// Accounting.
    /// </summary>
    public static PlaceLocationTypeAb Accounting { get; } = new("accounting");

    /// <summary>
    /// ATM.
    /// </summary>
    public static PlaceLocationTypeAb ATM { get; } = new("atm");

    /// <summary>
    /// Bank.
    /// </summary>
    public static PlaceLocationTypeAb Bank { get; } = new("bank");

    /// <summary>
    /// Acai Shop.
    /// </summary>
    public static PlaceLocationTypeAb AcaiShop { get; } = new("acai_shop");

    /// <summary>
    /// Afghani Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb AfghaniRestaurant { get; } = new("afghani_restaurant");

    /// <summary>
    /// African Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb AfricanRestaurant { get; } = new("african_restaurant");

    /// <summary>
    /// American Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb AmericanRestaurant { get; } = new("american_restaurant");

    /// <summary>
    /// Asian Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb AsianRestaurant { get; } = new("asian_restaurant");

    /// <summary>
    /// Bagel Shop.
    /// </summary>
    public static PlaceLocationTypeAb BagelShop { get; } = new("bagel_shop");

    /// <summary>
    /// Bakery.
    /// </summary>
    public static PlaceLocationTypeAb Bakery { get; } = new("bakery");

    /// <summary>
    /// Bar.
    /// </summary>
    public static PlaceLocationTypeAb Bar { get; } = new("bar");

    /// <summary>
    /// Bar and Grill.
    /// </summary>
    public static PlaceLocationTypeAb BarAndGrill { get; } = new("bar_and_grill");

    /// <summary>
    /// Barbecue Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb BarbecueRestaurant { get; } = new("barbecue_restaurant");

    /// <summary>
    /// Brazilian Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb BrazilianRestaurant { get; } = new("brazilian_restaurant");

    /// <summary>
    /// Breakfast Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb BreakfastRestaurant { get; } = new("breakfast_restaurant");

    /// <summary>
    /// Brunch Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb BrunchRestaurant { get; } = new("brunch_restaurant");

    /// <summary>
    /// Buffet Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb BuffetRestaurant { get; } = new("buffet_restaurant");

    /// <summary>
    /// Cafe.
    /// </summary>
    public static PlaceLocationTypeAb Cafe { get; } = new("cafe");

    /// <summary>
    /// Cafeteria.
    /// </summary>
    public static PlaceLocationTypeAb Cafeteria { get; } = new("cafeteria");

    /// <summary>
    /// Candy Store.
    /// </summary>
    public static PlaceLocationTypeAb CandyStore { get; } = new("candy_store");

    /// <summary>
    /// Cat Cafe.
    /// </summary>
    public static PlaceLocationTypeAb CatCafe { get; } = new("cat_cafe");

    /// <summary>
    /// Chinese Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb ChineseRestaurant { get; } = new("chinese_restaurant");

    /// <summary>
    /// Chocolate Factory.
    /// </summary>
    public static PlaceLocationTypeAb ChocolateFactory { get; } = new("chocolate_factory");

    /// <summary>
    /// Chocolate Shop.
    /// </summary>
    public static PlaceLocationTypeAb ChocolateShop { get; } = new("chocolate_shop");

    /// <summary>
    /// Coffee Shop.
    /// </summary>
    public static PlaceLocationTypeAb CoffeeShop { get; } = new("coffee_shop");

    /// <summary>
    /// Confectionery.
    /// </summary>
    public static PlaceLocationTypeAb Confectionery { get; } = new("confectionery");

    /// <summary>
    /// Deli.
    /// </summary>
    public static PlaceLocationTypeAb Deli { get; } = new("deli");

    /// <summary>
    /// Dessert Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb DessertRestaurant { get; } = new("dessert_restaurant");

    /// <summary>
    /// Dessert Shop.
    /// </summary>
    public static PlaceLocationTypeAb DessertShop { get; } = new("dessert_shop");

    /// <summary>
    /// Diner.
    /// </summary>
    public static PlaceLocationTypeAb Diner { get; } = new("diner");

    /// <summary>
    /// Dog Cafe.
    /// </summary>
    public static PlaceLocationTypeAb DogCafe { get; } = new("dog_cafe");

    /// <summary>
    /// Donut Shop.
    /// </summary>
    public static PlaceLocationTypeAb DonutShop { get; } = new("donut_shop");

    /// <summary>
    /// Fast Food Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb FastFoodRestaurant { get; } = new("fast_food_restaurant");

    /// <summary>
    /// Fine Dining Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb FineDiningRestaurant { get; } = new("fine_dining_restaurant");

    /// <summary>
    /// Food Court.
    /// </summary>
    public static PlaceLocationTypeAb FoodCourt { get; } = new("food_court");

    /// <summary>
    /// French Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb FrenchRestaurant { get; } = new("french_restaurant");

    /// <summary>
    /// Greek Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb GreekRestaurant { get; } = new("greek_restaurant");

    /// <summary>
    /// Hamburger Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb HamburgerRestaurant { get; } = new("hamburger_restaurant");

    /// <summary>
    /// Ice Cream Shop.
    /// </summary>
    public static PlaceLocationTypeAb IceCreamShop { get; } = new("ice_cream_shop");

    /// <summary>
    /// Indian Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb IndianRestaurant { get; } = new("indian_restaurant");

    /// <summary>
    /// Indonesian Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb IndonesianRestaurant { get; } = new("indonesian_restaurant");

    /// <summary>
    /// Italian Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb ItalianRestaurant { get; } = new("italian_restaurant");

    /// <summary>
    /// Japanese Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb JapaneseRestaurant { get; } = new("japanese_restaurant");

    /// <summary>
    /// Juice Shop.
    /// </summary>
    public static PlaceLocationTypeAb JuiceShop { get; } = new("juice_shop");

    /// <summary>
    /// Korean Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb KoreanRestaurant { get; } = new("korean_restaurant");

    /// <summary>
    /// Lebanese Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb LebaneseRestaurant { get; } = new("lebanese_restaurant");

    /// <summary>
    /// Meal Delivery.
    /// </summary>
    public static PlaceLocationTypeAb MealDelivery { get; } = new("meal_delivery");

    /// <summary>
    /// Meal Takeaway.
    /// </summary>
    public static PlaceLocationTypeAb MealTakeaway { get; } = new("meal_takeaway");

    /// <summary>
    /// Mediterranean Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb MediterraneanRestaurant { get; } = new("mediterranean_restaurant");

    /// <summary>
    /// Mexican Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb MexicanRestaurant { get; } = new("mexican_restaurant");

    /// <summary>
    /// Middle Eastern Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb MiddleEasternRestaurant { get; } = new("middle_eastern_restaurant");

    /// <summary>
    /// Pizza Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb PizzaRestaurant { get; } = new("pizza_restaurant");

    /// <summary>
    /// Pub.
    /// </summary>
    public static PlaceLocationTypeAb Pub { get; } = new("pub");

    /// <summary>
    /// Ramen Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb RamenRestaurant { get; } = new("ramen_restaurant");

    /// <summary>
    /// Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb Restaurant { get; } = new("restaurant");

    /// <summary>
    /// Sandwich Shop.
    /// </summary>
    public static PlaceLocationTypeAb SandwichShop { get; } = new("sandwich_shop");

    /// <summary>
    /// Seafood Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb SeafoodRestaurant { get; } = new("seafood_restaurant");

    /// <summary>
    /// Spanish Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb SpanishRestaurant { get; } = new("spanish_restaurant");

    /// <summary>
    /// Steak House.
    /// </summary>
    public static PlaceLocationTypeAb SteakHouse { get; } = new("steak_house");

    /// <summary>
    /// Sushi Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb SushiRestaurant { get; } = new("sushi_restaurant");

    /// <summary>
    /// Tea House.
    /// </summary>
    public static PlaceLocationTypeAb TeaHouse { get; } = new("tea_house");

    /// <summary>
    /// Thai Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb ThaiRestaurant { get; } = new("thai_restaurant");

    /// <summary>
    /// Turkish Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb TurkishRestaurant { get; } = new("turkish_restaurant");

    /// <summary>
    /// Vegan Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb VeganRestaurant { get; } = new("vegan_restaurant");

    /// <summary>
    /// Vegetarian Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb VegetarianRestaurant { get; } = new("vegetarian_restaurant");

    /// <summary>
    /// Vietnamese Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb VietnameseRestaurant { get; } = new("vietnamese_restaurant");

    /// <summary>
    /// Wine Bar.
    /// </summary>
    public static PlaceLocationTypeAb WineBar { get; } = new("wine_bar");

    /// <summary>
    /// Administrative Area Level 1.
    /// </summary>
    public static PlaceLocationTypeAb AdministrativeAreaLevel1 { get; } = new("administrative_area_level_1");

    /// <summary>
    /// Administrative Area Level 2.
    /// </summary>
    public static PlaceLocationTypeAb AdministrativeAreaLevel2 { get; } = new("administrative_area_level_2");

    /// <summary>
    /// Country.
    /// </summary>
    public static PlaceLocationTypeAb Country { get; } = new("country");

    /// <summary>
    /// Locality.
    /// </summary>
    public static PlaceLocationTypeAb Locality { get; } = new("locality");

    /// <summary>
    /// Postal Code.
    /// </summary>
    public static PlaceLocationTypeAb PostalCode { get; } = new("postal_code");

    /// <summary>
    /// School District.
    /// </summary>
    public static PlaceLocationTypeAb SchoolDistrict { get; } = new("school_district");

    /// <summary>
    /// City Hall.
    /// </summary>
    public static PlaceLocationTypeAb CityHall { get; } = new("city_hall");

    /// <summary>
    /// Courthouse.
    /// </summary>
    public static PlaceLocationTypeAb Courthouse { get; } = new("courthouse");

    /// <summary>
    /// Embassy.
    /// </summary>
    public static PlaceLocationTypeAb Embassy { get; } = new("embassy");

    /// <summary>
    /// Fire Station.
    /// </summary>
    public static PlaceLocationTypeAb FireStation { get; } = new("fire_station");

    /// <summary>
    /// Government Office.
    /// </summary>
    public static PlaceLocationTypeAb GovernmentOffice { get; } = new("government_office");

    /// <summary>
    /// Local Government Office.
    /// </summary>
    public static PlaceLocationTypeAb LocalGovernmentOffice { get; } = new("local_government_office");

    /// <summary>
    /// Neighborhood Police Station (Japan only).
    /// </summary>
    public static PlaceLocationTypeAb NeighborhoodPoliceStation { get; } = new("neighborhood_police_station");

    /// <summary>
    /// Police.
    /// </summary>
    public static PlaceLocationTypeAb Police { get; } = new("police");

    /// <summary>
    /// Post Office.
    /// </summary>
    public static PlaceLocationTypeAb PostOffice { get; } = new("post_office");

    /// <summary>
    /// Chiropractor.
    /// </summary>
    public static PlaceLocationTypeAb Chiropractor { get; } = new("chiropractor");

    /// <summary>
    /// Dental Clinic.
    /// </summary>
    public static PlaceLocationTypeAb DentalClinic { get; } = new("dental_clinic");

    /// <summary>
    /// Dentist.
    /// </summary>
    public static PlaceLocationTypeAb Dentist { get; } = new("dentist");

    /// <summary>
    /// Doctor.
    /// </summary>
    public static PlaceLocationTypeAb Doctor { get; } = new("doctor");

    /// <summary>
    /// Drugstore.
    /// </summary>
    public static PlaceLocationTypeAb Drugstore { get; } = new("drugstore");

    /// <summary>
    /// Hospital.
    /// </summary>
    public static PlaceLocationTypeAb Hospital { get; } = new("hospital");

    /// <summary>
    /// Massage.
    /// </summary>
    public static PlaceLocationTypeAb Massage { get; } = new("massage");

    /// <summary>
    /// Medical Lab.
    /// </summary>
    public static PlaceLocationTypeAb MedicalLab { get; } = new("medical_lab");

    /// <summary>
    /// Pharmacy.
    /// </summary>
    public static PlaceLocationTypeAb Pharmacy { get; } = new("pharmacy");

    /// <summary>
    /// Physiotherapist.
    /// </summary>
    public static PlaceLocationTypeAb Physiotherapist { get; } = new("physiotherapist");

    /// <summary>
    /// Sauna.
    /// </summary>
    public static PlaceLocationTypeAb Sauna { get; } = new("sauna");

    /// <summary>
    /// Skin Care Clinic.
    /// </summary>
    public static PlaceLocationTypeAb SkinCareClinic { get; } = new("skin_care_clinic");

    /// <summary>
    /// Spa.
    /// </summary>
    public static PlaceLocationTypeAb Spa { get; } = new("spa");

    /// <summary>
    /// Tanning Studio.
    /// </summary>
    public static PlaceLocationTypeAb TanningStudio { get; } = new("tanning_studio");

    /// <summary>
    /// Wellness Center.
    /// </summary>
    public static PlaceLocationTypeAb WellnessCenter { get; } = new("wellness_center");

    /// <summary>
    /// Yoga Studio.
    /// </summary>
    public static PlaceLocationTypeAb YogaStudio { get; } = new("yoga_studio");

    /// <summary>
    /// Apartment Building.
    /// </summary>
    public static PlaceLocationTypeAb ApartmentBuilding { get; } = new("apartment_building");

    /// <summary>
    /// Apartment Complex.
    /// </summary>
    public static PlaceLocationTypeAb ApartmentComplex { get; } = new("apartment_complex");

    /// <summary>
    /// Condominium Complex.
    /// </summary>
    public static PlaceLocationTypeAb CondominiumComplex { get; } = new("condominium_complex");

    /// <summary>
    /// Housing Complex.
    /// </summary>
    public static PlaceLocationTypeAb HousingComplex { get; } = new("housing_complex");

    /// <summary>
    /// Bed and Breakfast.
    /// </summary>
    public static PlaceLocationTypeAb BedAndBreakfast { get; } = new("bed_and_breakfast");

    /// <summary>
    /// Budget Japanese Inn.
    /// </summary>
    public static PlaceLocationTypeAb BudgetJapaneseInn { get; } = new("budget_japanese_inn");

    /// <summary>
    /// Campground.
    /// </summary>
    public static PlaceLocationTypeAb Campground { get; } = new("campground");

    /// <summary>
    /// Camping Cabin.
    /// </summary>
    public static PlaceLocationTypeAb CampingCabin { get; } = new("camping_cabin");

    /// <summary>
    /// Cottage.
    /// </summary>
    public static PlaceLocationTypeAb Cottage { get; } = new("cottage");

    /// <summary>
    /// Extended Stay Hotel.
    /// </summary>
    public static PlaceLocationTypeAb ExtendedStayHotel { get; } = new("extended_stay_hotel");

    /// <summary>
    /// Farmstay.
    /// </summary>
    public static PlaceLocationTypeAb Farmstay { get; } = new("farmstay");

    /// <summary>
    /// Guest House.
    /// </summary>
    public static PlaceLocationTypeAb GuestHouse { get; } = new("guest_house");

    /// <summary>
    /// Hostel.
    /// </summary>
    public static PlaceLocationTypeAb Hostel { get; } = new("hostel");

    /// <summary>
    /// Hotel.
    /// </summary>
    public static PlaceLocationTypeAb Hotel { get; } = new("hotel");

    /// <summary>
    /// Inn.
    /// </summary>
    public static PlaceLocationTypeAb Inn { get; } = new("inn");

    /// <summary>
    /// Japanese Inn.
    /// </summary>
    public static PlaceLocationTypeAb JapaneseInn { get; } = new("japanese_inn");

    /// <summary>
    /// Lodging.
    /// </summary>
    public static PlaceLocationTypeAb Lodging { get; } = new("lodging");

    /// <summary>
    /// Mobile Home Park.
    /// </summary>
    public static PlaceLocationTypeAb MobileHomePark { get; } = new("mobile_home_park");

    /// <summary>
    /// Motel.
    /// </summary>
    public static PlaceLocationTypeAb Motel { get; } = new("motel");

    /// <summary>
    /// Private Guest Room.
    /// </summary>
    public static PlaceLocationTypeAb PrivateGuestRoom { get; } = new("private_guest_room");

    /// <summary>
    /// Resort Hotel.
    /// </summary>
    public static PlaceLocationTypeAb ResortHotel { get; } = new("resort_hotel");

    /// <summary>
    /// RV Park.
    /// </summary>
    public static PlaceLocationTypeAb RvPark { get; } = new("rv_park");

    /// <summary>
    /// Beach.
    /// </summary>
    public static PlaceLocationTypeAb Beach { get; } = new("beach");

    /// <summary>
    /// Church.
    /// </summary>
    public static PlaceLocationTypeAb Church { get; } = new("church");

    /// <summary>
    /// Hindu Temple.
    /// </summary>
    public static PlaceLocationTypeAb HinduTemple { get; } = new("hindu_temple");

    /// <summary>
    /// Mosque.
    /// </summary>
    public static PlaceLocationTypeAb Mosque { get; } = new("mosque");

    /// <summary>
    /// Synagogue.
    /// </summary>
    public static PlaceLocationTypeAb Synagogue { get; } = new("synagogue");

    /// <summary>
    /// Astrologer.
    /// </summary>
    public static PlaceLocationTypeAb Astrologer { get; } = new("astrologer");

    /// <summary>
    /// Barber Shop.
    /// </summary>
    public static PlaceLocationTypeAb BarberShop { get; } = new("barber_shop");

    /// <summary>
    /// Beautician.
    /// </summary>
    public static PlaceLocationTypeAb Beautician { get; } = new("beautician");

    /// <summary>
    /// Beauty Salon.
    /// </summary>
    public static PlaceLocationTypeAb BeautySalon { get; } = new("beauty_salon");

    /// <summary>
    /// Body Art Service.
    /// </summary>
    public static PlaceLocationTypeAb BodyArtService { get; } = new("body_art_service");

    /// <summary>
    /// Catering Service.
    /// </summary>
    public static PlaceLocationTypeAb CateringService { get; } = new("catering_service");

    /// <summary>
    /// Cemetery.
    /// </summary>
    public static PlaceLocationTypeAb Cemetery { get; } = new("cemetery");

    /// <summary>
    /// Child Care Agency.
    /// </summary>
    public static PlaceLocationTypeAb ChildCareAgency { get; } = new("child_care_agency");

    /// <summary>
    /// Consultant.
    /// </summary>
    public static PlaceLocationTypeAb Consultant { get; } = new("consultant");

    /// <summary>
    /// Courier Service.
    /// </summary>
    public static PlaceLocationTypeAb CourierService { get; } = new("courier_service");

    /// <summary>
    /// Electrician.
    /// </summary>
    public static PlaceLocationTypeAb Electrician { get; } = new("electrician");

    /// <summary>
    /// Florist.
    /// </summary>
    public static PlaceLocationTypeAb Florist { get; } = new("florist");

    /// <summary>
    /// Food Delivery.
    /// </summary>
    public static PlaceLocationTypeAb FoodDelivery { get; } = new("food_delivery");

    /// <summary>
    /// Foot Care.
    /// </summary>
    public static PlaceLocationTypeAb FootCare { get; } = new("foot_care");

    /// <summary>
    /// Funeral Home.
    /// </summary>
    public static PlaceLocationTypeAb FuneralHome { get; } = new("funeral_home");

    /// <summary>
    /// Hair Care.
    /// </summary>
    public static PlaceLocationTypeAb HairCare { get; } = new("hair_care");

    /// <summary>
    /// Hair Salon.
    /// </summary>
    public static PlaceLocationTypeAb HairSalon { get; } = new("hair_salon");

    /// <summary>
    /// Insurance Agency.
    /// </summary>
    public static PlaceLocationTypeAb InsuranceAgency { get; } = new("insurance_agency");

    /// <summary>
    /// Laundry.
    /// </summary>
    public static PlaceLocationTypeAb Laundry { get; } = new("laundry");

    /// <summary>
    /// Lawyer.
    /// </summary>
    public static PlaceLocationTypeAb Lawyer { get; } = new("lawyer");

    /// <summary>
    /// Locksmith.
    /// </summary>
    public static PlaceLocationTypeAb Locksmith { get; } = new("locksmith");

    /// <summary>
    /// Makeup Artist.
    /// </summary>
    public static PlaceLocationTypeAb MakeupArtist { get; } = new("makeup_artist");

    /// <summary>
    /// Moving Company.
    /// </summary>
    public static PlaceLocationTypeAb MovingCompany { get; } = new("moving_company");

    /// <summary>
    /// Nail Salon.
    /// </summary>
    public static PlaceLocationTypeAb NailSalon { get; } = new("nail_salon");

    /// <summary>
    /// Painter.
    /// </summary>
    public static PlaceLocationTypeAb Painter { get; } = new("painter");

    /// <summary>
    /// Plumber.
    /// </summary>
    public static PlaceLocationTypeAb Plumber { get; } = new("plumber");

    /// <summary>
    /// Psychic.
    /// </summary>
    public static PlaceLocationTypeAb Psychic { get; } = new("psychic");

    /// <summary>
    /// Real Estate Agency.
    /// </summary>
    public static PlaceLocationTypeAb RealEstateAgency { get; } = new("real_estate_agency");

    /// <summary>
    /// Roofing Contractor.
    /// </summary>
    public static PlaceLocationTypeAb RoofingContractor { get; } = new("roofing_contractor");

    /// <summary>
    /// Storage.
    /// </summary>
    public static PlaceLocationTypeAb Storage { get; } = new("storage");

    /// <summary>
    /// Summer Camp Organizer.
    /// </summary>
    public static PlaceLocationTypeAb SummerCampOrganizer { get; } = new("summer_camp_organizer");

    /// <summary>
    /// Tailor.
    /// </summary>
    public static PlaceLocationTypeAb Tailor { get; } = new("tailor");

    /// <summary>
    /// Telecommunications Service Provider.
    /// </summary>
    public static PlaceLocationTypeAb TelecommunicationsServiceProvider { get; } = new("telecommunications_service_provider");

    /// <summary>
    /// Tour Agency.
    /// </summary>
    public static PlaceLocationTypeAb TourAgency { get; } = new("tour_agency");

    /// <summary>
    /// Tourist Information Center.
    /// </summary>
    public static PlaceLocationTypeAb TouristInformationCenter { get; } = new("tourist_information_center");

    /// <summary>
    /// Travel Agency.
    /// </summary>
    public static PlaceLocationTypeAb TravelAgency { get; } = new("travel_agency");

    /// <summary>
    /// Veterinary Care.
    /// </summary>
    public static PlaceLocationTypeAb VeterinaryCare { get; } = new("veterinary_care");

    /// <summary>
    /// Asian Grocery Store.
    /// </summary>
    public static PlaceLocationTypeAb AsianGroceryStore { get; } = new("asian_grocery_store");

    /// <summary>
    /// Auto Parts Store.
    /// </summary>
    public static PlaceLocationTypeAb AutoPartsStore { get; } = new("auto_parts_store");

    /// <summary>
    /// Bicycle Store.
    /// </summary>
    public static PlaceLocationTypeAb BicycleStore { get; } = new("bicycle_store");

    /// <summary>
    /// Book Store.
    /// </summary>
    public static PlaceLocationTypeAb BookStore { get; } = new("book_store");

    /// <summary>
    /// Butcher Shop.
    /// </summary>
    public static PlaceLocationTypeAb ButcherShop { get; } = new("butcher_shop");

    /// <summary>
    /// Cell Phone Store.
    /// </summary>
    public static PlaceLocationTypeAb CellPhoneStore { get; } = new("cell_phone_store");

    /// <summary>
    /// Clothing Store.
    /// </summary>
    public static PlaceLocationTypeAb ClothingStore { get; } = new("clothing_store");

    /// <summary>
    /// Convenience Store.
    /// </summary>
    public static PlaceLocationTypeAb ConvenienceStore { get; } = new("convenience_store");

    /// <summary>
    /// Department Store.
    /// </summary>
    public static PlaceLocationTypeAb DepartmentStore { get; } = new("department_store");

    /// <summary>
    /// Discount Store.
    /// </summary>
    public static PlaceLocationTypeAb DiscountStore { get; } = new("discount_store");

    /// <summary>
    /// Electronics Store.
    /// </summary>
    public static PlaceLocationTypeAb ElectronicsStore { get; } = new("electronics_store");

    /// <summary>
    /// Food Store.
    /// </summary>
    public static PlaceLocationTypeAb FoodStore { get; } = new("food_store");

    /// <summary>
    /// Furniture Store.
    /// </summary>
    public static PlaceLocationTypeAb FurnitureStore { get; } = new("furniture_store");

    /// <summary>
    /// Gift Shop.
    /// </summary>
    public static PlaceLocationTypeAb GiftShop { get; } = new("gift_shop");

    /// <summary>
    /// Grocery Store.
    /// </summary>
    public static PlaceLocationTypeAb GroceryStore { get; } = new("grocery_store");

    /// <summary>
    /// Hardware Store.
    /// </summary>
    public static PlaceLocationTypeAb HardwareStore { get; } = new("hardware_store");

    /// <summary>
    /// Home Goods Store.
    /// </summary>
    public static PlaceLocationTypeAb HomeGoodsStore { get; } = new("home_goods_store");

    /// <summary>
    /// Home Improvement Store.
    /// </summary>
    public static PlaceLocationTypeAb HomeImprovementStore { get; } = new("home_improvement_store");

    /// <summary>
    /// Jewelry Store.
    /// </summary>
    public static PlaceLocationTypeAb JewelryStore { get; } = new("jewelry_store");

    /// <summary>
    /// Liquor Store.
    /// </summary>
    public static PlaceLocationTypeAb LiquorStore { get; } = new("liquor_store");

    /// <summary>
    /// Market.
    /// </summary>
    public static PlaceLocationTypeAb Market { get; } = new("market");

    /// <summary>
    /// Pet Store.
    /// </summary>
    public static PlaceLocationTypeAb PetStore { get; } = new("pet_store");

    /// <summary>
    /// Shoe Store.
    /// </summary>
    public static PlaceLocationTypeAb ShoeStore { get; } = new("shoe_store");

    /// <summary>
    /// Shopping Mall.
    /// </summary>
    public static PlaceLocationTypeAb ShoppingMall { get; } = new("shopping_mall");

    /// <summary>
    /// Sporting Goods Store.
    /// </summary>
    public static PlaceLocationTypeAb SportingGoodsStore { get; } = new("sporting_goods_store");

    /// <summary>
    /// Store.
    /// </summary>
    public static PlaceLocationTypeAb Store { get; } = new("store");

    /// <summary>
    /// Supermarket.
    /// </summary>
    public static PlaceLocationTypeAb Supermarket { get; } = new("supermarket");

    /// <summary>
    /// Warehouse Store.
    /// </summary>
    public static PlaceLocationTypeAb WarehouseStore { get; } = new("warehouse_store");

    /// <summary>
    /// Wholesaler.
    /// </summary>
    public static PlaceLocationTypeAb Wholesaler { get; } = new("wholesaler");

    /// <summary>
    /// Arena.
    /// </summary>
    public static PlaceLocationTypeAb Arena { get; } = new("arena");

    /// <summary>
    /// Athletic Field.
    /// </summary>
    public static PlaceLocationTypeAb AthleticField { get; } = new("athletic_field");

    /// <summary>
    /// Fishing Charter.
    /// </summary>
    public static PlaceLocationTypeAb FishingCharter { get; } = new("fishing_charter");

    /// <summary>
    /// Fishing Pond.
    /// </summary>
    public static PlaceLocationTypeAb FishingPond { get; } = new("fishing_pond");

    /// <summary>
    /// Fitness Center.
    /// </summary>
    public static PlaceLocationTypeAb FitnessCenter { get; } = new("fitness_center");

    /// <summary>
    /// Golf Course.
    /// </summary>
    public static PlaceLocationTypeAb GolfCourse { get; } = new("golf_course");

    /// <summary>
    /// Gym.
    /// </summary>
    public static PlaceLocationTypeAb Gym { get; } = new("gym");

    /// <summary>
    /// Ice Skating Rink.
    /// </summary>
    public static PlaceLocationTypeAb IceSkatingRink { get; } = new("ice_skating_rink");

    /// <summary>
    /// Playground.
    /// </summary>
    public static PlaceLocationTypeAb Playground { get; } = new("playground");

    /// <summary>
    /// Ski Resort.
    /// </summary>
    public static PlaceLocationTypeAb SkiResort { get; } = new("ski_resort");

    /// <summary>
    /// Sports Activity Location.
    /// </summary>
    public static PlaceLocationTypeAb SportsActivityLocation { get; } = new("sports_activity_location");

    /// <summary>
    /// Sports Club.
    /// </summary>
    public static PlaceLocationTypeAb SportsClub { get; } = new("sports_club");

    /// <summary>
    /// Sports Coaching.
    /// </summary>
    public static PlaceLocationTypeAb SportsCoaching { get; } = new("sports_coaching");

    /// <summary>
    /// Sports Complex.
    /// </summary>
    public static PlaceLocationTypeAb SportsComplex { get; } = new("sports_complex");

    /// <summary>
    /// Stadium.
    /// </summary>
    public static PlaceLocationTypeAb Stadium { get; } = new("stadium");

    /// <summary>
    /// Swimming Pool.
    /// </summary>
    public static PlaceLocationTypeAb SwimmingPool { get; } = new("swimming_pool");

    /// <summary>
    /// Airport.
    /// </summary>
    public static PlaceLocationTypeAb Airport { get; } = new("airport");

    /// <summary>
    /// Airstrip.
    /// </summary>
    public static PlaceLocationTypeAb Airstrip { get; } = new("airstrip");

    /// <summary>
    /// Bus Station.
    /// </summary>
    public static PlaceLocationTypeAb BusStation { get; } = new("bus_station");

    /// <summary>
    /// Bus Stop.
    /// </summary>
    public static PlaceLocationTypeAb BusStop { get; } = new("bus_stop");

    /// <summary>
    /// Ferry Terminal.
    /// </summary>
    public static PlaceLocationTypeAb FerryTerminal { get; } = new("ferry_terminal");

    /// <summary>
    /// Heliport.
    /// </summary>
    public static PlaceLocationTypeAb Heliport { get; } = new("heliport");

    /// <summary>
    /// International Airport.
    /// </summary>
    public static PlaceLocationTypeAb InternationalAirport { get; } = new("international_airport");

    /// <summary>
    /// Light Rail Station.
    /// </summary>
    public static PlaceLocationTypeAb LightRailStation { get; } = new("light_rail_station");

    /// <summary>
    /// Park and Ride.
    /// </summary>
    public static PlaceLocationTypeAb ParkAndRide { get; } = new("park_and_ride");

    /// <summary>
    /// Subway Station.
    /// </summary>
    public static PlaceLocationTypeAb SubwayStation { get; } = new("subway_station");

    /// <summary>
    /// Taxi Stand.
    /// </summary>
    public static PlaceLocationTypeAb TaxiStand { get; } = new("taxi_stand");

    /// <summary>
    /// Train Station.
    /// </summary>
    public static PlaceLocationTypeAb TrainStation { get; } = new("train_station");

    /// <summary>
    /// Transit Depot.
    /// </summary>
    public static PlaceLocationTypeAb TransitDepot { get; } = new("transit_depot");

    /// <summary>
    /// Transit Station.
    /// </summary>
    public static PlaceLocationTypeAb TransitStation { get; } = new("transit_station");

    /// <summary>
    /// Truck Stop.
    /// </summary>
    public static PlaceLocationTypeAb TruckStop { get; } = new("truck_stop");

    /// <summary>
    /// Administrative Area Level 3.
    /// </summary>
    public static PlaceLocationTypeAb AdministrativeAreaLevel3 { get; } = new("administrative_area_level_3");

    /// <summary>
    /// Administrative Area Level 4.
    /// </summary>
    public static PlaceLocationTypeAb AdministrativeAreaLevel4 { get; } = new("administrative_area_level_4");

    /// <summary>
    /// Administrative Area Level 5.
    /// </summary>
    public static PlaceLocationTypeAb AdministrativeAreaLevel5 { get; } = new("administrative_area_level_5");

    /// <summary>
    /// Administrative Area Level 6.
    /// </summary>
    public static PlaceLocationTypeAb AdministrativeAreaLevel6 { get; } = new("administrative_area_level_6");

    /// <summary>
    /// Administrative Area Level 7.
    /// </summary>
    public static PlaceLocationTypeAb AdministrativeAreaLevel7 { get; } = new("administrative_area_level_7");

    /// <summary>
    /// Archipelago.
    /// </summary>
    public static PlaceLocationTypeAb Archipelago { get; } = new("archipelago");

    /// <summary>
    /// Colloquial Area.
    /// </summary>
    public static PlaceLocationTypeAb ColloquialArea { get; } = new("colloquial_area");

    /// <summary>
    /// Continent.
    /// </summary>
    public static PlaceLocationTypeAb Continent { get; } = new("continent");

    /// <summary>
    /// Establishment.
    /// </summary>
    public static PlaceLocationTypeAb Establishment { get; } = new("establishment");

    /// <summary>
    /// Finance.
    /// </summary>
    public static PlaceLocationTypeAb Finance { get; } = new("finance");

    /// <summary>
    /// Floor.
    /// </summary>
    public static PlaceLocationTypeAb Floor { get; } = new("floor");

    /// <summary>
    /// Food.
    /// </summary>
    public static PlaceLocationTypeAb Food { get; } = new("food");

    /// <summary>
    /// General Contractor.
    /// </summary>
    public static PlaceLocationTypeAb GeneralContractor { get; } = new("general_contractor");

    /// <summary>
    /// Geocode.
    /// </summary>
    public static PlaceLocationTypeAb Geocode { get; } = new("geocode");

    /// <summary>
    /// Health.
    /// </summary>
    public static PlaceLocationTypeAb Health { get; } = new("health");

    /// <summary>
    /// Intersection.
    /// </summary>
    public static PlaceLocationTypeAb Intersection { get; } = new("intersection");

    /// <summary>
    /// Landmark.
    /// </summary>
    public static PlaceLocationTypeAb Landmark { get; } = new("landmark");

    /// <summary>
    /// Natural Feature.
    /// </summary>
    public static PlaceLocationTypeAb NaturalFeature { get; } = new("natural_feature");

    /// <summary>
    /// Neighborhood.
    /// </summary>
    public static PlaceLocationTypeAb Neighborhood { get; } = new("neighborhood");

    /// <summary>
    /// Place of Worship.
    /// </summary>
    public static PlaceLocationTypeAb PlaceOfWorship { get; } = new("place_of_worship");

    /// <summary>
    /// Plus Code.
    /// </summary>
    public static PlaceLocationTypeAb PlusCode { get; } = new("plus_code");

    /// <summary>
    /// Point of Interest.
    /// </summary>
    public static PlaceLocationTypeAb PointOfInterest { get; } = new("point_of_interest");

    /// <summary>
    /// Political.
    /// </summary>
    public static PlaceLocationTypeAb Political { get; } = new("political");

    /// <summary>
    /// Post Box.
    /// </summary>
    public static PlaceLocationTypeAb PostBox { get; } = new("post_box");

    /// <summary>
    /// Postal Code Prefix.
    /// </summary>
    public static PlaceLocationTypeAb PostalCodePrefix { get; } = new("postal_code_prefix");

    /// <summary>
    /// Postal Code Suffix.
    /// </summary>
    public static PlaceLocationTypeAb PostalCodeSuffix { get; } = new("postal_code_suffix");

    /// <summary>
    /// Postal Town.
    /// </summary>
    public static PlaceLocationTypeAb PostalTown { get; } = new("postal_town");

    /// <summary>
    /// Premise.
    /// </summary>
    public static PlaceLocationTypeAb Premise { get; } = new("premise");

    /// <summary>
    /// Room.
    /// </summary>
    public static PlaceLocationTypeAb Room { get; } = new("room");

    /// <summary>
    /// Route.
    /// </summary>
    public static PlaceLocationTypeAb Route { get; } = new("route");

    /// <summary>
    /// Street Address.
    /// </summary>
    public static PlaceLocationTypeAb StreetAddress { get; } = new("street_address");

    /// <summary>
    /// Street Number.
    /// </summary>
    public static PlaceLocationTypeAb StreetNumber { get; } = new("street_number");

    /// <summary>
    /// Sublocality.
    /// </summary>
    public static PlaceLocationTypeAb Sublocality { get; } = new("sublocality");

    /// <summary>
    /// Sublocality Level 1.
    /// </summary>
    public static PlaceLocationTypeAb SublocalityLevel1 { get; } = new("sublocality_level_1");

    /// <summary>
    /// Sublocality Level 2.
    /// </summary>
    public static PlaceLocationTypeAb SublocalityLevel2 { get; } = new("sublocality_level_2");

    /// <summary>
    /// Sublocality Level 3.
    /// </summary>
    public static PlaceLocationTypeAb SublocalityLevel3 { get; } = new("sublocality_level_3");

    /// <summary>
    /// Sublocality Level 4.
    /// </summary>
    public static PlaceLocationTypeAb SublocalityLevel4 { get; } = new("sublocality_level_4");

    /// <summary>
    /// Sublocality Level 5.
    /// </summary>
    public static PlaceLocationTypeAb SublocalityLevel5 { get; } = new("sublocality_level_5");

    /// <summary>
    /// Subpremise.
    /// </summary>
    public static PlaceLocationTypeAb Subpremise { get; } = new("subpremise");

    /// <summary>
    /// Town Square.
    /// </summary>
    public static PlaceLocationTypeAb TownSquare { get; } = new("town_square");

    /// <summary>
    /// Ebike Charging Station.
    /// </summary>
    public static PlaceLocationTypeAb EbikeChargingStation { get; } = new("ebike_charging_station");

    /// <summary>
    /// Parking Garage.
    /// </summary>
    public static PlaceLocationTypeAb ParkingGarage { get; } = new("parking_garage");

    /// <summary>
    /// Parking Lot.
    /// </summary>
    public static PlaceLocationTypeAb ParkingLot { get; } = new("parking_lot");

    /// <summary>
    /// Tire Shop.
    /// </summary>
    public static PlaceLocationTypeAb TireShop { get; } = new("tire_shop");

    /// <summary>
    /// Truck Dealer.
    /// </summary>
    public static PlaceLocationTypeAb TruckDealer { get; } = new("truck_dealer");

    /// <summary>
    /// Business Center.
    /// </summary>
    public static PlaceLocationTypeAb BusinessCenter { get; } = new("business_center");

    /// <summary>
    /// Coworking Space.
    /// </summary>
    public static PlaceLocationTypeAb CoworkingSpace { get; } = new("coworking_space");

    /// <summary>
    /// Manufacturer.
    /// </summary>
    public static PlaceLocationTypeAb Manufacturer { get; } = new("manufacturer");

    /// <summary>
    /// Supplier.
    /// </summary>
    public static PlaceLocationTypeAb Supplier { get; } = new("supplier");

    /// <summary>
    /// Television Studio.
    /// </summary>
    public static PlaceLocationTypeAb TelevisionStudio { get; } = new("television_studio");

    /// <summary>
    /// Art Museum.
    /// </summary>
    public static PlaceLocationTypeAb ArtMuseum { get; } = new("art_museum");

    /// <summary>
    /// Castle.
    /// </summary>
    public static PlaceLocationTypeAb Castle { get; } = new("castle");

    /// <summary>
    /// Fountain.
    /// </summary>
    public static PlaceLocationTypeAb Fountain { get; } = new("fountain");

    /// <summary>
    /// History Museum.
    /// </summary>
    public static PlaceLocationTypeAb HistoryMuseum { get; } = new("history_museum");

    /// <summary>
    /// Academic Department.
    /// </summary>
    public static PlaceLocationTypeAb AcademicDepartment { get; } = new("academic_department");

    /// <summary>
    /// Educational Institution.
    /// </summary>
    public static PlaceLocationTypeAb EducationalInstitution { get; } = new("educational_institution");

    /// <summary>
    /// Research Institute.
    /// </summary>
    public static PlaceLocationTypeAb ResearchInstitute { get; } = new("research_institute");

    /// <summary>
    /// City Park.
    /// </summary>
    public static PlaceLocationTypeAb CityPark { get; } = new("city_park");

    /// <summary>
    /// Go Karting Venue.
    /// </summary>
    public static PlaceLocationTypeAb GoKartingVenue { get; } = new("go_karting_venue");

    /// <summary>
    /// Indoor Playground.
    /// </summary>
    public static PlaceLocationTypeAb IndoorPlayground { get; } = new("indoor_playground");

    /// <summary>
    /// Live Music Venue.
    /// </summary>
    public static PlaceLocationTypeAb LiveMusicVenue { get; } = new("live_music_venue");

    /// <summary>
    /// Miniature Golf Course.
    /// </summary>
    public static PlaceLocationTypeAb MiniatureGolfCourse { get; } = new("miniature_golf_course");

    /// <summary>
    /// Paintball Center.
    /// </summary>
    public static PlaceLocationTypeAb PaintballCenter { get; } = new("paintball_center");

    /// <summary>
    /// Vineyard.
    /// </summary>
    public static PlaceLocationTypeAb Vineyard { get; } = new("vineyard");

    /// <summary>
    /// Argentinian Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb ArgentinianRestaurant { get; } = new("argentinian_restaurant");

    /// <summary>
    /// Asian Fusion Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb AsianFusionRestaurant { get; } = new("asian_fusion_restaurant");

    /// <summary>
    /// Australian Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb AustralianRestaurant { get; } = new("australian_restaurant");

    /// <summary>
    /// Austrian Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb AustrianRestaurant { get; } = new("austrian_restaurant");

    /// <summary>
    /// Bangladeshi Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb BangladeshiRestaurant { get; } = new("bangladeshi_restaurant");

    /// <summary>
    /// Basque Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb BasqueRestaurant { get; } = new("basque_restaurant");

    /// <summary>
    /// Bavarian Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb BavarianRestaurant { get; } = new("bavarian_restaurant");

    /// <summary>
    /// Beer Garden.
    /// </summary>
    public static PlaceLocationTypeAb BeerGarden { get; } = new("beer_garden");

    /// <summary>
    /// Belgian Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb BelgianRestaurant { get; } = new("belgian_restaurant");

    /// <summary>
    /// Bistro.
    /// </summary>
    public static PlaceLocationTypeAb Bistro { get; } = new("bistro");

    /// <summary>
    /// Brewery.
    /// </summary>
    public static PlaceLocationTypeAb Brewery { get; } = new("brewery");

    /// <summary>
    /// Brewpub.
    /// </summary>
    public static PlaceLocationTypeAb Brewpub { get; } = new("brewpub");

    /// <summary>
    /// British Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb BritishRestaurant { get; } = new("british_restaurant");

    /// <summary>
    /// Burmese Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb BurmeseRestaurant { get; } = new("burmese_restaurant");

    /// <summary>
    /// Burrito Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb BurritoRestaurant { get; } = new("burrito_restaurant");

    /// <summary>
    /// Cajun Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb CajunRestaurant { get; } = new("cajun_restaurant");

    /// <summary>
    /// Cake Shop.
    /// </summary>
    public static PlaceLocationTypeAb CakeShop { get; } = new("cake_shop");

    /// <summary>
    /// Californian Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb CalifornianRestaurant { get; } = new("californian_restaurant");

    /// <summary>
    /// Cambodian Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb CambodianRestaurant { get; } = new("cambodian_restaurant");

    /// <summary>
    /// Cantonese Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb CantoneseRestaurant { get; } = new("cantonese_restaurant");

    /// <summary>
    /// Caribbean Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb CaribbeanRestaurant { get; } = new("caribbean_restaurant");

    /// <summary>
    /// Chicken Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb ChickenRestaurant { get; } = new("chicken_restaurant");

    /// <summary>
    /// Chicken Wings Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb ChickenWingsRestaurant { get; } = new("chicken_wings_restaurant");

    /// <summary>
    /// Chilean Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb ChileanRestaurant { get; } = new("chilean_restaurant");

    /// <summary>
    /// Chinese Noodle Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb ChineseNoodleRestaurant { get; } = new("chinese_noodle_restaurant");

    /// <summary>
    /// Cocktail Bar.
    /// </summary>
    public static PlaceLocationTypeAb CocktailBar { get; } = new("cocktail_bar");

    /// <summary>
    /// Coffee Roastery.
    /// </summary>
    public static PlaceLocationTypeAb CoffeeRoastery { get; } = new("coffee_roastery");

    /// <summary>
    /// Coffee Stand.
    /// </summary>
    public static PlaceLocationTypeAb CoffeeStand { get; } = new("coffee_stand");

    /// <summary>
    /// Colombian Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb ColombianRestaurant { get; } = new("colombian_restaurant");

    /// <summary>
    /// Croatian Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb CroatianRestaurant { get; } = new("croatian_restaurant");

    /// <summary>
    /// Cuban Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb CubanRestaurant { get; } = new("cuban_restaurant");

    /// <summary>
    /// Czech Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb CzechRestaurant { get; } = new("czech_restaurant");

    /// <summary>
    /// Danish Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb DanishRestaurant { get; } = new("danish_restaurant");

    /// <summary>
    /// Dim Sum Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb DimSumRestaurant { get; } = new("dim_sum_restaurant");

    /// <summary>
    /// Dumpling Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb DumplingRestaurant { get; } = new("dumpling_restaurant");

    /// <summary>
    /// Dutch Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb DutchRestaurant { get; } = new("dutch_restaurant");

    /// <summary>
    /// Eastern European Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb EasternEuropeanRestaurant { get; } = new("eastern_european_restaurant");

    /// <summary>
    /// Ethiopian Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb EthiopianRestaurant { get; } = new("ethiopian_restaurant");

    /// <summary>
    /// European Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb EuropeanRestaurant { get; } = new("european_restaurant");

    /// <summary>
    /// Falafel Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb FalafelRestaurant { get; } = new("falafel_restaurant");

    /// <summary>
    /// Family Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb FamilyRestaurant { get; } = new("family_restaurant");

    /// <summary>
    /// Filipino Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb FilipinoRestaurant { get; } = new("filipino_restaurant");

    /// <summary>
    /// Fish And Chips Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb FishAndChipsRestaurant { get; } = new("fish_and_chips_restaurant");

    /// <summary>
    /// Fondue Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb FondueRestaurant { get; } = new("fondue_restaurant");

    /// <summary>
    /// Fusion Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb FusionRestaurant { get; } = new("fusion_restaurant");

    /// <summary>
    /// Gastropub.
    /// </summary>
    public static PlaceLocationTypeAb Gastropub { get; } = new("gastropub");

    /// <summary>
    /// German Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb GermanRestaurant { get; } = new("german_restaurant");

    /// <summary>
    /// Gyro Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb GyroRestaurant { get; } = new("gyro_restaurant");

    /// <summary>
    /// Halal Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb HalalRestaurant { get; } = new("halal_restaurant");

    /// <summary>
    /// Hawaiian Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb HawaiianRestaurant { get; } = new("hawaiian_restaurant");

    /// <summary>
    /// Hookah Bar.
    /// </summary>
    public static PlaceLocationTypeAb HookahBar { get; } = new("hookah_bar");

    /// <summary>
    /// Hot Dog Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb HotDogRestaurant { get; } = new("hot_dog_restaurant");

    /// <summary>
    /// Hot Dog Stand.
    /// </summary>
    public static PlaceLocationTypeAb HotDogStand { get; } = new("hot_dog_stand");

    /// <summary>
    /// Hot Pot Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb HotPotRestaurant { get; } = new("hot_pot_restaurant");

    /// <summary>
    /// Hungarian Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb HungarianRestaurant { get; } = new("hungarian_restaurant");

    /// <summary>
    /// Irish Pub.
    /// </summary>
    public static PlaceLocationTypeAb IrishPub { get; } = new("irish_pub");

    /// <summary>
    /// Irish Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb IrishRestaurant { get; } = new("irish_restaurant");

    /// <summary>
    /// Israeli Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb IsraeliRestaurant { get; } = new("israeli_restaurant");

    /// <summary>
    /// Japanese Curry Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb JapaneseCurryRestaurant { get; } = new("japanese_curry_restaurant");

    /// <summary>
    /// Japanese Izakaya Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb JapaneseIzakayaRestaurant { get; } = new("japanese_izakaya_restaurant");

    /// <summary>
    /// Kebab Shop.
    /// </summary>
    public static PlaceLocationTypeAb KebabShop { get; } = new("kebab_shop");

    /// <summary>
    /// Korean Barbecue Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb KoreanBarbecueRestaurant { get; } = new("korean_barbecue_restaurant");

    /// <summary>
    /// Latin American Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb LatinAmericanRestaurant { get; } = new("latin_american_restaurant");

    /// <summary>
    /// Lounge Bar.
    /// </summary>
    public static PlaceLocationTypeAb LoungeBar { get; } = new("lounge_bar");

    /// <summary>
    /// Malaysian Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb MalaysianRestaurant { get; } = new("malaysian_restaurant");

    /// <summary>
    /// Mongolian Barbecue Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb MongolianBarbecueRestaurant { get; } = new("mongolian_barbecue_restaurant");

    /// <summary>
    /// Moroccan Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb MoroccanRestaurant { get; } = new("moroccan_restaurant");

    /// <summary>
    /// Noodle Shop.
    /// </summary>
    public static PlaceLocationTypeAb NoodleShop { get; } = new("noodle_shop");

    /// <summary>
    /// North Indian Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb NorthIndianRestaurant { get; } = new("north_indian_restaurant");

    /// <summary>
    /// Oyster Bar Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb OysterBarRestaurant { get; } = new("oyster_bar_restaurant");

    /// <summary>
    /// Pakistani Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb PakistaniRestaurant { get; } = new("pakistani_restaurant");

    /// <summary>
    /// Pastry Shop.
    /// </summary>
    public static PlaceLocationTypeAb PastryShop { get; } = new("pastry_shop");

    /// <summary>
    /// Persian Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb PersianRestaurant { get; } = new("persian_restaurant");

    /// <summary>
    /// Peruvian Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb PeruvianRestaurant { get; } = new("peruvian_restaurant");

    /// <summary>
    /// Pizza Delivery.
    /// </summary>
    public static PlaceLocationTypeAb PizzaDelivery { get; } = new("pizza_delivery");

    /// <summary>
    /// Polish Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb PolishRestaurant { get; } = new("polish_restaurant");

    /// <summary>
    /// Portuguese Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb PortugueseRestaurant { get; } = new("portuguese_restaurant");

    /// <summary>
    /// Romanian Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb RomanianRestaurant { get; } = new("romanian_restaurant");

    /// <summary>
    /// Russian Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb RussianRestaurant { get; } = new("russian_restaurant");

    /// <summary>
    /// Salad Shop.
    /// </summary>
    public static PlaceLocationTypeAb SaladShop { get; } = new("salad_shop");

    /// <summary>
    /// Scandinavian Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb ScandinavianRestaurant { get; } = new("scandinavian_restaurant");

    /// <summary>
    /// Shawarma Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb ShawarmaRestaurant { get; } = new("shawarma_restaurant");

    /// <summary>
    /// Snack Bar.
    /// </summary>
    public static PlaceLocationTypeAb SnackBar { get; } = new("snack_bar");

    /// <summary>
    /// Soul Food Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb SoulFoodRestaurant { get; } = new("soul_food_restaurant");

    /// <summary>
    /// Soup Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb SoupRestaurant { get; } = new("soup_restaurant");

    /// <summary>
    /// South American Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb SouthAmericanRestaurant { get; } = new("south_american_restaurant");

    /// <summary>
    /// South Indian Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb SouthIndianRestaurant { get; } = new("south_indian_restaurant");

    /// <summary>
    /// Southwestern US Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb SouthwesternUsRestaurant { get; } = new("southwestern_us_restaurant");

    /// <summary>
    /// Sports Bar.
    /// </summary>
    public static PlaceLocationTypeAb SportsBar { get; } = new("sports_bar");

    /// <summary>
    /// Sri Lankan Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb SriLankanRestaurant { get; } = new("sri_lankan_restaurant");

    /// <summary>
    /// Swiss Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb SwissRestaurant { get; } = new("swiss_restaurant");

    /// <summary>
    /// Taco Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb TacoRestaurant { get; } = new("taco_restaurant");

    /// <summary>
    /// Taiwanese Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb TaiwaneseRestaurant { get; } = new("taiwanese_restaurant");

    /// <summary>
    /// Tapas Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb TapasRestaurant { get; } = new("tapas_restaurant");

    /// <summary>
    /// Tex Mex Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb TexMexRestaurant { get; } = new("tex_mex_restaurant");

    /// <summary>
    /// Tibetan Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb TibetanRestaurant { get; } = new("tibetan_restaurant");

    /// <summary>
    /// Tonkatsu Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb TonkatsuRestaurant { get; } = new("tonkatsu_restaurant");

    /// <summary>
    /// Ukrainian Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb UkrainianRestaurant { get; } = new("ukrainian_restaurant");

    /// <summary>
    /// Western Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb WesternRestaurant { get; } = new("western_restaurant");

    /// <summary>
    /// Winery.
    /// </summary>
    public static PlaceLocationTypeAb Winery { get; } = new("winery");

    /// <summary>
    /// Yakiniku Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb YakinikuRestaurant { get; } = new("yakiniku_restaurant");

    /// <summary>
    /// Yakitori Restaurant.
    /// </summary>
    public static PlaceLocationTypeAb YakitoriRestaurant { get; } = new("yakitori_restaurant");

    /// <summary>
    /// General Hospital.
    /// </summary>
    public static PlaceLocationTypeAb GeneralHospital { get; } = new("general_hospital");

    /// <summary>
    /// Massage Spa.
    /// </summary>
    public static PlaceLocationTypeAb MassageSpa { get; } = new("massage_spa");

    /// <summary>
    /// Medical Center.
    /// </summary>
    public static PlaceLocationTypeAb MedicalCenter { get; } = new("medical_center");

    /// <summary>
    /// Medical Clinic.
    /// </summary>
    public static PlaceLocationTypeAb MedicalClinic { get; } = new("medical_clinic");

    /// <summary>
    /// Island.
    /// </summary>
    public static PlaceLocationTypeAb Island { get; } = new("island");

    /// <summary>
    /// Lake.
    /// </summary>
    public static PlaceLocationTypeAb Lake { get; } = new("lake");

    /// <summary>
    /// Mountain Peak.
    /// </summary>
    public static PlaceLocationTypeAb MountainPeak { get; } = new("mountain_peak");

    /// <summary>
    /// Nature Preserve.
    /// </summary>
    public static PlaceLocationTypeAb NaturePreserve { get; } = new("nature_preserve");

    /// <summary>
    /// River.
    /// </summary>
    public static PlaceLocationTypeAb River { get; } = new("river");

    /// <summary>
    /// Scenic Spot.
    /// </summary>
    public static PlaceLocationTypeAb ScenicSpot { get; } = new("scenic_spot");

    /// <summary>
    /// Woods.
    /// </summary>
    public static PlaceLocationTypeAb Woods { get; } = new("woods");

    /// <summary>
    /// Buddhist Temple.
    /// </summary>
    public static PlaceLocationTypeAb BuddhistTemple { get; } = new("buddhist_temple");

    /// <summary>
    /// Shinto Shrine.
    /// </summary>
    public static PlaceLocationTypeAb ShintoShrine { get; } = new("shinto_shrine");

    /// <summary>
    /// Aircraft Rental Service.
    /// </summary>
    public static PlaceLocationTypeAb AircraftRentalService { get; } = new("aircraft_rental_service");

    /// <summary>
    /// Association Or Organization.
    /// </summary>
    public static PlaceLocationTypeAb AssociationOrOrganization { get; } = new("association_or_organization");

    /// <summary>
    /// Chauffeur Service.
    /// </summary>
    public static PlaceLocationTypeAb ChauffeurService { get; } = new("chauffeur_service");

    /// <summary>
    /// Employment Agency.
    /// </summary>
    public static PlaceLocationTypeAb EmploymentAgency { get; } = new("employment_agency");

    /// <summary>
    /// Marketing Consultant.
    /// </summary>
    public static PlaceLocationTypeAb MarketingConsultant { get; } = new("marketing_consultant");

    /// <summary>
    /// Non Profit Organization.
    /// </summary>
    public static PlaceLocationTypeAb NonProfitOrganization { get; } = new("non_profit_organization");

    /// <summary>
    /// Pet Boarding Service.
    /// </summary>
    public static PlaceLocationTypeAb PetBoardingService { get; } = new("pet_boarding_service");

    /// <summary>
    /// Pet Care.
    /// </summary>
    public static PlaceLocationTypeAb PetCare { get; } = new("pet_care");

    /// <summary>
    /// Service.
    /// </summary>
    public static PlaceLocationTypeAb Service { get; } = new("service");

    /// <summary>
    /// Shipping Service.
    /// </summary>
    public static PlaceLocationTypeAb ShippingService { get; } = new("shipping_service");

    /// <summary>
    /// Building Materials Store.
    /// </summary>
    public static PlaceLocationTypeAb BuildingMaterialsStore { get; } = new("building_materials_store");

    /// <summary>
    /// Cosmetics Store.
    /// </summary>
    public static PlaceLocationTypeAb CosmeticsStore { get; } = new("cosmetics_store");

    /// <summary>
    /// Discount Supermarket.
    /// </summary>
    public static PlaceLocationTypeAb DiscountSupermarket { get; } = new("discount_supermarket");

    /// <summary>
    /// Farmers Market.
    /// </summary>
    public static PlaceLocationTypeAb FarmersMarket { get; } = new("farmers_market");

    /// <summary>
    /// Flea Market.
    /// </summary>
    public static PlaceLocationTypeAb FleaMarket { get; } = new("flea_market");

    /// <summary>
    /// Garden Center.
    /// </summary>
    public static PlaceLocationTypeAb GardenCenter { get; } = new("garden_center");

    /// <summary>
    /// General Store.
    /// </summary>
    public static PlaceLocationTypeAb GeneralStore { get; } = new("general_store");

    /// <summary>
    /// Health Food Store.
    /// </summary>
    public static PlaceLocationTypeAb HealthFoodStore { get; } = new("health_food_store");

    /// <summary>
    /// Hypermarket.
    /// </summary>
    public static PlaceLocationTypeAb Hypermarket { get; } = new("hypermarket");

    /// <summary>
    /// Sportswear Store.
    /// </summary>
    public static PlaceLocationTypeAb SportswearStore { get; } = new("sportswear_store");

    /// <summary>
    /// Tea Store.
    /// </summary>
    public static PlaceLocationTypeAb TeaStore { get; } = new("tea_store");

    /// <summary>
    /// Thrift Store.
    /// </summary>
    public static PlaceLocationTypeAb ThriftStore { get; } = new("thrift_store");

    /// <summary>
    /// Toy Store.
    /// </summary>
    public static PlaceLocationTypeAb ToyStore { get; } = new("toy_store");

    /// <summary>
    /// Womens Clothing Store.
    /// </summary>
    public static PlaceLocationTypeAb WomensClothingStore { get; } = new("womens_clothing_store");

    /// <summary>
    /// Fishing Pier.
    /// </summary>
    public static PlaceLocationTypeAb FishingPier { get; } = new("fishing_pier");

    /// <summary>
    /// Indoor Golf Course.
    /// </summary>
    public static PlaceLocationTypeAb IndoorGolfCourse { get; } = new("indoor_golf_course");

    /// <summary>
    /// Race Course.
    /// </summary>
    public static PlaceLocationTypeAb RaceCourse { get; } = new("race_course");

    /// <summary>
    /// Sports School.
    /// </summary>
    public static PlaceLocationTypeAb SportsSchool { get; } = new("sports_school");

    /// <summary>
    /// Tennis Court.
    /// </summary>
    public static PlaceLocationTypeAb TennisCourt { get; } = new("tennis_court");

    /// <summary>
    /// Bike Sharing Station.
    /// </summary>
    public static PlaceLocationTypeAb BikeSharingStation { get; } = new("bike_sharing_station");

    /// <summary>
    /// Bridge.
    /// </summary>
    public static PlaceLocationTypeAb Bridge { get; } = new("bridge");

    /// <summary>
    /// Ferry Service.
    /// </summary>
    public static PlaceLocationTypeAb FerryService { get; } = new("ferry_service");

    /// <summary>
    /// Taxi Service.
    /// </summary>
    public static PlaceLocationTypeAb TaxiService { get; } = new("taxi_service");

    /// <summary>
    /// Toll Station.
    /// </summary>
    public static PlaceLocationTypeAb TollStation { get; } = new("toll_station");

    /// <summary>
    /// Train Ticket Office.
    /// </summary>
    public static PlaceLocationTypeAb TrainTicketOffice { get; } = new("train_ticket_office");

    /// <summary>
    /// Tram Stop.
    /// </summary>
    public static PlaceLocationTypeAb TramStop { get; } = new("tram_stop");

    /// <summary>
    /// Transit Stop.
    /// </summary>
    public static PlaceLocationTypeAb TransitStop { get; } = new("transit_stop");

    /// <summary>
    /// Transportation Service.
    /// </summary>
    public static PlaceLocationTypeAb TransportationService { get; } = new("transportation_service");

    /// <summary>
    /// All known Google Places API values for <see cref="PlaceLocationTypeAb"/>.
    /// </summary>
    public static IReadOnlyList<PlaceLocationTypeAb> KnownValues { get; } =
    [
        CarDealer,
        CarRental,
        CarRepair,
        CarWash,
        ElectricVehicleChargingStation,
        GasStation,
        Parking,
        RestStop,
        CorporateOffice,
        Farm,
        Ranch,
        ArtGallery,
        ArtStudio,
        Auditorium,
        CulturalLandmark,
        HistoricalPlace,
        Monument,
        Museum,
        PerformingArtsTheater,
        Sculpture,
        Library,
        Preschool,
        PrimarySchool,
        School,
        SecondarySchool,
        University,
        AdventureSportsCenter,
        Amphitheatre,
        AmusementCenter,
        AmusementPark,
        Aquarium,
        BanquetHall,
        BarbecueArea,
        BotanicalGarden,
        BowlingAlley,
        Casino,
        ChildrensCamp,
        ComedyClub,
        CommunityCenter,
        ConcertHall,
        ConventionCenter,
        CulturalCenter,
        CyclingPark,
        DanceHall,
        DogPark,
        EventVenue,
        FerrisWheel,
        Garden,
        HikingArea,
        HistoricalLandmark,
        InternetCafe,
        Karaoke,
        Marina,
        MovieRental,
        MovieTheater,
        NationalPark,
        NightClub,
        ObservationDeck,
        OffRoadingArea,
        OperaHouse,
        Park,
        PhilharmonicHall,
        PicnicGround,
        Planetarium,
        Plaza,
        RollerCoaster,
        SkateboardPark,
        StatePark,
        TouristAttraction,
        VideoArcade,
        VisitorCenter,
        WaterPark,
        WeddingVenue,
        WildlifePark,
        WildlifeRefuge,
        Zoo,
        PublicBath,
        PublicBathroom,
        Stable,
        Accounting,
        ATM,
        Bank,
        AcaiShop,
        AfghaniRestaurant,
        AfricanRestaurant,
        AmericanRestaurant,
        AsianRestaurant,
        BagelShop,
        Bakery,
        Bar,
        BarAndGrill,
        BarbecueRestaurant,
        BrazilianRestaurant,
        BreakfastRestaurant,
        BrunchRestaurant,
        BuffetRestaurant,
        Cafe,
        Cafeteria,
        CandyStore,
        CatCafe,
        ChineseRestaurant,
        ChocolateFactory,
        ChocolateShop,
        CoffeeShop,
        Confectionery,
        Deli,
        DessertRestaurant,
        DessertShop,
        Diner,
        DogCafe,
        DonutShop,
        FastFoodRestaurant,
        FineDiningRestaurant,
        FoodCourt,
        FrenchRestaurant,
        GreekRestaurant,
        HamburgerRestaurant,
        IceCreamShop,
        IndianRestaurant,
        IndonesianRestaurant,
        ItalianRestaurant,
        JapaneseRestaurant,
        JuiceShop,
        KoreanRestaurant,
        LebaneseRestaurant,
        MealDelivery,
        MealTakeaway,
        MediterraneanRestaurant,
        MexicanRestaurant,
        MiddleEasternRestaurant,
        PizzaRestaurant,
        Pub,
        RamenRestaurant,
        Restaurant,
        SandwichShop,
        SeafoodRestaurant,
        SpanishRestaurant,
        SteakHouse,
        SushiRestaurant,
        TeaHouse,
        ThaiRestaurant,
        TurkishRestaurant,
        VeganRestaurant,
        VegetarianRestaurant,
        VietnameseRestaurant,
        WineBar,
        AdministrativeAreaLevel1,
        AdministrativeAreaLevel2,
        Country,
        Locality,
        PostalCode,
        SchoolDistrict,
        CityHall,
        Courthouse,
        Embassy,
        FireStation,
        GovernmentOffice,
        LocalGovernmentOffice,
        NeighborhoodPoliceStation,
        Police,
        PostOffice,
        Chiropractor,
        DentalClinic,
        Dentist,
        Doctor,
        Drugstore,
        Hospital,
        Massage,
        MedicalLab,
        Pharmacy,
        Physiotherapist,
        Sauna,
        SkinCareClinic,
        Spa,
        TanningStudio,
        WellnessCenter,
        YogaStudio,
        ApartmentBuilding,
        ApartmentComplex,
        CondominiumComplex,
        HousingComplex,
        BedAndBreakfast,
        BudgetJapaneseInn,
        Campground,
        CampingCabin,
        Cottage,
        ExtendedStayHotel,
        Farmstay,
        GuestHouse,
        Hostel,
        Hotel,
        Inn,
        JapaneseInn,
        Lodging,
        MobileHomePark,
        Motel,
        PrivateGuestRoom,
        ResortHotel,
        RvPark,
        Beach,
        Church,
        HinduTemple,
        Mosque,
        Synagogue,
        Astrologer,
        BarberShop,
        Beautician,
        BeautySalon,
        BodyArtService,
        CateringService,
        Cemetery,
        ChildCareAgency,
        Consultant,
        CourierService,
        Electrician,
        Florist,
        FoodDelivery,
        FootCare,
        FuneralHome,
        HairCare,
        HairSalon,
        InsuranceAgency,
        Laundry,
        Lawyer,
        Locksmith,
        MakeupArtist,
        MovingCompany,
        NailSalon,
        Painter,
        Plumber,
        Psychic,
        RealEstateAgency,
        RoofingContractor,
        Storage,
        SummerCampOrganizer,
        Tailor,
        TelecommunicationsServiceProvider,
        TourAgency,
        TouristInformationCenter,
        TravelAgency,
        VeterinaryCare,
        AsianGroceryStore,
        AutoPartsStore,
        BicycleStore,
        BookStore,
        ButcherShop,
        CellPhoneStore,
        ClothingStore,
        ConvenienceStore,
        DepartmentStore,
        DiscountStore,
        ElectronicsStore,
        FoodStore,
        FurnitureStore,
        GiftShop,
        GroceryStore,
        HardwareStore,
        HomeGoodsStore,
        HomeImprovementStore,
        JewelryStore,
        LiquorStore,
        Market,
        PetStore,
        ShoeStore,
        ShoppingMall,
        SportingGoodsStore,
        Store,
        Supermarket,
        WarehouseStore,
        Wholesaler,
        Arena,
        AthleticField,
        FishingCharter,
        FishingPond,
        FitnessCenter,
        GolfCourse,
        Gym,
        IceSkatingRink,
        Playground,
        SkiResort,
        SportsActivityLocation,
        SportsClub,
        SportsCoaching,
        SportsComplex,
        Stadium,
        SwimmingPool,
        Airport,
        Airstrip,
        BusStation,
        BusStop,
        FerryTerminal,
        Heliport,
        InternationalAirport,
        LightRailStation,
        ParkAndRide,
        SubwayStation,
        TaxiStand,
        TrainStation,
        TransitDepot,
        TransitStation,
        TruckStop,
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
        EbikeChargingStation,
        ParkingGarage,
        ParkingLot,
        TireShop,
        TruckDealer,
        BusinessCenter,
        CoworkingSpace,
        Manufacturer,
        Supplier,
        TelevisionStudio,
        ArtMuseum,
        Castle,
        Fountain,
        HistoryMuseum,
        AcademicDepartment,
        EducationalInstitution,
        ResearchInstitute,
        CityPark,
        GoKartingVenue,
        IndoorPlayground,
        LiveMusicVenue,
        MiniatureGolfCourse,
        PaintballCenter,
        Vineyard,
        ArgentinianRestaurant,
        AsianFusionRestaurant,
        AustralianRestaurant,
        AustrianRestaurant,
        BangladeshiRestaurant,
        BasqueRestaurant,
        BavarianRestaurant,
        BeerGarden,
        BelgianRestaurant,
        Bistro,
        Brewery,
        Brewpub,
        BritishRestaurant,
        BurmeseRestaurant,
        BurritoRestaurant,
        CajunRestaurant,
        CakeShop,
        CalifornianRestaurant,
        CambodianRestaurant,
        CantoneseRestaurant,
        CaribbeanRestaurant,
        ChickenRestaurant,
        ChickenWingsRestaurant,
        ChileanRestaurant,
        ChineseNoodleRestaurant,
        CocktailBar,
        CoffeeRoastery,
        CoffeeStand,
        ColombianRestaurant,
        CroatianRestaurant,
        CubanRestaurant,
        CzechRestaurant,
        DanishRestaurant,
        DimSumRestaurant,
        DumplingRestaurant,
        DutchRestaurant,
        EasternEuropeanRestaurant,
        EthiopianRestaurant,
        EuropeanRestaurant,
        FalafelRestaurant,
        FamilyRestaurant,
        FilipinoRestaurant,
        FishAndChipsRestaurant,
        FondueRestaurant,
        FusionRestaurant,
        Gastropub,
        GermanRestaurant,
        GyroRestaurant,
        HalalRestaurant,
        HawaiianRestaurant,
        HookahBar,
        HotDogRestaurant,
        HotDogStand,
        HotPotRestaurant,
        HungarianRestaurant,
        IrishPub,
        IrishRestaurant,
        IsraeliRestaurant,
        JapaneseCurryRestaurant,
        JapaneseIzakayaRestaurant,
        KebabShop,
        KoreanBarbecueRestaurant,
        LatinAmericanRestaurant,
        LoungeBar,
        MalaysianRestaurant,
        MongolianBarbecueRestaurant,
        MoroccanRestaurant,
        NoodleShop,
        NorthIndianRestaurant,
        OysterBarRestaurant,
        PakistaniRestaurant,
        PastryShop,
        PersianRestaurant,
        PeruvianRestaurant,
        PizzaDelivery,
        PolishRestaurant,
        PortugueseRestaurant,
        RomanianRestaurant,
        RussianRestaurant,
        SaladShop,
        ScandinavianRestaurant,
        ShawarmaRestaurant,
        SnackBar,
        SoulFoodRestaurant,
        SoupRestaurant,
        SouthAmericanRestaurant,
        SouthIndianRestaurant,
        SouthwesternUsRestaurant,
        SportsBar,
        SriLankanRestaurant,
        SwissRestaurant,
        TacoRestaurant,
        TaiwaneseRestaurant,
        TapasRestaurant,
        TexMexRestaurant,
        TibetanRestaurant,
        TonkatsuRestaurant,
        UkrainianRestaurant,
        WesternRestaurant,
        Winery,
        YakinikuRestaurant,
        YakitoriRestaurant,
        GeneralHospital,
        MassageSpa,
        MedicalCenter,
        MedicalClinic,
        Island,
        Lake,
        MountainPeak,
        NaturePreserve,
        River,
        ScenicSpot,
        Woods,
        BuddhistTemple,
        ShintoShrine,
        AircraftRentalService,
        AssociationOrOrganization,
        ChauffeurService,
        EmploymentAgency,
        MarketingConsultant,
        NonProfitOrganization,
        PetBoardingService,
        PetCare,
        Service,
        ShippingService,
        BuildingMaterialsStore,
        CosmeticsStore,
        DiscountSupermarket,
        FarmersMarket,
        FleaMarket,
        GardenCenter,
        GeneralStore,
        HealthFoodStore,
        Hypermarket,
        SportswearStore,
        TeaStore,
        ThriftStore,
        ToyStore,
        WomensClothingStore,
        FishingPier,
        IndoorGolfCourse,
        RaceCourse,
        SportsSchool,
        TennisCourt,
        BikeSharingStation,
        Bridge,
        FerryService,
        TaxiService,
        TollStation,
        TrainTicketOffice,
        TramStop,
        TransitStop,
        TransportationService,
    ];

    private static readonly Dictionary<string, PlaceLocationTypeAb> KnownByName = BuildKnownByName();

    private static Dictionary<string, PlaceLocationTypeAb> BuildKnownByName()
    {
        var map = new Dictionary<string, PlaceLocationTypeAb>(StringComparer.OrdinalIgnoreCase);
        foreach (var item in KnownValues)
        {
            map[item.Value] = item;
            map[item.Value.Replace("_", string.Empty)] = item;
        }
        return map;
    }

    /// <summary>
    /// Parses a string into a <see cref="PlaceLocationTypeAb"/>, matching known values (snake_case or PascalCase) or accepting custom Google type strings.
    /// </summary>
    /// <param name="value">The place type string.</param>
    /// <param name="result">The parsed place type.</param>
    /// <returns><c>true</c> if the value is non-empty; otherwise <c>false</c>.</returns>
    public static bool TryParse(string value, out PlaceLocationTypeAb result)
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

        result = new PlaceLocationTypeAb(trimmed);
        return true;
    }

    /// <summary>
    /// Implicitly converts a string to a <see cref="PlaceLocationTypeAb"/>.
    /// </summary>
    /// <param name="value">The Google Places type string value.</param>
    public static implicit operator PlaceLocationTypeAb(string value) => new(value);

    /// <summary>
    /// Implicitly converts a <see cref="PlaceLocationTypeAb"/> to its string value.
    /// </summary>
    /// <param name="type">The place location type.</param>
    public static implicit operator string(PlaceLocationTypeAb type) => type.Value;

    /// <summary>
    /// Implicitly converts a <see cref="PlaceLocationTypeA"/> to a <see cref="PlaceLocationTypeAb"/>.
    /// </summary>
    /// <param name="type">The Table A place location type.</param>
    public static implicit operator PlaceLocationTypeAb(PlaceLocationTypeA type) => new(type.Value);

    /// <summary>
    /// Implicitly converts a <see cref="PlaceLocationTypeB"/> to a <see cref="PlaceLocationTypeAb"/>.
    /// </summary>
    /// <param name="type">The Table B place location type.</param>
    public static implicit operator PlaceLocationTypeAb(PlaceLocationTypeB type) => new(type.Value);

    /// <summary>
    /// Determines whether two <see cref="PlaceLocationTypeAb"/> values are equal.
    /// </summary>
    public static bool operator ==(PlaceLocationTypeAb left, PlaceLocationTypeAb right) => left.Equals(right);

    /// <summary>
    /// Determines whether two <see cref="PlaceLocationTypeAb"/> values are not equal.
    /// </summary>
    public static bool operator !=(PlaceLocationTypeAb left, PlaceLocationTypeAb right) => !left.Equals(right);

    /// <inheritdoc />
    public bool Equals(PlaceLocationTypeAb other) => StringComparer.OrdinalIgnoreCase.Equals(this.Value, other.Value);

    /// <inheritdoc />
    public override bool Equals(object obj) => obj is PlaceLocationTypeAb other && this.Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(this.Value);

    /// <inheritdoc />
    public override string ToString() => this.Value;
}

internal sealed class PlaceLocationTypeAbJsonConverter : JsonConverter<PlaceLocationTypeAb>
{
    public override PlaceLocationTypeAb Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
            return default;

        if (reader.TokenType == JsonTokenType.String)
        {
            var str = reader.GetString();
            if (string.IsNullOrWhiteSpace(str))
                return default;

            return PlaceLocationTypeAb.TryParse(str, out var parsed) ? parsed : new PlaceLocationTypeAb(str);
        }

        throw new JsonException($"Unexpected token {reader.TokenType} when parsing PlaceLocationTypeAb.");
    }

    public override void Write(Utf8JsonWriter writer, PlaceLocationTypeAb value, JsonSerializerOptions options)
    {
        if (string.IsNullOrEmpty(value.Value))
        {
            writer.WriteNullValue();
            return;
        }

        writer.WriteStringValue(value.Value);
    }
}
