namespace CountryGwp.Domain.Models;

// One row from the data source: a country/LOB/year GWP figure.
public record GwpRecord(string Country, string Lob, int Year, double Gwp);
