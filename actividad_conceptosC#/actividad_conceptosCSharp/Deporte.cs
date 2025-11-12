using System;

namespace actividad_conceptosCSharp
{
    public abstract class Deporte
    {
        private short numeroJugadores;
        private double duracionMinutos;
        private string tipoDeporte;
        private bool esColectivo;
        private char categoria;

        public string nombre;
        public int puntuacionMaxima;
        public bool torneoActivo;
        public double tiempoRecord;

        protected char division;
        protected string tipoCancha;
        protected int cantidadEquipos;
        protected bool usaPelota;
        protected char grupo;

        public Deporte(string nombre, short numeroDeJugadores, string tipoDeDeporte, string tipoDeCancha, double duracionEnMinutos)
        {
            this.nombre = nombre;
            this.numeroJugadores = numeroDeJugadores;
            this.tipoDeporte = tipoDeDeporte;
            this.tipoCancha = tipoDeCancha;
            this.duracionMinutos = duracionEnMinutos;
        }

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        public short NumeroDeJugadores
        {
            get { return numeroJugadores; }
            set { numeroJugadores = value; }
        }

        public string TipoDeDeporte
        {
            get { return tipoDeporte; }
            set { tipoDeporte = value; }
        }

        public string TipoDeCancha
        {
            get { return tipoCancha; }
            set { tipoCancha = value; }
        }

        public double DuracionEnMinutos
        {
            get { return duracionMinutos; }
            set { duracionMinutos = value; }
        }

        public void MostrarDuracion()
        {
            Console.WriteLine($"La duracion de {nombre} es de {duracionMinutos} minutos");
        }

        public void DescripcionCancha()
        {
            Console.WriteLine($"{nombre} se practica en una cancha de tipo {tipoCancha}");
        }

        public string Resumen()
        {
            return $"{nombre} es un deporte de tipo {tipoDeporte} con {numeroJugadores} jugadores";
        }

        public void CambiarDuracion(double nuevaDuracion)
        {
            duracionMinutos = nuevaDuracion;
            Console.WriteLine($"La nueva duracion asignada es de {nuevaDuracion} minutos");
        }

        public abstract void MostrarReglas();
    }
}