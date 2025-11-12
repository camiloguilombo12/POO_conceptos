package actividad_conceptosJAVA;

class Futbol extends Deporte {
    private int goles;
    private String entrenador;
    private boolean usaVAR;
    private String liga;
    private String pais;

    public Futbol(String nombre, int jugadores, double duracion, String cancha) {
        super(nombre, jugadores, "Colectivo", cancha, duracion);
        this.goles = 0;
        this.entrenador = "no se";
        this.usaVAR = true;
        this.liga = "no se de ligas";
        this.pais = "Internacional";
    }

    public void anotarGol() {
        goles++;
        System.out.println("Goooooolll, ya llevan anotados " + goles);
    }

    @Override
    public void mostrarReglas() {
        System.out.println("para el futbol no usamos las manos son 11 jugadores, 2 tiempos de 45 minutos.");
    }

    public String infoLiga() { return "Liga actual: " + liga + "y hace parte de pais" + pais ; }
}