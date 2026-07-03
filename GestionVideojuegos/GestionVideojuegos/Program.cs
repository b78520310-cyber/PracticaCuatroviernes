using Spectre.Console;
using GestionVideojuegos.Models;
using GestionVideojuegos.Services;

var s = new VideojuegoService(); bool salir = false;

while (!salir) {

    Console.Clear();

    var op = AnsiConsole.Prompt(new SelectionPrompt<string>().Title("[green]===GESTIÓN DE VIDEOJUEGOS===[/]")
    .AddChoices

    ("Listar videojuegos", "Registrar videojuego", "Eliminar videojuego", "Salir"));
    switch (op) {
        case "Listar videojuegos":
            var t = new Table(); t.AddColumn("ID"); t.AddColumn("Nombre"); t.AddColumn("Género"); t.AddColumn("Plataforma"); t.AddColumn("Año");
            foreach (var j in s.ObtenerTodos()) t.AddRow(j.Id.ToString(), j.Nombre, j.Genero, j.Plataforma, j.Anio.ToString());

            AnsiConsole.Write(t); Console.ReadKey(); break;

        case "Registrar videojuego":
            s.Agregar(new Videojuego { Id = AnsiConsole.Ask<int>("ID:"), Nombre = AnsiConsole.Ask<string>("Nombre:"), Genero = AnsiConsole.Ask<string>("Género:"), Plataforma = AnsiConsole.Ask<string>("Plataforma:"), Anio = AnsiConsole.Ask<int>("Año:") });
            AnsiConsole.MarkupLine("[green]Registrado.[/]"); Console.ReadKey(); break;

        case "Eliminar videojuego":
            if (s.Eliminar(AnsiConsole.Ask<int>("ID a eliminar:"))) AnsiConsole.MarkupLine("[green]Eliminado.[/]"); else AnsiConsole.MarkupLine("[red]No encontrado.[/]");
            Console.ReadKey(); break;

        case "Salir": salir = true; break;
    }
}