using System;

namespace actividad_conceptosCSharp
{
class Baloncesto : Deporte
{
    private int puntos;
    private string entrenador;
    private int faltas;
    private string equipo;
    private bool enTemporada;

    public Baloncesto(string nombre, short numeroDeJugadores, string tipoDeCancha, double duracionEnMinutos)
        : base(nombre, numeroDeJugadores, "Colectivo", tipoDeCancha, duracionEnMinutos)
    {
        this.puntos = 0;
        this.entrenador = "un señor";
        this.faltas = 0;
        this.equipo = "ADSO";
        this.enTemporada = false;
    }

    public void Anotar(int cantidad)
    {
        puntos += cantidad;
        Console.WriteLine($"Se anotaron {cantidad} puntos y en total van {puntos}");
    }

    public override void MostrarReglas()
    {
        Console.WriteLine("Las reglas del baloncesto son 5 jugadores por equipo, encestar el balon y no caminar con el");
    }

    public string EstadoTemporada()
    {
        return enTemporada ? "El equipo esta en temporada." : "Fuera de temporada.";
    }
}
    }