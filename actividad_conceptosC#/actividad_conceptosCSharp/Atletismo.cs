using System;

namespace actividad_conceptosCSharp
{

    class Atletismo : Deporte
    {
        private string categoria;
        private string pais;
        private int medallas;
        private string entrenador;
        private double recordMundial;

        public Atletismo(string nombre, double duracion, string cancha)
            : base(nombre, 1, "Individual", cancha, duracion)
        {
            this.categoria = "Carrera";
            this.pais = "Colombia";
            this.medallas = 0;
            this.entrenador = "una senora";
            this.recordMundial = 9.58;
        }

        public override void MostrarReglas()
        {
            Console.WriteLine("Reglas del atletismo no salir del carril y no arrancar antes de tiempo");
        }

        public void GanarMedalla()
        {
            medallas++;
            Console.WriteLine($"Se gano una medalla y ahora tiene {medallas}");
        }

        public string MostrarRecord()
        {
            return $"Record mundial {recordMundial} segundos";
        }
    }

}