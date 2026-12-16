using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// Predefined merchant category groups.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SpendMerchantCategory>))]
public sealed class SpendMerchantCategory : OpenStringEnum<SpendMerchantCategory>
{
    private SpendMerchantCategory(string value) : base(value)
    {
    }

    public static readonly SpendMerchantCategory Advertising = new("advertising");

    public static readonly SpendMerchantCategory Airlines = new("airlines");

    public static readonly SpendMerchantCategory AlcoholAndBars = new("alcohol-and-bars");

    public static readonly SpendMerchantCategory CarRental = new("car-rental");

    public static readonly SpendMerchantCategory Education = new("education");

    public static readonly SpendMerchantCategory Electronics = new("electronics");

    public static readonly SpendMerchantCategory FuelAndGas = new("fuel-and-gas");

    public static readonly SpendMerchantCategory Gambling = new("gambling");

    public static readonly SpendMerchantCategory Groceries = new("groceries");

    public static readonly SpendMerchantCategory GroundTransportation = new("ground-transportation");

    public static readonly SpendMerchantCategory HardwareAndHome = new("hardware-and-home");

    public static readonly SpendMerchantCategory Healthcare = new("healthcare");

    public static readonly SpendMerchantCategory LiveEntertainment = new("live-entertainment");

    public static readonly SpendMerchantCategory Lodging = new("lodging");

    public static readonly SpendMerchantCategory Movies = new("movies");

    public static readonly SpendMerchantCategory OfficeSupplies = new("office-supplies");

    public static readonly SpendMerchantCategory Parking = new("parking");

    public static readonly SpendMerchantCategory PersonalCare = new("personal-care");

    public static readonly SpendMerchantCategory ProfessionalServices = new("professional-services");

    public static readonly SpendMerchantCategory RestaurantsAndDining = new("restaurants-and-dining");

    public static readonly SpendMerchantCategory RetailGeneral = new("retail-general");

    public static readonly SpendMerchantCategory RideshareAndTaxis = new("rideshare-and-taxis");

    public static readonly SpendMerchantCategory SoftwareAndSaas = new("software-and-saas");

    public static readonly SpendMerchantCategory SportsAndRecreation = new("sports-and-recreation");

    public static readonly SpendMerchantCategory Subscriptions = new("subscriptions");

    public static readonly SpendMerchantCategory TravelAgencies = new("travel-agencies");

    public TResult Match<TResult>(Func<TResult> onAdvertising,
        Func<TResult> onAirlines,
        Func<TResult> onAlcoholAndBars,
        Func<TResult> onCarRental,
        Func<TResult> onEducation,
        Func<TResult> onElectronics,
        Func<TResult> onFuelAndGas,
        Func<TResult> onGambling,
        Func<TResult> onGroceries,
        Func<TResult> onGroundTransportation,
        Func<TResult> onHardwareAndHome,
        Func<TResult> onHealthcare,
        Func<TResult> onLiveEntertainment,
        Func<TResult> onLodging,
        Func<TResult> onMovies,
        Func<TResult> onOfficeSupplies,
        Func<TResult> onParking,
        Func<TResult> onPersonalCare,
        Func<TResult> onProfessionalServices,
        Func<TResult> onRestaurantsAndDining,
        Func<TResult> onRetailGeneral,
        Func<TResult> onRideshareAndTaxis,
        Func<TResult> onSoftwareAndSaas,
        Func<TResult> onSportsAndRecreation,
        Func<TResult> onSubscriptions,
        Func<TResult> onTravelAgencies,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Advertising => onAdvertising(),
            _ when this == Airlines => onAirlines(),
            _ when this == AlcoholAndBars => onAlcoholAndBars(),
            _ when this == CarRental => onCarRental(),
            _ when this == Education => onEducation(),
            _ when this == Electronics => onElectronics(),
            _ when this == FuelAndGas => onFuelAndGas(),
            _ when this == Gambling => onGambling(),
            _ when this == Groceries => onGroceries(),
            _ when this == GroundTransportation => onGroundTransportation(),
            _ when this == HardwareAndHome => onHardwareAndHome(),
            _ when this == Healthcare => onHealthcare(),
            _ when this == LiveEntertainment => onLiveEntertainment(),
            _ when this == Lodging => onLodging(),
            _ when this == Movies => onMovies(),
            _ when this == OfficeSupplies => onOfficeSupplies(),
            _ when this == Parking => onParking(),
            _ when this == PersonalCare => onPersonalCare(),
            _ when this == ProfessionalServices => onProfessionalServices(),
            _ when this == RestaurantsAndDining => onRestaurantsAndDining(),
            _ when this == RetailGeneral => onRetailGeneral(),
            _ when this == RideshareAndTaxis => onRideshareAndTaxis(),
            _ when this == SoftwareAndSaas => onSoftwareAndSaas(),
            _ when this == SportsAndRecreation => onSportsAndRecreation(),
            _ when this == Subscriptions => onSubscriptions(),
            _ when this == TravelAgencies => onTravelAgencies(),
            _ => otherwise(Value)
        };

    public void Match(Action onAdvertising,
        Action onAirlines,
        Action onAlcoholAndBars,
        Action onCarRental,
        Action onEducation,
        Action onElectronics,
        Action onFuelAndGas,
        Action onGambling,
        Action onGroceries,
        Action onGroundTransportation,
        Action onHardwareAndHome,
        Action onHealthcare,
        Action onLiveEntertainment,
        Action onLodging,
        Action onMovies,
        Action onOfficeSupplies,
        Action onParking,
        Action onPersonalCare,
        Action onProfessionalServices,
        Action onRestaurantsAndDining,
        Action onRetailGeneral,
        Action onRideshareAndTaxis,
        Action onSoftwareAndSaas,
        Action onSportsAndRecreation,
        Action onSubscriptions,
        Action onTravelAgencies,
        Action<string> otherwise)
    {
        if (this == Advertising) onAdvertising();
        else if (this == Airlines) onAirlines();
        else if (this == AlcoholAndBars) onAlcoholAndBars();
        else if (this == CarRental) onCarRental();
        else if (this == Education) onEducation();
        else if (this == Electronics) onElectronics();
        else if (this == FuelAndGas) onFuelAndGas();
        else if (this == Gambling) onGambling();
        else if (this == Groceries) onGroceries();
        else if (this == GroundTransportation) onGroundTransportation();
        else if (this == HardwareAndHome) onHardwareAndHome();
        else if (this == Healthcare) onHealthcare();
        else if (this == LiveEntertainment) onLiveEntertainment();
        else if (this == Lodging) onLodging();
        else if (this == Movies) onMovies();
        else if (this == OfficeSupplies) onOfficeSupplies();
        else if (this == Parking) onParking();
        else if (this == PersonalCare) onPersonalCare();
        else if (this == ProfessionalServices) onProfessionalServices();
        else if (this == RestaurantsAndDining) onRestaurantsAndDining();
        else if (this == RetailGeneral) onRetailGeneral();
        else if (this == RideshareAndTaxis) onRideshareAndTaxis();
        else if (this == SoftwareAndSaas) onSoftwareAndSaas();
        else if (this == SportsAndRecreation) onSportsAndRecreation();
        else if (this == Subscriptions) onSubscriptions();
        else if (this == TravelAgencies) onTravelAgencies();
        else otherwise(Value);
    }
}
