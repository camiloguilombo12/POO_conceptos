using System;

namespace actividad_conceptosCSharp
{
class Futbol : Deporte
{
    private int goles;
    private string entrenador;
    private bool usaVAR;
    private string liga;
    private string pais;

    public Futbol(string nombre, short jugadores, double duracion, string cancha)
        : base(nombre, jugadores, "Colectivo", cancha, duracion)
    {
        this.goles = 0;
        this.entrenador = "No se";
        this.usaVAR = true;
        this.liga = "No se de ligas";
        this.pais = "Internacional";
    }

    public void AnotarGol()
    {
        goles++;
        Console.WriteLine($"Gooooool Ya llevan anotados {goles} goles");
    }

    public override void MostrarReglas()
    {
        Console.WriteLine("En el futbol no se usan las manos son 11 jugadores y se juegan 2 tiempos de 45 minutos");
    }

    public string InfoLiga()
    {
        return $"Liga actual {liga} y hace parte del pais {pais}";
    }
}
}