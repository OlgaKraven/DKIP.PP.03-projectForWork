namespace ReviewSamples.Modules.Variants;

public enum BikeType
{
    Standard,
    Mountain,
    Electric
}

public record Bike(string Name, BikeType Type);

public record Rental(Bike Bike, DateTime Start, DateTime End);

public class Variant19_BikeRentalFixed
{
    private const decimal StandardRate = 150m;
    private const decimal MountainRate = 200m;
    private const decimal ElectricRate = 300m;

    public decimal CalculateReturnPrice(Rental rental, DateTime returnTime)
    {
        Validate(rental, returnTime);

        double hours = (returnTime - rental.Start).TotalHours;

        decimal rate = rental.Bike.Type switch
        {
            BikeType.Mountain => MountainRate,
            BikeType.Electric => ElectricRate,
            _ => StandardRate
        };

        return (decimal)hours * rate;
    }

    private static void Validate(Rental rental, DateTime returnTime)
    {
        if (rental == null)
            throw new ArgumentNullException(nameof(rental));

        if (rental.Bike == null)
            throw new ArgumentException("ƒанные о велосипеде отсутствуют.", nameof(rental.Bike));

        if (returnTime < rental.Start)
            throw new ArgumentException("¬рем€ возврата не может быть раньше времени аренды.");
    }
}