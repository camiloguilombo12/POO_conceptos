using System;

namespace actividad_conceptosCSharp
{

class Voleibol : Deporte
{
    private int sets;
    private string tipo;
    private bool mixto;
    private string entrenador;
    private string pais;

    public Voleibol(string nombre, short jugadores, double duracion, string cancha)
        : base(nombre, jugadores, "Colectivo", cancha, duracion)
    {
        this.sets = 5;
        this.tipo = "Sala";
        this.mixto = false;
        this.entrenador = "Instructor shagui";
        this.pais = "Colombia";
    }

    public override void MostrarReglas()
    {
        Console.WriteLine("Las reglas del voley son maximo 3 toques rotacion al sacar y no tocar la red");
    }

    public void CambiarTipo(string nuevoTipo)
    {
        tipo = nuevoTipo;
        Console.WriteLine($"Tipo de voleibol cambiado a {tipo}");
    }

    public string MostrarEntrenador()
    {
        return $"El entrenador es {entrenador}";
    }
}
}