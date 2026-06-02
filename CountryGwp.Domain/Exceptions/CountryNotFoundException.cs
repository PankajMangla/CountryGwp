namespace CountryGwp.Domain.Exceptions;

// Thrown when a request references a country with no data. Surfaced as a 404.
public class CountryNotFoundException : Exception
{
    public CountryNotFoundException(string country)
        : base($"No GWP data is available for country '{country}'.")
    {
        Country = country;
    }

    public string Country { get; }
}
