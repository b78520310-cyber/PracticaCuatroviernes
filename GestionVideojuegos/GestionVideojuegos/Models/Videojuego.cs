namespace GestionVideojuegos.Models;

public class Videojuego {
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Genero { get; set; } = "";
    public string Plataforma { get; set; } = "";
    public int Anio { get; set; }
}