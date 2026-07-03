using GestionVideojuegos.Models;

namespace GestionVideojuegos.Services;

public class VideojuegoService
{

    private List<Videojuego> videojuegos = new()
    { new() {

    Id = 1, Nombre = "Super Mario", Genero = "Adventure", Plataforma = "Nintendo", Anio = 1985 },

    new()
    { Id = 2, Nombre = "GTA V", Genero = "Acción", Plataforma = "PC", Anio = 2013 }

    };

    public List<Videojuego> ObtenerTodos() => videojuegos;

    public void Agregar(Videojuego v) => videojuegos.Add(v);

    public bool Eliminar(int id) { var v = videojuegos.FirstOrDefault(x => x.Id == id); if (v == null) return false; videojuegos.Remove(v); return true; }
}