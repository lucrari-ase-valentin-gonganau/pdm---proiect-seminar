using SQLite;

namespace PontajApp.Models;

[Table("Angajati")]
public class Angajat
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [MaxLength(100), NotNull]
    public string Nume { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Prenume { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Departament { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Functie { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public bool EsteActiv { get; set; } = true;

    public DateTime DataAngajare { get; set; } = DateTime.Today;

    [Ignore]
    public string NumeComplet => $"{Prenume} {Nume}";
}