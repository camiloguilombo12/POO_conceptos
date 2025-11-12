package actividad_conceptosJAVA;

abstract class Deporte { 
    private int numeroJugadores;
    private double duracionMinutos;
    private String tipoDeporte;
    private boolean esColectivo;
    private char categoria;

    public String nombre;
    public int puntuacionMaxima;
    public boolean torneoActivo;
    public double tiempoRecord;

    protected  char division;
    protected String tipoCancha;
    protected int cantidadEquipos;
    protected boolean usaPelota;
    protected char grupo; 

    public Deporte(String nombre, int numeroJugadores, String tipoDeporte, String tipoCancha, double duracionMinutos) {
        this.nombre = nombre;
        this.numeroJugadores = numeroJugadores;
        this.tipoDeporte = tipoDeporte;
        this.tipoCancha = tipoCancha;
        this.duracionMinutos = duracionMinutos;
    }

    public String getNombre() { return nombre; }
    public void setNombre(String nombre) { this.nombre = nombre; }

    public int getNumeroJugadores() { return numeroJugadores; }
    public void setNumeroJugadores(int numeroJugadores) { this.numeroJugadores = numeroJugadores; }

    public String getTipoDeporte() { return tipoDeporte; }
    public void setTipoDeporte(String tipoDeporte) { this.tipoDeporte = tipoDeporte; }

    public String getTipoCancha() { return tipoCancha; }
    public void setTipoCancha(String tipoCancha) { this.tipoCancha = tipoCancha; }

    public double getDuracionMinutos() { return duracionMinutos; }
    public void setDuracionMinutos(double duracionMinutos) { this.duracionMinutos = duracionMinutos; }



    public void mostrarDuracion() {
        System.out.println("La duracion del deporte " + nombre + " es de " + duracionMinutos + " minutos.");
    }

    public void descripcionCancha() {
        System.out.println("El " + nombre + " se practica en una cancha de tipo " + tipoCancha + ".");
    }

    public String resumen() {
        return nombre + " es un deporte de tipo " + tipoDeporte + " con " + numeroJugadores + " jugadores.";
    }

    public void cambiarDuracion(double nuevaDuracion) {
        duracionMinutos = nuevaDuracion;
        System.out.println("Nueva duración establecida: " + nuevaDuracion + " minutos.");
    }

    public double calcularDuracionPorPeriodo(int periodos) {
        return duracionMinutos / periodos;
    }

    public abstract void mostrarReglas();
}
