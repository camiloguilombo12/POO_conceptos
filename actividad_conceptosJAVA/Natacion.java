package actividad_conceptosJAVA;

class Natacion extends Deporte {
    private String estilo;
    private double distancia;
    private String piscina;
    private boolean indoor;
    private String entrenador;

    public Natacion(String nombre, double duracion, String cancha) {
        super(nombre, 1, "Individual", cancha, duracion);
        this.estilo = "Libre";
        this.distancia = 100;
        this.piscina = "Olímpica";
        this.indoor = true;
        this.entrenador = "un señor muy sabio";
    }

    @Override
    public void mostrarReglas() {
        System.out.println("Las reglas de natacion no tocar fondo, usar gorro y gafas");
    }

    public void cambiarEstilo(String nuevo) {
        estilo = nuevo;
        System.out.println("Nuevo estilo: " + estilo);
    }

    public String mostrarPiscina() {
        return "Piscina: " + piscina + (indoor ? " (interior)" : " (exterior)");
    }
}