package actividad_conceptosJAVA;

class Voleibol extends Deporte {
    private int sets;
    private String tipo;
    private boolean mixto;
    private String entrenador;
    private String pais;

    public Voleibol(String nombre, int jugadores, double duracion, String cancha) {
        super(nombre, jugadores, "Colectivo", cancha, duracion);
        this.sets = 5;
        this.tipo = "Sala";
        this.mixto = false;
        this.entrenador = "instructor shagui";
        this.pais = "Colombia";
    }

    @Override
    public void mostrarReglas() {
        System.out.println("las reglas del voley son máximo 3 toques, rotación al sacar, no tocar la red");
    }

    public void cambiarTipo(String nuevoTipo) {
        tipo = nuevoTipo;
        System.out.println("Tipo de voleibol cambiado a: " + tipo);
    }

    public String mostrarEntrenador() {
        return "El entrenador es: " + entrenador;
    }
}
