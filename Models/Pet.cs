namespace PetApi.Models;

public class Pet
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string Especie { get; set; } = string.Empty;

    public int Idade { get; set; }

    public string Dono { get; set; } = string.Empty;
}