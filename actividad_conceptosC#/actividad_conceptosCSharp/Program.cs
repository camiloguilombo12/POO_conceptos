using System;

namespace actividad_conceptosCSharp
{

class Program
{
    static void Main()
    {
        Futbol futbol = new Futbol("Futbol", 11, 90, "Cesped");
        Baloncesto basket = new Baloncesto("Baloncesto", 5, "Madera", 40);
        Atletismo atletismo = new Atletismo("Atletismo", 10, "Pista sintetica");
        Natacion natacion = new Natacion("Natacion", 15, "Piscina olimpica");
        Voleibol voley = new Voleibol("Voleibol", 6, 60, "Cancha de madera");

        futbol.MostrarReglas();
        futbol.AnotarGol();
        Console.WriteLine(futbol.InfoLiga());
        Console.WriteLine("--------------------------------");

        basket.MostrarReglas();
        basket.Anotar(2);
        Console.WriteLine(basket.EstadoTemporada());
        Console.WriteLine("--------------------------------");

        atletismo.MostrarReglas();
        atletismo.GanarMedalla();
        Console.WriteLine(atletismo.MostrarRecord());
        Console.WriteLine("--------------------------------");

        natacion.MostrarReglas();
        natacion.CambiarEstilo("mariposa");
        Console.WriteLine(natacion.MostrarPiscina());
        Console.WriteLine("--------------------------------");

        voley.MostrarReglas();
        voley.CambiarTipo("Playa");
        Console.WriteLine(voley.MostrarEntrenador());
        Console.WriteLine(voley.Resumen());
    }
}
}