using SQLite;

namespace PontajApp.Models;

[Table("Pontaje")]
public class Pontaj
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public int AngajatId { get; set; }

    public DateTime Data { get; set; } = DateTime.Today;

    public TimeSpan OraIntrare { get; set; }

    public TimeSpan OraIesire { get; set; }

    [MaxLength(200)]
    public string Observatii { get; set; } = string.Empty;

    public string TipZi { get; set; } = "Normal"; // Normal, Concediu, Medical, SarbatoareLegala

    [Ignore]
    public double OreTotal => (OraIesire - OraIntrare).TotalHours;

    [Ignore]
    public double OreSuplimentare => OreTotal > 8 ? OreTotal - 8 : 0;

    [Ignore]
    public string NumeAngajat { get; set; } = string.Empty;
}