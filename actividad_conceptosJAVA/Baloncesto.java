package actividad_conceptosJAVA;

class Baloncesto extends Deporte {
    private int puntos;
    private String entrenador;
    private int faltas;
    private String equipo;
    private boolean enTemporada;

    public Baloncesto(String nombre, int jugadores, double duracion, String cancha) {
        super(nombre, jugadores, "Colectivo", cancha, duracion);
        this.puntos = 0;
        this.faltas = 0;
        this.entrenador = "No  se sabe";
        this.equipo = "lo terneritos";
        this.enTemporada = true;
    }

    public void anotar(int cantidad) {
        puntos += cantidad;
        System.out.println("Se anotaron " + cantidad + " puntos y en Total van: " + puntos);
    }

    @Override
    public void mostrarReglas() {
        System.out.println("las reglas del baloncesto son 5 jugadores por equipo, encestar el balon y no caminar con el");
    }

    public String estadoTemporada() {
        return enTemporada ? "El equipo esta en temporada." : "Fuera de temporada.";
    }
}
