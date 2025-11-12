package actividad_conceptosJAVA;

class Atletismo extends Deporte {
    private String categoria;
    private String pais;
    private int medallas;
    private String entrenador;
    private double recordMundial;

    public Atletismo(String nombre, double duracion, String cancha) {
        super(nombre, 1, "Individual", cancha, duracion);
        this.categoria = "Carrera";
        this.pais = "Colombia";
        this.medallas = 0;
        this.entrenador = "una señora";
        this.recordMundial = 9.58;
    }

    @Override
    public void mostrarReglas() {
        System.out.println("Reglas del atletismo no salir del carril y no arrancar antes de tiempo.");
    }

    public void ganarMedalla() {
        medallas++;
        System.out.println("Se gano una medalla y ahora tiene: " + medallas);
    }

    public String mostrarRecord() {
        return "Record mundial: " + recordMundial + " segundos.";
    }
}