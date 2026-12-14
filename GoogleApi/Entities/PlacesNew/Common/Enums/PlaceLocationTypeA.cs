using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GoogleApi.Entities.PlacesNew.Common.Enums;

/// <summary>
/// Place Location Type A.
/// https://developers.google.com/maps/documentation/places/web-service/place-types#table-a
/// </summary>
[JsonConverter(typeof(PlaceLocationTypeAJsonConverter))]
public readonly struct PlaceLocationTypeA : IEquatable<PlaceLocationTypeA>
{
    private readonly string value;

    /// <summary>
    /// Initializes a new instance of the <see cref="PlaceLocationTypeA"/> struct.
    /// </summary>
    /// <param name="value">The Google Places type string value (e.g. "hotel").</param>
    public PlaceLocationTypeA(string value)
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
    public static PlaceLocationTypeA CarDealer { get; } = new("car_dealer");

    /// <summary>
    /// Car Rental.
    /// </summary>
    public static PlaceLocationTypeA CarRental { get; } = new("car_rental");

    /// <summary>
    /// Car Repair.
    /// </summary>
    public static PlaceLocationTypeA CarRepair { get; } = new("car_repair");

    /// <summary>
    /// Car Wash.
    /// </summary>
    public static PlaceLocationTypeA CarWash { get; } = new("car_wash");

    /// <summary>
    /// Electric Vehicle Charging Station.
    /// </summary>
    public static PlaceLocationTypeA ElectricVehicleChargingStation { get; } = new("electric_vehicle_charging_station");

    /// <summary>
    /// Gas Station.
    /// </summary>
    public static PlaceLocationTypeA GasStation { get; } = new("gas_station");

    /// <summary>
    /// Parking.
    /// </summary>
    public static PlaceLocationTypeA Parking { get; } = new("parking");

    /// <summary>
    /// Rest Stop.
    /// </summary>
    public static PlaceLocationTypeA RestStop { get; } = new("rest_stop");

    /// <summary>
    /// Corporate Office.
    /// </summary>
    public static PlaceLocationTypeA CorporateOffice { get; } = new("corporate_office");

    /// <summary>
    /// Farm.
    /// </summary>
    public static PlaceLocationTypeA Farm { get; } = new("farm");

    /// <summary>
    /// Ranch.
    /// </summary>
    public static PlaceLocationTypeA Ranch { get; } = new("ranch");

    /// <summary>
    /// Art Gallery.
    /// </summary>
    public static PlaceLocationTypeA ArtGallery { get; } = new("art_gallery");

    /// <summary>
    /// Art Studio.
    /// </summary>
    public static PlaceLocationTypeA ArtStudio { get; } = new("art_studio");

    /// <summary>
    /// Auditorium.
    /// </summary>
    public static PlaceLocationTypeA Auditorium { get; } = new("auditorium");

    /// <summary>
    /// Cultural Landmark.
    /// </summary>
    public static PlaceLocationTypeA CulturalLandmark { get; } = new("cultural_landmark");

    /// <summary>
    /// Historical Place.
    /// </summary>
    public static PlaceLocationTypeA HistoricalPlace { get; } = new("historical_place");

    /// <summary>
    /// Monument.
    /// </summary>
    public static PlaceLocationTypeA Monument { get; } = new("monument");

    /// <summary>
    /// Museum.
    /// </summary>
    public static PlaceLocationTypeA Museum { get; } = new("museum");

    /// <summary>
    /// Performing Arts Theater.
    /// </summary>
    public static PlaceLocationTypeA PerformingArtsTheater { get; } = new("performing_arts_theater");

    /// <summary>
    /// Sculpture.
    /// </summary>
    public static PlaceLocationTypeA Sculpture { get; } = new("sculpture");

    /// <summary>
    /// Library.
    /// </summary>
    public static PlaceLocationTypeA Library { get; } = new("library");

    /// <summary>
    /// Preschool.
    /// </summary>
    public static PlaceLocationTypeA Preschool { get; } = new("preschool");

    /// <summary>
    /// Primary School.
    /// </summary>
    public static PlaceLocationTypeA PrimarySchool { get; } = new("primary_school");

    /// <summary>
    /// School.
    /// </summary>
    public static PlaceLocationTypeA School { get; } = new("school");

    /// <summary>
    /// Secondary School.
    /// </summary>
    public static PlaceLocationTypeA SecondarySchool { get; } = new("secondary_school");

    /// <summary>
    /// University.
    /// </summary>
    public static PlaceLocationTypeA University { get; } = new("university");

    /// <summary>
    /// Adventure Sports Center.
    /// </summary>
    public static PlaceLocationTypeA AdventureSportsCenter { get; } = new("adventure_sports_center");

    /// <summary>
    /// Amphitheatre.
    /// </summary>
    public static PlaceLocationTypeA Amphitheatre { get; } = new("amphitheatre");

    /// <summary>
    /// Amusement Center.
    /// </summary>
    public static PlaceLocationTypeA AmusementCenter { get; } = new("amusement_center");

    /// <summary>
    /// Amusement Park.
    /// </summary>
    public static PlaceLocationTypeA AmusementPark { get; } = new("amusement_park");

    /// <summary>
    /// Aquarium.
    /// </summary>
    public static PlaceLocationTypeA Aquarium { get; } = new("aquarium");

    /// <summary>
    /// Banquet Hall.
    /// </summary>
    public static PlaceLocationTypeA BanquetHall { get; } = new("banquet_hall");

    /// <summary>
    /// Barbecue Area.
    /// </summary>
    public static PlaceLocationTypeA BarbecueArea { get; } = new("barbecue_area");

    /// <summary>
    /// Botanical Garden.
    /// </summary>
    public static PlaceLocationTypeA BotanicalGarden { get; } = new("botanical_garden");

    /// <summary>
    /// Bowling Alley.
    /// </summary>
    public static PlaceLocationTypeA BowlingAlley { get; } = new("bowling_alley");

    /// <summary>
    /// Casino.
    /// </summary>
    public static PlaceLocationTypeA Casino { get; } = new("casino");

    /// <summary>
    /// Children's Camp.
    /// </summary>
    public static PlaceLocationTypeA ChildrensCamp { get; } = new("childrens_camp");

    /// <summary>
    /// Comedy Club.
    /// </summary>
    public static PlaceLocationTypeA ComedyClub { get; } = new("comedy_club");

    /// <summary>
    /// Community Center.
    /// </summary>
    public static PlaceLocationTypeA CommunityCenter { get; } = new("community_center");

    /// <summary>
    /// Concert Hall.
    /// </summary>
    public static PlaceLocationTypeA ConcertHall { get; } = new("concert_hall");

    /// <summary>
    /// Convention Center.
    /// </summary>
    public static PlaceLocationTypeA ConventionCenter { get; } = new("convention_center");

    /// <summary>
    /// Cultural Center.
    /// </summary>
    public static PlaceLocationTypeA CulturalCenter { get; } = new("cultural_center");

    /// <summary>
    /// Cycling Park.
    /// </summary>
    public static PlaceLocationTypeA CyclingPark { get; } = new("cycling_park");

    /// <summary>
    /// Dance Hall.
    /// </summary>
    public static PlaceLocationTypeA DanceHall { get; } = new("dance_hall");

    /// <summary>
    /// Dog Park.
    /// </summary>
    public static PlaceLocationTypeA DogPark { get; } = new("dog_park");

    /// <summary>
    /// Event Venue.
    /// </summary>
    public static PlaceLocationTypeA EventVenue { get; } = new("event_venue");

    /// <summary>
    /// Ferris Wheel.
    /// </summary>
    public static PlaceLocationTypeA FerrisWheel { get; } = new("ferris_wheel");

    /// <summary>
    /// Garden.
    /// </summary>
    public static PlaceLocationTypeA Garden { get; } = new("garden");

    /// <summary>
    /// Hiking Area.
    /// </summary>
    public static PlaceLocationTypeA HikingArea { get; } = new("hiking_area");

    /// <summary>
    /// Historical Landmark.
    /// </summary>
    public static PlaceLocationTypeA HistoricalLandmark { get; } = new("historical_landmark");

    /// <summary>
    /// Internet Cafe.
    /// </summary>
    public static PlaceLocationTypeA InternetCafe { get; } = new("internet_cafe");

    /// <summary>
    /// Karaoke.
    /// </summary>
    public static PlaceLocationTypeA Karaoke { get; } = new("karaoke");

    /// <summary>
    /// Marina.
    /// </summary>
    public static PlaceLocationTypeA Marina { get; } = new("marina");

    /// <summary>
    /// Movie Rental.
    /// </summary>
    public static PlaceLocationTypeA MovieRental { get; } = new("movie_rental");

    /// <summary>
    /// Movie Theater.
    /// </summary>
    public static PlaceLocationTypeA MovieTheater { get; } = new("movie_theater");

    /// <summary>
    /// National Park.
    /// </summary>
    public static PlaceLocationTypeA NationalPark { get; } = new("national_park");

    /// <summary>
    /// Night Club.
    /// </summary>
    public static PlaceLocationTypeA NightClub { get; } = new("night_club");

    /// <summary>
    /// Observation Deck.
    /// </summary>
    public static PlaceLocationTypeA ObservationDeck { get; } = new("observation_deck");

    /// <summary>
    /// Off-Roading Area.
    /// </summary>
    public static PlaceLocationTypeA OffRoadingArea { get; } = new("off_roading_area");

    /// <summary>
    /// Opera House.
    /// </summary>
    public static PlaceLocationTypeA OperaHouse { get; } = new("opera_house");

    /// <summary>
    /// Park.
    /// </summary>
    public static PlaceLocationTypeA Park { get; } = new("park");

    /// <summary>
    /// Philharmonic Hall.
    /// </summary>
    public static PlaceLocationTypeA PhilharmonicHall { get; } = new("philharmonic_hall");

    /// <summary>
    /// Picnic Ground.
    /// </summary>
    public static PlaceLocationTypeA PicnicGround { get; } = new("picnic_ground");

    /// <summary>
    /// Planetarium.
    /// </summary>
    public static PlaceLocationTypeA Planetarium { get; } = new("planetarium");

    /// <summary>
    /// Plaza.
    /// </summary>
    public static PlaceLocationTypeA Plaza { get; } = new("plaza");

    /// <summary>
    /// Roller Coaster.
    /// </summary>
    public static PlaceLocationTypeA RollerCoaster { get; } = new("roller_coaster");

    /// <summary>
    /// Skateboard Park.
    /// </summary>
    public static PlaceLocationTypeA SkateboardPark { get; } = new("skateboard_park");

    /// <summary>
    /// State Park.
    /// </summary>
    public static PlaceLocationTypeA StatePark { get; } = new("state_park");

    /// <summary>
    /// Tourist Attraction.
    /// </summary>
    public static PlaceLocationTypeA TouristAttraction { get; } = new("tourist_attraction");

    /// <summary>
    /// Video Arcade.
    /// </summary>
    public static PlaceLocationTypeA VideoArcade { get; } = new("video_arcade");

    /// <summary>
    /// Visitor Center.
    /// </summary>
    public static PlaceLocationTypeA VisitorCenter { get; } = new("visitor_center");

    /// <summary>
    /// Water Park.
    /// </summary>
    public static PlaceLocationTypeA WaterPark { get; } = new("water_park");

    /// <summary>
    /// Wedding Venue.
    /// </summary>
    public static PlaceLocationTypeA WeddingVenue { get; } = new("wedding_venue");

    /// <summary>
    /// Wildlife Park.
    /// </summary>
    public static PlaceLocationTypeA WildlifePark { get; } = new("wildlife_park");

    /// <summary>
    /// Wildlife Refuge.
    /// </summary>
    public static PlaceLocationTypeA WildlifeRefuge { get; } = new("wildlife_refuge");

    /// <summary>
    /// Zoo.
    /// </summary>
    public static PlaceLocationTypeA Zoo { get; } = new("zoo");

    /// <summary>
    /// Public Bath.
    /// </summary>
    public static PlaceLocationTypeA PublicBath { get; } = new("public_bath");

    /// <summary>
    /// Public Bathroom.
    /// </summary>
    public static PlaceLocationTypeA PublicBathroom { get; } = new("public_bathroom");

    /// <summary>
    /// Stable.
    /// </summary>
    public static PlaceLocationTypeA Stable { get; } = new("stable");

    /// <summary>
    /// Accounting.
    /// </summary>
    public static PlaceLocationTypeA Accounting { get; } = new("accounting");

    /// <summary>
    /// ATM.
    /// </summary>
    public static PlaceLocationTypeA ATM { get; } = new("atm");

    /// <summary>
    /// Bank.
    /// </summary>
    public static PlaceLocationTypeA Bank { get; } = new("bank");

    /// <summary>
    /// Acai Shop.
    /// </summary>
    public static PlaceLocationTypeA AcaiShop { get; } = new("acai_shop");

    /// <summary>
    /// Afghani Restaurant.
    /// </summary>
    public static PlaceLocationTypeA AfghaniRestaurant { get; } = new("afghani_restaurant");

    /// <summary>
    /// African Restaurant.
    /// </summary>
    public static PlaceLocationTypeA AfricanRestaurant { get; } = new("african_restaurant");

    /// <summary>
    /// American Restaurant.
    /// </summary>
    public static PlaceLocationTypeA AmericanRestaurant { get; } = new("american_restaurant");

    /// <summary>
    /// Asian Restaurant.
    /// </summary>
    public static PlaceLocationTypeA AsianRestaurant { get; } = new("asian_restaurant");

    /// <summary>
    /// Bagel Shop.
    /// </summary>
    public static PlaceLocationTypeA BagelShop { get; } = new("bagel_shop");

    /// <summary>
    /// Bakery.
    /// </summary>
    public static PlaceLocationTypeA Bakery { get; } = new("bakery");

    /// <summary>
    /// Bar.
    /// </summary>
    public static PlaceLocationTypeA Bar { get; } = new("bar");

    /// <summary>
    /// Bar and Grill.
    /// </summary>
    public static PlaceLocationTypeA BarAndGrill { get; } = new("bar_and_grill");

    /// <summary>
    /// Barbecue Restaurant.
    /// </summary>
    public static PlaceLocationTypeA BarbecueRestaurant { get; } = new("barbecue_restaurant");

    /// <summary>
    /// Brazilian Restaurant.
    /// </summary>
    public static PlaceLocationTypeA BrazilianRestaurant { get; } = new("brazilian_restaurant");

    /// <summary>
    /// Breakfast Restaurant.
    /// </summary>
    public static PlaceLocationTypeA BreakfastRestaurant { get; } = new("breakfast_restaurant");

    /// <summary>
    /// Brunch Restaurant.
    /// </summary>
    public static PlaceLocationTypeA BrunchRestaurant { get; } = new("brunch_restaurant");

    /// <summary>
    /// Buffet Restaurant.
    /// </summary>
    public static PlaceLocationTypeA BuffetRestaurant { get; } = new("buffet_restaurant");

    /// <summary>
    /// Cafe.
    /// </summary>
    public static PlaceLocationTypeA Cafe { get; } = new("cafe");

    /// <summary>
    /// Cafeteria.
    /// </summary>
    public static PlaceLocationTypeA Cafeteria { get; } = new("cafeteria");

    /// <summary>
    /// Candy Store.
    /// </summary>
    public static PlaceLocationTypeA CandyStore { get; } = new("candy_store");

    /// <summary>
    /// Cat Cafe.
    /// </summary>
    public static PlaceLocationTypeA CatCafe { get; } = new("cat_cafe");

    /// <summary>
    /// Chinese Restaurant.
    /// </summary>
    public static PlaceLocationTypeA ChineseRestaurant { get; } = new("chinese_restaurant");

    /// <summary>
    /// Chocolate Factory.
    /// </summary>
    public static PlaceLocationTypeA ChocolateFactory { get; } = new("chocolate_factory");

    /// <summary>
    /// Chocolate Shop.
    /// </summary>
    public static PlaceLocationTypeA ChocolateShop { get; } = new("chocolate_shop");

    /// <summary>
    /// Coffee Shop.
    /// </summary>
    public static PlaceLocationTypeA CoffeeShop { get; } = new("coffee_shop");

    /// <summary>
    /// Confectionery.
    /// </summary>
    public static PlaceLocationTypeA Confectionery { get; } = new("confectionery");

    /// <summary>
    /// Deli.
    /// </summary>
    public static PlaceLocationTypeA Deli { get; } = new("deli");

    /// <summary>
    /// Dessert Restaurant.
    /// </summary>
    public static PlaceLocationTypeA DessertRestaurant { get; } = new("dessert_restaurant");

    /// <summary>
    /// Dessert Shop.
    /// </summary>
    public static PlaceLocationTypeA DessertShop { get; } = new("dessert_shop");

    /// <summary>
    /// Diner.
    /// </summary>
    public static PlaceLocationTypeA Diner { get; } = new("diner");

    /// <summary>
    /// Dog Cafe.
    /// </summary>
    public static PlaceLocationTypeA DogCafe { get; } = new("dog_cafe");

    /// <summary>
    /// Donut Shop.
    /// </summary>
    public static PlaceLocationTypeA DonutShop { get; } = new("donut_shop");

    /// <summary>
    /// Fast Food Restaurant.
    /// </summary>
    public static PlaceLocationTypeA FastFoodRestaurant { get; } = new("fast_food_restaurant");

    /// <summary>
    /// Fine Dining Restaurant.
    /// </summary>
    public static PlaceLocationTypeA FineDiningRestaurant { get; } = new("fine_dining_restaurant");

    /// <summary>
    /// Food Court.
    /// </summary>
    public static PlaceLocationTypeA FoodCourt { get; } = new("food_court");

    /// <summary>
    /// French Restaurant.
    /// </summary>
    public static PlaceLocationTypeA FrenchRestaurant { get; } = new("french_restaurant");

    /// <summary>
    /// Greek Restaurant.
    /// </summary>
    public static PlaceLocationTypeA GreekRestaurant { get; } = new("greek_restaurant");

    /// <summary>
    /// Hamburger Restaurant.
    /// </summary>
    public static PlaceLocationTypeA HamburgerRestaurant { get; } = new("hamburger_restaurant");

    /// <summary>
    /// Ice Cream Shop.
    /// </summary>
    public static PlaceLocationTypeA IceCreamShop { get; } = new("ice_cream_shop");

    /// <summary>
    /// Indian Restaurant.
    /// </summary>
    public static PlaceLocationTypeA IndianRestaurant { get; } = new("indian_restaurant");

    /// <summary>
    /// Indonesian Restaurant.
    /// </summary>
    public static PlaceLocationTypeA IndonesianRestaurant { get; } = new("indonesian_restaurant");

    /// <summary>
    /// Italian Restaurant.
    /// </summary>
    public static PlaceLocationTypeA ItalianRestaurant { get; } = new("italian_restaurant");

    /// <summary>
    /// Japanese Restaurant.
    /// </summary>
    public static PlaceLocationTypeA JapaneseRestaurant { get; } = new("japanese_restaurant");

    /// <summary>
    /// Juice Shop.
    /// </summary>
    public static PlaceLocationTypeA JuiceShop { get; } = new("juice_shop");

    /// <summary>
    /// Korean Restaurant.
    /// </summary>
    public static PlaceLocationTypeA KoreanRestaurant { get; } = new("korean_restaurant");

    /// <summary>
    /// Lebanese Restaurant.
    /// </summary>
    public static PlaceLocationTypeA LebaneseRestaurant { get; } = new("lebanese_restaurant");

    /// <summary>
    /// Meal Delivery.
    /// </summary>
    public static PlaceLocationTypeA MealDelivery { get; } = new("meal_delivery");

    /// <summary>
    /// Meal Takeaway.
    /// </summary>
    public static PlaceLocationTypeA MealTakeaway { get; } = new("meal_takeaway");

    /// <summary>
    /// Mediterranean Restaurant.
    /// </summary>
    public static PlaceLocationTypeA MediterraneanRestaurant { get; } = new("mediterranean_restaurant");

    /// <summary>
    /// Mexican Restaurant.
    /// </summary>
    public static PlaceLocationTypeA MexicanRestaurant { get; } = new("mexican_restaurant");

    /// <summary>
    /// Middle Eastern Restaurant.
    /// </summary>
    public static PlaceLocationTypeA MiddleEasternRestaurant { get; } = new("middle_eastern_restaurant");

    /// <summary>
    /// Pizza Restaurant.
    /// </summary>
    public static PlaceLocationTypeA PizzaRestaurant { get; } = new("pizza_restaurant");

    /// <summary>
    /// Pub.
    /// </summary>
    public static PlaceLocationTypeA Pub { get; } = new("pub");

    /// <summary>
    /// Ramen Restaurant.
    /// </summary>
    public static PlaceLocationTypeA RamenRestaurant { get; } = new("ramen_restaurant");

    /// <summary>
    /// Restaurant.
    /// </summary>
    public static PlaceLocationTypeA Restaurant { get; } = new("restaurant");

    /// <summary>
    /// Sandwich Shop.
    /// </summary>
    public static PlaceLocationTypeA SandwichShop { get; } = new("sandwich_shop");

    /// <summary>
    /// Seafood Restaurant.
    /// </summary>
    public static PlaceLocationTypeA SeafoodRestaurant { get; } = new("seafood_restaurant");

    /// <summary>
    /// Spanish Restaurant.
    /// </summary>
    public static PlaceLocationTypeA SpanishRestaurant { get; } = new("spanish_restaurant");

    /// <summary>
    /// Steak House.
    /// </summary>
    public static PlaceLocationTypeA SteakHouse { get; } = new("steak_house");

    /// <summary>
    /// Sushi Restaurant.
    /// </summary>
    public static PlaceLocationTypeA SushiRestaurant { get; } = new("sushi_restaurant");

    /// <summary>
    /// Tea House.
    /// </summary>
    public static PlaceLocationTypeA TeaHouse { get; } = new("tea_house");

    /// <summary>
    /// Thai Restaurant.
    /// </summary>
    public static PlaceLocationTypeA ThaiRestaurant { get; } = new("thai_restaurant");

    /// <summary>
    /// Turkish Restaurant.
    /// </summary>
    public static PlaceLocationTypeA TurkishRestaurant { get; } = new("turkish_restaurant");

    /// <summary>
    /// Vegan Restaurant.
    /// </summary>
    public static PlaceLocationTypeA VeganRestaurant { get; } = new("vegan_restaurant");

    /// <summary>
    /// Vegetarian Restaurant.
    /// </summary>
    public static PlaceLocationTypeA VegetarianRestaurant { get; } = new("vegetarian_restaurant");

    /// <summary>
    /// Vietnamese Restaurant.
    /// </summary>
    public static PlaceLocationTypeA VietnameseRestaurant { get; } = new("vietnamese_restaurant");

    /// <summary>
    /// Wine Bar.
    /// </summary>
    public static PlaceLocationTypeA WineBar { get; } = new("wine_bar");

    /// <summary>
    /// Administrative Area Level 1.
    /// </summary>
    public static PlaceLocationTypeA AdministrativeAreaLevel1 { get; } = new("administrative_area_level_1");

    /// <summary>
    /// Administrative Area Level 2.
    /// </summary>
    public static PlaceLocationTypeA AdministrativeAreaLevel2 { get; } = new("administrative_area_level_2");

    /// <summary>
    /// Country.
    /// </summary>
    public static PlaceLocationTypeA Country { get; } = new("country");

    /// <summary>
    /// Locality.
    /// </summary>
    public static PlaceLocationTypeA Locality { get; } = new("locality");

    /// <summary>
    /// Postal Code.
    /// </summary>
    public static PlaceLocationTypeA PostalCode { get; } = new("postal_code");

    /// <summary>
    /// School District.
    /// </summary>
    public static PlaceLocationTypeA SchoolDistrict { get; } = new("school_district");

    /// <summary>
    /// City Hall.
    /// </summary>
    public static PlaceLocationTypeA CityHall { get; } = new("city_hall");

    /// <summary>
    /// Courthouse.
    /// </summary>
    public static PlaceLocationTypeA Courthouse { get; } = new("courthouse");

    /// <summary>
    /// Embassy.
    /// </summary>
    public static PlaceLocationTypeA Embassy { get; } = new("embassy");

    /// <summary>
    /// Fire Station.
    /// </summary>
    public static PlaceLocationTypeA FireStation { get; } = new("fire_station");

    /// <summary>
    /// Government Office.
    /// </summary>
    public static PlaceLocationTypeA GovernmentOffice { get; } = new("government_office");

    /// <summary>
    /// Local Government Office.
    /// </summary>
    public static PlaceLocationTypeA LocalGovernmentOffice { get; } = new("local_government_office");

    /// <summary>
    /// Neighborhood Police Station (Japan only).
    /// </summary>
    public static PlaceLocationTypeA NeighborhoodPoliceStation { get; } = new("neighborhood_police_station");

    /// <summary>
    /// Police.
    /// </summary>
    public static PlaceLocationTypeA Police { get; } = new("police");

    /// <summary>
    /// Post Office.
    /// </summary>
    public static PlaceLocationTypeA PostOffice { get; } = new("post_office");

    /// <summary>
    /// Chiropractor.
    /// </summary>
    public static PlaceLocationTypeA Chiropractor { get; } = new("chiropractor");

    /// <summary>
    /// Dental Clinic.
    /// </summary>
    public static PlaceLocationTypeA DentalClinic { get; } = new("dental_clinic");

    /// <summary>
    /// Dentist.
    /// </summary>
    public static PlaceLocationTypeA Dentist { get; } = new("dentist");

    /// <summary>
    /// Doctor.
    /// </summary>
    public static PlaceLocationTypeA Doctor { get; } = new("doctor");

    /// <summary>
    /// Drugstore.
    /// </summary>
    public static PlaceLocationTypeA Drugstore { get; } = new("drugstore");

    /// <summary>
    /// Hospital.
    /// </summary>
    public static PlaceLocationTypeA Hospital { get; } = new("hospital");

    /// <summary>
    /// Massage.
    /// </summary>
    public static PlaceLocationTypeA Massage { get; } = new("massage");

    /// <summary>
    /// Medical Lab.
    /// </summary>
    public static PlaceLocationTypeA MedicalLab { get; } = new("medical_lab");

    /// <summary>
    /// Pharmacy.
    /// </summary>
    public static PlaceLocationTypeA Pharmacy { get; } = new("pharmacy");

    /// <summary>
    /// Physiotherapist.
    /// </summary>
    public static PlaceLocationTypeA Physiotherapist { get; } = new("physiotherapist");

    /// <summary>
    /// Sauna.
    /// </summary>
    public static PlaceLocationTypeA Sauna { get; } = new("sauna");

    /// <summary>
    /// Skin Care Clinic.
    /// </summary>
    public static PlaceLocationTypeA SkinCareClinic { get; } = new("skin_care_clinic");

    /// <summary>
    /// Spa.
    /// </summary>
    public static PlaceLocationTypeA Spa { get; } = new("spa");

    /// <summary>
    /// Tanning Studio.
    /// </summary>
    public static PlaceLocationTypeA TanningStudio { get; } = new("tanning_studio");

    /// <summary>
    /// Wellness Center.
    /// </summary>
    public static PlaceLocationTypeA WellnessCenter { get; } = new("wellness_center");

    /// <summary>
    /// Yoga Studio.
    /// </summary>
    public static PlaceLocationTypeA YogaStudio { get; } = new("yoga_studio");

    /// <summary>
    /// Apartment Building.
    /// </summary>
    public static PlaceLocationTypeA ApartmentBuilding { get; } = new("apartment_building");

    /// <summary>
    /// Apartment Complex.
    /// </summary>
    public static PlaceLocationTypeA ApartmentComplex { get; } = new("apartment_complex");

    /// <summary>
    /// Condominium Complex.
    /// </summary>
    public static PlaceLocationTypeA CondominiumComplex { get; } = new("condominium_complex");

    /// <summary>
    /// Housing Complex.
    /// </summary>
    public static PlaceLocationTypeA HousingComplex { get; } = new("housing_complex");

    /// <summary>
    /// Bed and Breakfast.
    /// </summary>
    public static PlaceLocationTypeA BedAndBreakfast { get; } = new("bed_and_breakfast");

    /// <summary>
    /// Budget Japanese Inn.
    /// </summary>
    public static PlaceLocationTypeA BudgetJapaneseInn { get; } = new("budget_japanese_inn");

    /// <summary>
    /// Campground.
    /// </summary>
    public static PlaceLocationTypeA Campground { get; } = new("campground");

    /// <summary>
    /// Camping Cabin.
    /// </summary>
    public static PlaceLocationTypeA CampingCabin { get; } = new("camping_cabin");

    /// <summary>
    /// Cottage.
    /// </summary>
    public static PlaceLocationTypeA Cottage { get; } = new("cottage");

    /// <summary>
    /// Extended Stay Hotel.
    /// </summary>
    public static PlaceLocationTypeA ExtendedStayHotel { get; } = new("extended_stay_hotel");

    /// <summary>
    /// Farmstay.
    /// </summary>
    public static PlaceLocationTypeA Farmstay { get; } = new("farmstay");

    /// <summary>
    /// Guest House.
    /// </summary>
    public static PlaceLocationTypeA GuestHouse { get; } = new("guest_house");

    /// <summary>
    /// Hostel.
    /// </summary>
    public static PlaceLocationTypeA Hostel { get; } = new("hostel");

    /// <summary>
    /// Hotel.
    /// </summary>
    public static PlaceLocationTypeA Hotel { get; } = new("hotel");

    /// <summary>
    /// Inn.
    /// </summary>
    public static PlaceLocationTypeA Inn { get; } = new("inn");

    /// <summary>
    /// Japanese Inn.
    /// </summary>
    public static PlaceLocationTypeA JapaneseInn { get; } = new("japanese_inn");

    /// <summary>
    /// Lodging.
    /// </summary>
    public static PlaceLocationTypeA Lodging { get; } = new("lodging");

    /// <summary>
    /// Mobile Home Park.
    /// </summary>
    public static PlaceLocationTypeA MobileHomePark { get; } = new("mobile_home_park");

    /// <summary>
    /// Motel.
    /// </summary>
    public static PlaceLocationTypeA Motel { get; } = new("motel");

    /// <summary>
    /// Private Guest Room.
    /// </summary>
    public static PlaceLocationTypeA PrivateGuestRoom { get; } = new("private_guest_room");

    /// <summary>
    /// Resort Hotel.
    /// </summary>
    public static PlaceLocationTypeA ResortHotel { get; } = new("resort_hotel");

    /// <summary>
    /// RV Park.
    /// </summary>
    public static PlaceLocationTypeA RvPark { get; } = new("rv_park");

    /// <summary>
    /// Beach.
    /// </summary>
    public static PlaceLocationTypeA Beach { get; } = new("beach");

    /// <summary>
    /// Church.
    /// </summary>
    public static PlaceLocationTypeA Church { get; } = new("church");

    /// <summary>
    /// Hindu Temple.
    /// </summary>
    public static PlaceLocationTypeA HinduTemple { get; } = new("hindu_temple");

    /// <summary>
    /// Mosque.
    /// </summary>
    public static PlaceLocationTypeA Mosque { get; } = new("mosque");

    /// <summary>
    /// Synagogue.
    /// </summary>
    public static PlaceLocationTypeA Synagogue { get; } = new("synagogue");

    /// <summary>
    /// Astrologer.
    /// </summary>
    public static PlaceLocationTypeA Astrologer { get; } = new("astrologer");

    /// <summary>
    /// Barber Shop.
    /// </summary>
    public static PlaceLocationTypeA BarberShop { get; } = new("barber_shop");

    /// <summary>
    /// Beautician.
    /// </summary>
    public static PlaceLocationTypeA Beautician { get; } = new("beautician");

    /// <summary>
    /// Beauty Salon.
    /// </summary>
    public static PlaceLocationTypeA BeautySalon { get; } = new("beauty_salon");

    /// <summary>
    /// Body Art Service.
    /// </summary>
    public static PlaceLocationTypeA BodyArtService { get; } = new("body_art_service");

    /// <summary>
    /// Catering Service.
    /// </summary>
    public static PlaceLocationTypeA CateringService { get; } = new("catering_service");

    /// <summary>
    /// Cemetery.
    /// </summary>
    public static PlaceLocationTypeA Cemetery { get; } = new("cemetery");

    /// <summary>
    /// Child Care Agency.
    /// </summary>
    public static PlaceLocationTypeA ChildCareAgency { get; } = new("child_care_agency");

    /// <summary>
    /// Consultant.
    /// </summary>
    public static PlaceLocationTypeA Consultant { get; } = new("consultant");

    /// <summary>
    /// Courier Service.
    /// </summary>
    public static PlaceLocationTypeA CourierService { get; } = new("courier_service");

    /// <summary>
    /// Electrician.
    /// </summary>
    public static PlaceLocationTypeA Electrician { get; } = new("electrician");

    /// <summary>
    /// Florist.
    /// </summary>
    public static PlaceLocationTypeA Florist { get; } = new("florist");

    /// <summary>
    /// Food Delivery.
    /// </summary>
    public static PlaceLocationTypeA FoodDelivery { get; } = new("food_delivery");

    /// <summary>
    /// Foot Care.
    /// </summary>
    public static PlaceLocationTypeA FootCare { get; } = new("foot_care");

    /// <summary>
    /// Funeral Home.
    /// </summary>
    public static PlaceLocationTypeA FuneralHome { get; } = new("funeral_home");

    /// <summary>
    /// Hair Care.
    /// </summary>
    public static PlaceLocationTypeA HairCare { get; } = new("hair_care");

    /// <summary>
    /// Hair Salon.
    /// </summary>
    public static PlaceLocationTypeA HairSalon { get; } = new("hair_salon");

    /// <summary>
    /// Insurance Agency.
    /// </summary>
    public static PlaceLocationTypeA InsuranceAgency { get; } = new("insurance_agency");

    /// <summary>
    /// Laundry.
    /// </summary>
    public static PlaceLocationTypeA Laundry { get; } = new("laundry");

    /// <summary>
    /// Lawyer.
    /// </summary>
    public static PlaceLocationTypeA Lawyer { get; } = new("lawyer");

    /// <summary>
    /// Locksmith.
    /// </summary>
    public static PlaceLocationTypeA Locksmith { get; } = new("locksmith");

    /// <summary>
    /// Makeup Artist.
    /// </summary>
    public static PlaceLocationTypeA MakeupArtist { get; } = new("makeup_artist");

    /// <summary>
    /// Moving Company.
    /// </summary>
    public static PlaceLocationTypeA MovingCompany { get; } = new("moving_company");

    /// <summary>
    /// Nail Salon.
    /// </summary>
    public static PlaceLocationTypeA NailSalon { get; } = new("nail_salon");

    /// <summary>
    /// Painter.
    /// </summary>
    public static PlaceLocationTypeA Painter { get; } = new("painter");

    /// <summary>
    /// Plumber.
    /// </summary>
    public static PlaceLocationTypeA Plumber { get; } = new("plumber");

    /// <summary>
    /// Psychic.
    /// </summary>
    public static PlaceLocationTypeA Psychic { get; } = new("psychic");

    /// <summary>
    /// Real Estate Agency.
    /// </summary>
    public static PlaceLocationTypeA RealEstateAgency { get; } = new("real_estate_agency");

    /// <summary>
    /// Roofing Contractor.
    /// </summary>
    public static PlaceLocationTypeA RoofingContractor { get; } = new("roofing_contractor");

    /// <summary>
    /// Storage.
    /// </summary>
    public static PlaceLocationTypeA Storage { get; } = new("storage");

    /// <summary>
    /// Summer Camp Organizer.
    /// </summary>
    public static PlaceLocationTypeA SummerCampOrganizer { get; } = new("summer_camp_organizer");

    /// <summary>
    /// Tailor.
    /// </summary>
    public static PlaceLocationTypeA Tailor { get; } = new("tailor");

    /// <summary>
    /// Telecommunications Service Provider.
    /// </summary>
    public static PlaceLocationTypeA TelecommunicationsServiceProvider { get; } = new("telecommunications_service_provider");

    /// <summary>
    /// Tour Agency.
    /// </summary>
    public static PlaceLocationTypeA TourAgency { get; } = new("tour_agency");

    /// <summary>
    /// Tourist Information Center.
    /// </summary>
    public static PlaceLocationTypeA TouristInformationCenter { get; } = new("tourist_information_center");

    /// <summary>
    /// Travel Agency.
    /// </summary>
    public static PlaceLocationTypeA TravelAgency { get; } = new("travel_agency");

    /// <summary>
    /// Veterinary Care.
    /// </summary>
    public static PlaceLocationTypeA VeterinaryCare { get; } = new("veterinary_care");

    /// <summary>
    /// Asian Grocery Store.
    /// </summary>
    public static PlaceLocationTypeA AsianGroceryStore { get; } = new("asian_grocery_store");

    /// <summary>
    /// Auto Parts Store.
    /// </summary>
    public static PlaceLocationTypeA AutoPartsStore { get; } = new("auto_parts_store");

    /// <summary>
    /// Bicycle Store.
    /// </summary>
    public static PlaceLocationTypeA BicycleStore { get; } = new("bicycle_store");

    /// <summary>
    /// Book Store.
    /// </summary>
    public static PlaceLocationTypeA BookStore { get; } = new("book_store");

    /// <summary>
    /// Butcher Shop.
    /// </summary>
    public static PlaceLocationTypeA ButcherShop { get; } = new("butcher_shop");

    /// <summary>
    /// Cell Phone Store.
    /// </summary>
    public static PlaceLocationTypeA CellPhoneStore { get; } = new("cell_phone_store");

    /// <summary>
    /// Clothing Store.
    /// </summary>
    public static PlaceLocationTypeA ClothingStore { get; } = new("clothing_store");

    /// <summary>
    /// Convenience Store.
    /// </summary>
    public static PlaceLocationTypeA ConvenienceStore { get; } = new("convenience_store");

    /// <summary>
    /// Department Store.
    /// </summary>
    public static PlaceLocationTypeA DepartmentStore { get; } = new("department_store");

    /// <summary>
    /// Discount Store.
    /// </summary>
    public static PlaceLocationTypeA DiscountStore { get; } = new("discount_store");

    /// <summary>
    /// Electronics Store.
    /// </summary>
    public static PlaceLocationTypeA ElectronicsStore { get; } = new("electronics_store");

    /// <summary>
    /// Food Store.
    /// </summary>
    public static PlaceLocationTypeA FoodStore { get; } = new("food_store");

    /// <summary>
    /// Furniture Store.
    /// </summary>
    public static PlaceLocationTypeA FurnitureStore { get; } = new("furniture_store");

    /// <summary>
    /// Gift Shop.
    /// </summary>
    public static PlaceLocationTypeA GiftShop { get; } = new("gift_shop");

    /// <summary>
    /// Grocery Store.
    /// </summary>
    public static PlaceLocationTypeA GroceryStore { get; } = new("grocery_store");

    /// <summary>
    /// Hardware Store.
    /// </summary>
    public static PlaceLocationTypeA HardwareStore { get; } = new("hardware_store");

    /// <summary>
    /// Home Goods Store.
    /// </summary>
    public static PlaceLocationTypeA HomeGoodsStore { get; } = new("home_goods_store");

    /// <summary>
    /// Home Improvement Store.
    /// </summary>
    public static PlaceLocationTypeA HomeImprovementStore { get; } = new("home_improvement_store");

    /// <summary>
    /// Jewelry Store.
    /// </summary>
    public static PlaceLocationTypeA JewelryStore { get; } = new("jewelry_store");

    /// <summary>
    /// Liquor Store.
    /// </summary>
    public static PlaceLocationTypeA LiquorStore { get; } = new("liquor_store");

    /// <summary>
    /// Market.
    /// </summary>
    public static PlaceLocationTypeA Market { get; } = new("market");

    /// <summary>
    /// Pet Store.
    /// </summary>
    public static PlaceLocationTypeA PetStore { get; } = new("pet_store");

    /// <summary>
    /// Shoe Store.
    /// </summary>
    public static PlaceLocationTypeA ShoeStore { get; } = new("shoe_store");

    /// <summary>
    /// Shopping Mall.
    /// </summary>
    public static PlaceLocationTypeA ShoppingMall { get; } = new("shopping_mall");

    /// <summary>
    /// Sporting Goods Store.
    /// </summary>
    public static PlaceLocationTypeA SportingGoodsStore { get; } = new("sporting_goods_store");

    /// <summary>
    /// Store.
    /// </summary>
    public static PlaceLocationTypeA Store { get; } = new("store");

    /// <summary>
    /// Supermarket.
    /// </summary>
    public static PlaceLocationTypeA Supermarket { get; } = new("supermarket");

    /// <summary>
    /// Warehouse Store.
    /// </summary>
    public static PlaceLocationTypeA WarehouseStore { get; } = new("warehouse_store");

    /// <summary>
    /// Wholesaler.
    /// </summary>
    public static PlaceLocationTypeA Wholesaler { get; } = new("wholesaler");

    /// <summary>
    /// Arena.
    /// </summary>
    public static PlaceLocationTypeA Arena { get; } = new("arena");

    /// <summary>
    /// Athletic Field.
    /// </summary>
    public static PlaceLocationTypeA AthleticField { get; } = new("athletic_field");

    /// <summary>
    /// Fishing Charter.
    /// </summary>
    public static PlaceLocationTypeA FishingCharter { get; } = new("fishing_charter");

    /// <summary>
    /// Fishing Pond.
    /// </summary>
    public static PlaceLocationTypeA FishingPond { get; } = new("fishing_pond");

    /// <summary>
    /// Fitness Center.
    /// </summary>
    public static PlaceLocationTypeA FitnessCenter { get; } = new("fitness_center");

    /// <summary>
    /// Golf Course.
    /// </summary>
    public static PlaceLocationTypeA GolfCourse { get; } = new("golf_course");

    /// <summary>
    /// Gym.
    /// </summary>
    public static PlaceLocationTypeA Gym { get; } = new("gym");

    /// <summary>
    /// Ice Skating Rink.
    /// </summary>
    public static PlaceLocationTypeA IceSkatingRink { get; } = new("ice_skating_rink");

    /// <summary>
    /// Playground.
    /// </summary>
    public static PlaceLocationTypeA Playground { get; } = new("playground");

    /// <summary>
    /// Ski Resort.
    /// </summary>
    public static PlaceLocationTypeA SkiResort { get; } = new("ski_resort");

    /// <summary>
    /// Sports Activity Location.
    /// </summary>
    public static PlaceLocationTypeA SportsActivityLocation { get; } = new("sports_activity_location");

    /// <summary>
    /// Sports Club.
    /// </summary>
    public static PlaceLocationTypeA SportsClub { get; } = new("sports_club");

    /// <summary>
    /// Sports Coaching.
    /// </summary>
    public static PlaceLocationTypeA SportsCoaching { get; } = new("sports_coaching");

    /// <summary>
    /// Sports Complex.
    /// </summary>
    public static PlaceLocationTypeA SportsComplex { get; } = new("sports_complex");

    /// <summary>
    /// Stadium.
    /// </summary>
    public static PlaceLocationTypeA Stadium { get; } = new("stadium");

    /// <summary>
    /// Swimming Pool.
    /// </summary>
    public static PlaceLocationTypeA SwimmingPool { get; } = new("swimming_pool");

    /// <summary>
    /// Airport.
    /// </summary>
    public static PlaceLocationTypeA Airport { get; } = new("airport");

    /// <summary>
    /// Airstrip.
    /// </summary>
    public static PlaceLocationTypeA Airstrip { get; } = new("airstrip");

    /// <summary>
    /// Bus Station.
    /// </summary>
    public static PlaceLocationTypeA BusStation { get; } = new("bus_station");

    /// <summary>
    /// Bus Stop.
    /// </summary>
    public static PlaceLocationTypeA BusStop { get; } = new("bus_stop");

    /// <summary>
    /// Ferry Terminal.
    /// </summary>
    public static PlaceLocationTypeA FerryTerminal { get; } = new("ferry_terminal");

    /// <summary>
    /// Heliport.
    /// </summary>
    public static PlaceLocationTypeA Heliport { get; } = new("heliport");

    /// <summary>
    /// International Airport.
    /// </summary>
    public static PlaceLocationTypeA InternationalAirport { get; } = new("international_airport");

    /// <summary>
    /// Light Rail Station.
    /// </summary>
    public static PlaceLocationTypeA LightRailStation { get; } = new("light_rail_station");

    /// <summary>
    /// Park and Ride.
    /// </summary>
    public static PlaceLocationTypeA ParkAndRide { get; } = new("park_and_ride");

    /// <summary>
    /// Subway Station.
    /// </summary>
    public static PlaceLocationTypeA SubwayStation { get; } = new("subway_station");

    /// <summary>
    /// Taxi Stand.
    /// </summary>
    public static PlaceLocationTypeA TaxiStand { get; } = new("taxi_stand");

    /// <summary>
    /// Train Station.
    /// </summary>
    public static PlaceLocationTypeA TrainStation { get; } = new("train_station");

    /// <summary>
    /// Transit Depot.
    /// </summary>
    public static PlaceLocationTypeA TransitDepot { get; } = new("transit_depot");

    /// <summary>
    /// Transit Station.
    /// </summary>
    public static PlaceLocationTypeA TransitStation { get; } = new("transit_station");

    /// <summary>
    /// Truck Stop.
    /// </summary>
    public static PlaceLocationTypeA TruckStop { get; } = new("truck_stop");

    /// <summary>
    /// Ebike Charging Station.
    /// </summary>
    public static PlaceLocationTypeA EbikeChargingStation { get; } = new("ebike_charging_station");

    /// <summary>
    /// Parking Garage.
    /// </summary>
    public static PlaceLocationTypeA ParkingGarage { get; } = new("parking_garage");

    /// <summary>
    /// Parking Lot.
    /// </summary>
    public static PlaceLocationTypeA ParkingLot { get; } = new("parking_lot");

    /// <summary>
    /// Tire Shop.
    /// </summary>
    public static PlaceLocationTypeA TireShop { get; } = new("tire_shop");

    /// <summary>
    /// Truck Dealer.
    /// </summary>
    public static PlaceLocationTypeA TruckDealer { get; } = new("truck_dealer");

    /// <summary>
    /// Business Center.
    /// </summary>
    public static PlaceLocationTypeA BusinessCenter { get; } = new("business_center");

    /// <summary>
    /// Coworking Space.
    /// </summary>
    public static PlaceLocationTypeA CoworkingSpace { get; } = new("coworking_space");

    /// <summary>
    /// Manufacturer.
    /// </summary>
    public static PlaceLocationTypeA Manufacturer { get; } = new("manufacturer");

    /// <summary>
    /// Supplier.
    /// </summary>
    public static PlaceLocationTypeA Supplier { get; } = new("supplier");

    /// <summary>
    /// Television Studio.
    /// </summary>
    public static PlaceLocationTypeA TelevisionStudio { get; } = new("television_studio");

    /// <summary>
    /// Art Museum.
    /// </summary>
    public static PlaceLocationTypeA ArtMuseum { get; } = new("art_museum");

    /// <summary>
    /// Castle.
    /// </summary>
    public static PlaceLocationTypeA Castle { get; } = new("castle");

    /// <summary>
    /// Fountain.
    /// </summary>
    public static PlaceLocationTypeA Fountain { get; } = new("fountain");

    /// <summary>
    /// History Museum.
    /// </summary>
    public static PlaceLocationTypeA HistoryMuseum { get; } = new("history_museum");

    /// <summary>
    /// Academic Department.
    /// </summary>
    public static PlaceLocationTypeA AcademicDepartment { get; } = new("academic_department");

    /// <summary>
    /// Educational Institution.
    /// </summary>
    public static PlaceLocationTypeA EducationalInstitution { get; } = new("educational_institution");

    /// <summary>
    /// Research Institute.
    /// </summary>
    public static PlaceLocationTypeA ResearchInstitute { get; } = new("research_institute");

    /// <summary>
    /// City Park.
    /// </summary>
    public static PlaceLocationTypeA CityPark { get; } = new("city_park");

    /// <summary>
    /// Go Karting Venue.
    /// </summary>
    public static PlaceLocationTypeA GoKartingVenue { get; } = new("go_karting_venue");

    /// <summary>
    /// Indoor Playground.
    /// </summary>
    public static PlaceLocationTypeA IndoorPlayground { get; } = new("indoor_playground");

    /// <summary>
    /// Live Music Venue.
    /// </summary>
    public static PlaceLocationTypeA LiveMusicVenue { get; } = new("live_music_venue");

    /// <summary>
    /// Miniature Golf Course.
    /// </summary>
    public static PlaceLocationTypeA MiniatureGolfCourse { get; } = new("miniature_golf_course");

    /// <summary>
    /// Paintball Center.
    /// </summary>
    public static PlaceLocationTypeA PaintballCenter { get; } = new("paintball_center");

    /// <summary>
    /// Vineyard.
    /// </summary>
    public static PlaceLocationTypeA Vineyard { get; } = new("vineyard");

    /// <summary>
    /// Argentinian Restaurant.
    /// </summary>
    public static PlaceLocationTypeA ArgentinianRestaurant { get; } = new("argentinian_restaurant");

    /// <summary>
    /// Asian Fusion Restaurant.
    /// </summary>
    public static PlaceLocationTypeA AsianFusionRestaurant { get; } = new("asian_fusion_restaurant");

    /// <summary>
    /// Australian Restaurant.
    /// </summary>
    public static PlaceLocationTypeA AustralianRestaurant { get; } = new("australian_restaurant");

    /// <summary>
    /// Austrian Restaurant.
    /// </summary>
    public static PlaceLocationTypeA AustrianRestaurant { get; } = new("austrian_restaurant");

    /// <summary>
    /// Bangladeshi Restaurant.
    /// </summary>
    public static PlaceLocationTypeA BangladeshiRestaurant { get; } = new("bangladeshi_restaurant");

    /// <summary>
    /// Basque Restaurant.
    /// </summary>
    public static PlaceLocationTypeA BasqueRestaurant { get; } = new("basque_restaurant");

    /// <summary>
    /// Bavarian Restaurant.
    /// </summary>
    public static PlaceLocationTypeA BavarianRestaurant { get; } = new("bavarian_restaurant");

    /// <summary>
    /// Beer Garden.
    /// </summary>
    public static PlaceLocationTypeA BeerGarden { get; } = new("beer_garden");

    /// <summary>
    /// Belgian Restaurant.
    /// </summary>
    public static PlaceLocationTypeA BelgianRestaurant { get; } = new("belgian_restaurant");

    /// <summary>
    /// Bistro.
    /// </summary>
    public static PlaceLocationTypeA Bistro { get; } = new("bistro");

    /// <summary>
    /// Brewery.
    /// </summary>
    public static PlaceLocationTypeA Brewery { get; } = new("brewery");

    /// <summary>
    /// Brewpub.
    /// </summary>
    public static PlaceLocationTypeA Brewpub { get; } = new("brewpub");

    /// <summary>
    /// British Restaurant.
    /// </summary>
    public static PlaceLocationTypeA BritishRestaurant { get; } = new("british_restaurant");

    /// <summary>
    /// Burmese Restaurant.
    /// </summary>
    public static PlaceLocationTypeA BurmeseRestaurant { get; } = new("burmese_restaurant");

    /// <summary>
    /// Burrito Restaurant.
    /// </summary>
    public static PlaceLocationTypeA BurritoRestaurant { get; } = new("burrito_restaurant");

    /// <summary>
    /// Cajun Restaurant.
    /// </summary>
    public static PlaceLocationTypeA CajunRestaurant { get; } = new("cajun_restaurant");

    /// <summary>
    /// Cake Shop.
    /// </summary>
    public static PlaceLocationTypeA CakeShop { get; } = new("cake_shop");

    /// <summary>
    /// Californian Restaurant.
    /// </summary>
    public static PlaceLocationTypeA CalifornianRestaurant { get; } = new("californian_restaurant");

    /// <summary>
    /// Cambodian Restaurant.
    /// </summary>
    public static PlaceLocationTypeA CambodianRestaurant { get; } = new("cambodian_restaurant");

    /// <summary>
    /// Cantonese Restaurant.
    /// </summary>
    public static PlaceLocationTypeA CantoneseRestaurant { get; } = new("cantonese_restaurant");

    /// <summary>
    /// Caribbean Restaurant.
    /// </summary>
    public static PlaceLocationTypeA CaribbeanRestaurant { get; } = new("caribbean_restaurant");

    /// <summary>
    /// Chicken Restaurant.
    /// </summary>
    public static PlaceLocationTypeA ChickenRestaurant { get; } = new("chicken_restaurant");

    /// <summary>
    /// Chicken Wings Restaurant.
    /// </summary>
    public static PlaceLocationTypeA ChickenWingsRestaurant { get; } = new("chicken_wings_restaurant");

    /// <summary>
    /// Chilean Restaurant.
    /// </summary>
    public static PlaceLocationTypeA ChileanRestaurant { get; } = new("chilean_restaurant");

    /// <summary>
    /// Chinese Noodle Restaurant.
    /// </summary>
    public static PlaceLocationTypeA ChineseNoodleRestaurant { get; } = new("chinese_noodle_restaurant");

    /// <summary>
    /// Cocktail Bar.
    /// </summary>
    public static PlaceLocationTypeA CocktailBar { get; } = new("cocktail_bar");

    /// <summary>
    /// Coffee Roastery.
    /// </summary>
    public static PlaceLocationTypeA CoffeeRoastery { get; } = new("coffee_roastery");

    /// <summary>
    /// Coffee Stand.
    /// </summary>
    public static PlaceLocationTypeA CoffeeStand { get; } = new("coffee_stand");

    /// <summary>
    /// Colombian Restaurant.
    /// </summary>
    public static PlaceLocationTypeA ColombianRestaurant { get; } = new("colombian_restaurant");

    /// <summary>
    /// Croatian Restaurant.
    /// </summary>
    public static PlaceLocationTypeA CroatianRestaurant { get; } = new("croatian_restaurant");

    /// <summary>
    /// Cuban Restaurant.
    /// </summary>
    public static PlaceLocationTypeA CubanRestaurant { get; } = new("cuban_restaurant");

    /// <summary>
    /// Czech Restaurant.
    /// </summary>
    public static PlaceLocationTypeA CzechRestaurant { get; } = new("czech_restaurant");

    /// <summary>
    /// Danish Restaurant.
    /// </summary>
    public static PlaceLocationTypeA DanishRestaurant { get; } = new("danish_restaurant");

    /// <summary>
    /// Dim Sum Restaurant.
    /// </summary>
    public static PlaceLocationTypeA DimSumRestaurant { get; } = new("dim_sum_restaurant");

    /// <summary>
    /// Dumpling Restaurant.
    /// </summary>
    public static PlaceLocationTypeA DumplingRestaurant { get; } = new("dumpling_restaurant");

    /// <summary>
    /// Dutch Restaurant.
    /// </summary>
    public static PlaceLocationTypeA DutchRestaurant { get; } = new("dutch_restaurant");

    /// <summary>
    /// Eastern European Restaurant.
    /// </summary>
    public static PlaceLocationTypeA EasternEuropeanRestaurant { get; } = new("eastern_european_restaurant");

    /// <summary>
    /// Ethiopian Restaurant.
    /// </summary>
    public static PlaceLocationTypeA EthiopianRestaurant { get; } = new("ethiopian_restaurant");

    /// <summary>
    /// European Restaurant.
    /// </summary>
    public static PlaceLocationTypeA EuropeanRestaurant { get; } = new("european_restaurant");

    /// <summary>
    /// Falafel Restaurant.
    /// </summary>
    public static PlaceLocationTypeA FalafelRestaurant { get; } = new("falafel_restaurant");

    /// <summary>
    /// Family Restaurant.
    /// </summary>
    public static PlaceLocationTypeA FamilyRestaurant { get; } = new("family_restaurant");

    /// <summary>
    /// Filipino Restaurant.
    /// </summary>
    public static PlaceLocationTypeA FilipinoRestaurant { get; } = new("filipino_restaurant");

    /// <summary>
    /// Fish And Chips Restaurant.
    /// </summary>
    public static PlaceLocationTypeA FishAndChipsRestaurant { get; } = new("fish_and_chips_restaurant");

    /// <summary>
    /// Fondue Restaurant.
    /// </summary>
    public static PlaceLocationTypeA FondueRestaurant { get; } = new("fondue_restaurant");

    /// <summary>
    /// Fusion Restaurant.
    /// </summary>
    public static PlaceLocationTypeA FusionRestaurant { get; } = new("fusion_restaurant");

    /// <summary>
    /// Gastropub.
    /// </summary>
    public static PlaceLocationTypeA Gastropub { get; } = new("gastropub");

    /// <summary>
    /// German Restaurant.
    /// </summary>
    public static PlaceLocationTypeA GermanRestaurant { get; } = new("german_restaurant");

    /// <summary>
    /// Gyro Restaurant.
    /// </summary>
    public static PlaceLocationTypeA GyroRestaurant { get; } = new("gyro_restaurant");

    /// <summary>
    /// Halal Restaurant.
    /// </summary>
    public static PlaceLocationTypeA HalalRestaurant { get; } = new("halal_restaurant");

    /// <summary>
    /// Hawaiian Restaurant.
    /// </summary>
    public static PlaceLocationTypeA HawaiianRestaurant { get; } = new("hawaiian_restaurant");

    /// <summary>
    /// Hookah Bar.
    /// </summary>
    public static PlaceLocationTypeA HookahBar { get; } = new("hookah_bar");

    /// <summary>
    /// Hot Dog Restaurant.
    /// </summary>
    public static PlaceLocationTypeA HotDogRestaurant { get; } = new("hot_dog_restaurant");

    /// <summary>
    /// Hot Dog Stand.
    /// </summary>
    public static PlaceLocationTypeA HotDogStand { get; } = new("hot_dog_stand");

    /// <summary>
    /// Hot Pot Restaurant.
    /// </summary>
    public static PlaceLocationTypeA HotPotRestaurant { get; } = new("hot_pot_restaurant");

    /// <summary>
    /// Hungarian Restaurant.
    /// </summary>
    public static PlaceLocationTypeA HungarianRestaurant { get; } = new("hungarian_restaurant");

    /// <summary>
    /// Irish Pub.
    /// </summary>
    public static PlaceLocationTypeA IrishPub { get; } = new("irish_pub");

    /// <summary>
    /// Irish Restaurant.
    /// </summary>
    public static PlaceLocationTypeA IrishRestaurant { get; } = new("irish_restaurant");

    /// <summary>
    /// Israeli Restaurant.
    /// </summary>
    public static PlaceLocationTypeA IsraeliRestaurant { get; } = new("israeli_restaurant");

    /// <summary>
    /// Japanese Curry Restaurant.
    /// </summary>
    public static PlaceLocationTypeA JapaneseCurryRestaurant { get; } = new("japanese_curry_restaurant");

    /// <summary>
    /// Japanese Izakaya Restaurant.
    /// </summary>
    public static PlaceLocationTypeA JapaneseIzakayaRestaurant { get; } = new("japanese_izakaya_restaurant");

    /// <summary>
    /// Kebab Shop.
    /// </summary>
    public static PlaceLocationTypeA KebabShop { get; } = new("kebab_shop");

    /// <summary>
    /// Korean Barbecue Restaurant.
    /// </summary>
    public static PlaceLocationTypeA KoreanBarbecueRestaurant { get; } = new("korean_barbecue_restaurant");

    /// <summary>
    /// Latin American Restaurant.
    /// </summary>
    public static PlaceLocationTypeA LatinAmericanRestaurant { get; } = new("latin_american_restaurant");

    /// <summary>
    /// Lounge Bar.
    /// </summary>
    public static PlaceLocationTypeA LoungeBar { get; } = new("lounge_bar");

    /// <summary>
    /// Malaysian Restaurant.
    /// </summary>
    public static PlaceLocationTypeA MalaysianRestaurant { get; } = new("malaysian_restaurant");

    /// <summary>
    /// Mongolian Barbecue Restaurant.
    /// </summary>
    public static PlaceLocationTypeA MongolianBarbecueRestaurant { get; } = new("mongolian_barbecue_restaurant");

    /// <summary>
    /// Moroccan Restaurant.
    /// </summary>
    public static PlaceLocationTypeA MoroccanRestaurant { get; } = new("moroccan_restaurant");

    /// <summary>
    /// Noodle Shop.
    /// </summary>
    public static PlaceLocationTypeA NoodleShop { get; } = new("noodle_shop");

    /// <summary>
    /// North Indian Restaurant.
    /// </summary>
    public static PlaceLocationTypeA NorthIndianRestaurant { get; } = new("north_indian_restaurant");

    /// <summary>
    /// Oyster Bar Restaurant.
    /// </summary>
    public static PlaceLocationTypeA OysterBarRestaurant { get; } = new("oyster_bar_restaurant");

    /// <summary>
    /// Pakistani Restaurant.
    /// </summary>
    public static PlaceLocationTypeA PakistaniRestaurant { get; } = new("pakistani_restaurant");

    /// <summary>
    /// Pastry Shop.
    /// </summary>
    public static PlaceLocationTypeA PastryShop { get; } = new("pastry_shop");

    /// <summary>
    /// Persian Restaurant.
    /// </summary>
    public static PlaceLocationTypeA PersianRestaurant { get; } = new("persian_restaurant");

    /// <summary>
    /// Peruvian Restaurant.
    /// </summary>
    public static PlaceLocationTypeA PeruvianRestaurant { get; } = new("peruvian_restaurant");

    /// <summary>
    /// Pizza Delivery.
    /// </summary>
    public static PlaceLocationTypeA PizzaDelivery { get; } = new("pizza_delivery");

    /// <summary>
    /// Polish Restaurant.
    /// </summary>
    public static PlaceLocationTypeA PolishRestaurant { get; } = new("polish_restaurant");

    /// <summary>
    /// Portuguese Restaurant.
    /// </summary>
    public static PlaceLocationTypeA PortugueseRestaurant { get; } = new("portuguese_restaurant");

    /// <summary>
    /// Romanian Restaurant.
    /// </summary>
    public static PlaceLocationTypeA RomanianRestaurant { get; } = new("romanian_restaurant");

    /// <summary>
    /// Russian Restaurant.
    /// </summary>
    public static PlaceLocationTypeA RussianRestaurant { get; } = new("russian_restaurant");

    /// <summary>
    /// Salad Shop.
    /// </summary>
    public static PlaceLocationTypeA SaladShop { get; } = new("salad_shop");

    /// <summary>
    /// Scandinavian Restaurant.
    /// </summary>
    public static PlaceLocationTypeA ScandinavianRestaurant { get; } = new("scandinavian_restaurant");

    /// <summary>
    /// Shawarma Restaurant.
    /// </summary>
    public static PlaceLocationTypeA ShawarmaRestaurant { get; } = new("shawarma_restaurant");

    /// <summary>
    /// Snack Bar.
    /// </summary>
    public static PlaceLocationTypeA SnackBar { get; } = new("snack_bar");

    /// <summary>
    /// Soul Food Restaurant.
    /// </summary>
    public static PlaceLocationTypeA SoulFoodRestaurant { get; } = new("soul_food_restaurant");

    /// <summary>
    /// Soup Restaurant.
    /// </summary>
    public static PlaceLocationTypeA SoupRestaurant { get; } = new("soup_restaurant");

    /// <summary>
    /// South American Restaurant.
    /// </summary>
    public static PlaceLocationTypeA SouthAmericanRestaurant { get; } = new("south_american_restaurant");

    /// <summary>
    /// South Indian Restaurant.
    /// </summary>
    public static PlaceLocationTypeA SouthIndianRestaurant { get; } = new("south_indian_restaurant");

    /// <summary>
    /// Southwestern US Restaurant.
    /// </summary>
    public static PlaceLocationTypeA SouthwesternUsRestaurant { get; } = new("southwestern_us_restaurant");

    /// <summary>
    /// Sports Bar.
    /// </summary>
    public static PlaceLocationTypeA SportsBar { get; } = new("sports_bar");

    /// <summary>
    /// Sri Lankan Restaurant.
    /// </summary>
    public static PlaceLocationTypeA SriLankanRestaurant { get; } = new("sri_lankan_restaurant");

    /// <summary>
    /// Swiss Restaurant.
    /// </summary>
    public static PlaceLocationTypeA SwissRestaurant { get; } = new("swiss_restaurant");

    /// <summary>
    /// Taco Restaurant.
    /// </summary>
    public static PlaceLocationTypeA TacoRestaurant { get; } = new("taco_restaurant");

    /// <summary>
    /// Taiwanese Restaurant.
    /// </summary>
    public static PlaceLocationTypeA TaiwaneseRestaurant { get; } = new("taiwanese_restaurant");

    /// <summary>
    /// Tapas Restaurant.
    /// </summary>
    public static PlaceLocationTypeA TapasRestaurant { get; } = new("tapas_restaurant");

    /// <summary>
    /// Tex Mex Restaurant.
    /// </summary>
    public static PlaceLocationTypeA TexMexRestaurant { get; } = new("tex_mex_restaurant");

    /// <summary>
    /// Tibetan Restaurant.
    /// </summary>
    public static PlaceLocationTypeA TibetanRestaurant { get; } = new("tibetan_restaurant");

    /// <summary>
    /// Tonkatsu Restaurant.
    /// </summary>
    public static PlaceLocationTypeA TonkatsuRestaurant { get; } = new("tonkatsu_restaurant");

    /// <summary>
    /// Ukrainian Restaurant.
    /// </summary>
    public static PlaceLocationTypeA UkrainianRestaurant { get; } = new("ukrainian_restaurant");

    /// <summary>
    /// Western Restaurant.
    /// </summary>
    public static PlaceLocationTypeA WesternRestaurant { get; } = new("western_restaurant");

    /// <summary>
    /// Winery.
    /// </summary>
    public static PlaceLocationTypeA Winery { get; } = new("winery");

    /// <summary>
    /// Yakiniku Restaurant.
    /// </summary>
    public static PlaceLocationTypeA YakinikuRestaurant { get; } = new("yakiniku_restaurant");

    /// <summary>
    /// Yakitori Restaurant.
    /// </summary>
    public static PlaceLocationTypeA YakitoriRestaurant { get; } = new("yakitori_restaurant");

    /// <summary>
    /// General Hospital.
    /// </summary>
    public static PlaceLocationTypeA GeneralHospital { get; } = new("general_hospital");

    /// <summary>
    /// Massage Spa.
    /// </summary>
    public static PlaceLocationTypeA MassageSpa { get; } = new("massage_spa");

    /// <summary>
    /// Medical Center.
    /// </summary>
    public static PlaceLocationTypeA MedicalCenter { get; } = new("medical_center");

    /// <summary>
    /// Medical Clinic.
    /// </summary>
    public static PlaceLocationTypeA MedicalClinic { get; } = new("medical_clinic");

    /// <summary>
    /// Island.
    /// </summary>
    public static PlaceLocationTypeA Island { get; } = new("island");

    /// <summary>
    /// Lake.
    /// </summary>
    public static PlaceLocationTypeA Lake { get; } = new("lake");

    /// <summary>
    /// Mountain Peak.
    /// </summary>
    public static PlaceLocationTypeA MountainPeak { get; } = new("mountain_peak");

    /// <summary>
    /// Nature Preserve.
    /// </summary>
    public static PlaceLocationTypeA NaturePreserve { get; } = new("nature_preserve");

    /// <summary>
    /// River.
    /// </summary>
    public static PlaceLocationTypeA River { get; } = new("river");

    /// <summary>
    /// Scenic Spot.
    /// </summary>
    public static PlaceLocationTypeA ScenicSpot { get; } = new("scenic_spot");

    /// <summary>
    /// Woods.
    /// </summary>
    public static PlaceLocationTypeA Woods { get; } = new("woods");

    /// <summary>
    /// Buddhist Temple.
    /// </summary>
    public static PlaceLocationTypeA BuddhistTemple { get; } = new("buddhist_temple");

    /// <summary>
    /// Shinto Shrine.
    /// </summary>
    public static PlaceLocationTypeA ShintoShrine { get; } = new("shinto_shrine");

    /// <summary>
    /// Aircraft Rental Service.
    /// </summary>
    public static PlaceLocationTypeA AircraftRentalService { get; } = new("aircraft_rental_service");

    /// <summary>
    /// Association Or Organization.
    /// </summary>
    public static PlaceLocationTypeA AssociationOrOrganization { get; } = new("association_or_organization");

    /// <summary>
    /// Chauffeur Service.
    /// </summary>
    public static PlaceLocationTypeA ChauffeurService { get; } = new("chauffeur_service");

    /// <summary>
    /// Employment Agency.
    /// </summary>
    public static PlaceLocationTypeA EmploymentAgency { get; } = new("employment_agency");

    /// <summary>
    /// Marketing Consultant.
    /// </summary>
    public static PlaceLocationTypeA MarketingConsultant { get; } = new("marketing_consultant");

    /// <summary>
    /// Non Profit Organization.
    /// </summary>
    public static PlaceLocationTypeA NonProfitOrganization { get; } = new("non_profit_organization");

    /// <summary>
    /// Pet Boarding Service.
    /// </summary>
    public static PlaceLocationTypeA PetBoardingService { get; } = new("pet_boarding_service");

    /// <summary>
    /// Pet Care.
    /// </summary>
    public static PlaceLocationTypeA PetCare { get; } = new("pet_care");

    /// <summary>
    /// Service.
    /// </summary>
    public static PlaceLocationTypeA Service { get; } = new("service");

    /// <summary>
    /// Shipping Service.
    /// </summary>
    public static PlaceLocationTypeA ShippingService { get; } = new("shipping_service");

    /// <summary>
    /// Building Materials Store.
    /// </summary>
    public static PlaceLocationTypeA BuildingMaterialsStore { get; } = new("building_materials_store");

    /// <summary>
    /// Cosmetics Store.
    /// </summary>
    public static PlaceLocationTypeA CosmeticsStore { get; } = new("cosmetics_store");

    /// <summary>
    /// Discount Supermarket.
    /// </summary>
    public static PlaceLocationTypeA DiscountSupermarket { get; } = new("discount_supermarket");

    /// <summary>
    /// Farmers Market.
    /// </summary>
    public static PlaceLocationTypeA FarmersMarket { get; } = new("farmers_market");

    /// <summary>
    /// Flea Market.
    /// </summary>
    public static PlaceLocationTypeA FleaMarket { get; } = new("flea_market");

    /// <summary>
    /// Garden Center.
    /// </summary>
    public static PlaceLocationTypeA GardenCenter { get; } = new("garden_center");

    /// <summary>
    /// General Store.
    /// </summary>
    public static PlaceLocationTypeA GeneralStore { get; } = new("general_store");

    /// <summary>
    /// Health Food Store.
    /// </summary>
    public static PlaceLocationTypeA HealthFoodStore { get; } = new("health_food_store");

    /// <summary>
    /// Hypermarket.
    /// </summary>
    public static PlaceLocationTypeA Hypermarket { get; } = new("hypermarket");

    /// <summary>
    /// Sportswear Store.
    /// </summary>
    public static PlaceLocationTypeA SportswearStore { get; } = new("sportswear_store");

    /// <summary>
    /// Tea Store.
    /// </summary>
    public static PlaceLocationTypeA TeaStore { get; } = new("tea_store");

    /// <summary>
    /// Thrift Store.
    /// </summary>
    public static PlaceLocationTypeA ThriftStore { get; } = new("thrift_store");

    /// <summary>
    /// Toy Store.
    /// </summary>
    public static PlaceLocationTypeA ToyStore { get; } = new("toy_store");

    /// <summary>
    /// Womens Clothing Store.
    /// </summary>
    public static PlaceLocationTypeA WomensClothingStore { get; } = new("womens_clothing_store");

    /// <summary>
    /// Fishing Pier.
    /// </summary>
    public static PlaceLocationTypeA FishingPier { get; } = new("fishing_pier");

    /// <summary>
    /// Indoor Golf Course.
    /// </summary>
    public static PlaceLocationTypeA IndoorGolfCourse { get; } = new("indoor_golf_course");

    /// <summary>
    /// Race Course.
    /// </summary>
    public static PlaceLocationTypeA RaceCourse { get; } = new("race_course");

    /// <summary>
    /// Sports School.
    /// </summary>
    public static PlaceLocationTypeA SportsSchool { get; } = new("sports_school");

    /// <summary>
    /// Tennis Court.
    /// </summary>
    public static PlaceLocationTypeA TennisCourt { get; } = new("tennis_court");

    /// <summary>
    /// Bike Sharing Station.
    /// </summary>
    public static PlaceLocationTypeA BikeSharingStation { get; } = new("bike_sharing_station");

    /// <summary>
    /// Bridge.
    /// </summary>
    public static PlaceLocationTypeA Bridge { get; } = new("bridge");

    /// <summary>
    /// Ferry Service.
    /// </summary>
    public static PlaceLocationTypeA FerryService { get; } = new("ferry_service");

    /// <summary>
    /// Taxi Service.
    /// </summary>
    public static PlaceLocationTypeA TaxiService { get; } = new("taxi_service");

    /// <summary>
    /// Toll Station.
    /// </summary>
    public static PlaceLocationTypeA TollStation { get; } = new("toll_station");

    /// <summary>
    /// Train Ticket Office.
    /// </summary>
    public static PlaceLocationTypeA TrainTicketOffice { get; } = new("train_ticket_office");

    /// <summary>
    /// Tram Stop.
    /// </summary>
    public static PlaceLocationTypeA TramStop { get; } = new("tram_stop");

    /// <summary>
    /// Transit Stop.
    /// </summary>
    public static PlaceLocationTypeA TransitStop { get; } = new("transit_stop");

    /// <summary>
    /// Transportation Service.
    /// </summary>
    public static PlaceLocationTypeA TransportationService { get; } = new("transportation_service");

    /// <summary>
    /// All known Google Places API values for <see cref="PlaceLocationTypeA"/>.
    /// </summary>
    public static IReadOnlyList<PlaceLocationTypeA> KnownValues { get; } =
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

    private static readonly Dictionary<string, PlaceLocationTypeA> KnownByName = BuildKnownByName();

    private static Dictionary<string, PlaceLocationTypeA> BuildKnownByName()
    {
        var map = new Dictionary<string, PlaceLocationTypeA>(StringComparer.OrdinalIgnoreCase);
        foreach (var item in KnownValues)
        {
            map[item.Value] = item;
            map[item.Value.Replace("_", string.Empty)] = item;
        }
        return map;
    }

    /// <summary>
    /// Parses a string into a <see cref="PlaceLocationTypeA"/>, matching known values (snake_case or PascalCase) or accepting custom Google type strings.
    /// </summary>
    /// <param name="value">The place type string.</param>
    /// <param name="result">The parsed place type.</param>
    /// <returns><c>true</c> if the value is non-empty; otherwise <c>false</c>.</returns>
    public static bool TryParse(string value, out PlaceLocationTypeA result)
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

        result = new PlaceLocationTypeA(trimmed);
        return true;
    }

    /// <summary>
    /// Implicitly converts a string to a <see cref="PlaceLocationTypeA"/>.
    /// </summary>
    /// <param name="value">The Google Places type string value.</param>
    public static implicit operator PlaceLocationTypeA(string value) => new(value);

    /// <summary>
    /// Implicitly converts a <see cref="PlaceLocationTypeA"/> to its string value.
    /// </summary>
    /// <param name="type">The place location type.</param>
    public static implicit operator string(PlaceLocationTypeA type) => type.Value;

    /// <summary>
    /// Determines whether two <see cref="PlaceLocationTypeA"/> values are equal.
    /// </summary>
    public static bool operator ==(PlaceLocationTypeA left, PlaceLocationTypeA right) => left.Equals(right);

    /// <summary>
    /// Determines whether two <see cref="PlaceLocationTypeA"/> values are not equal.
    /// </summary>
    public static bool operator !=(PlaceLocationTypeA left, PlaceLocationTypeA right) => !left.Equals(right);

    /// <inheritdoc />
    public bool Equals(PlaceLocationTypeA other) => StringComparer.OrdinalIgnoreCase.Equals(this.Value, other.Value);

    /// <inheritdoc />
    public override bool Equals(object obj) => obj is PlaceLocationTypeA other && this.Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(this.Value);

    /// <inheritdoc />
    public override string ToString() => this.Value;
}

internal sealed class PlaceLocationTypeAJsonConverter : JsonConverter<PlaceLocationTypeA>
{
    public override PlaceLocationTypeA Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
            return default;

        if (reader.TokenType == JsonTokenType.String)
        {
            var str = reader.GetString();
            if (string.IsNullOrWhiteSpace(str))
                return default;

            return PlaceLocationTypeA.TryParse(str, out var parsed) ? parsed : new PlaceLocationTypeA(str);
        }

        throw new JsonException($"Unexpected token {reader.TokenType} when parsing PlaceLocationTypeA.");
    }

    public override void Write(Utf8JsonWriter writer, PlaceLocationTypeA value, JsonSerializerOptions options)
    {
        if (string.IsNullOrEmpty(value.Value))
        {
            writer.WriteNullValue();
            return;
        }

        writer.WriteStringValue(value.Value);
    }
}
