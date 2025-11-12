using System;

namespace actividad_conceptosCSharp
{

class Natacion : Deporte
{
    private string estilo;
    private double distancia;
    private string piscina;
    private bool indoor;
    private string entrenador;

    public Natacion(string nombre, double duracion, string cancha)
        : base(nombre, 1, "Individual", cancha, duracion)
    {
        this.estilo = "Libre";
        this.distancia = 100;
        this.piscina = "Olimpica";
        this.indoor = true;
        this.entrenador = "Un señor muy sabio";
    }

    public override void MostrarReglas()
    {
        Console.WriteLine("Las reglas de natacion no tocar fondo usar gorro y gafas");
    }

    public void CambiarEstilo(string nuevo)
    {
        estilo = nuevo;
        Console.WriteLine($"Nuevo estilo {estilo}");
    }

    public string MostrarPiscina()
    {
        return $"Piscina {piscina} {(indoor ? "interior" : "exterior")}";
    }
}
}