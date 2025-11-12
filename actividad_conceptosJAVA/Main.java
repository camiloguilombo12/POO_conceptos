package actividad_conceptosJAVA;

public class Main {
    public static void main(String[] args) {
        Futbol futbol = new Futbol("FUTBOL", 11, 90, "Cesped");
        Baloncesto basket = new Baloncesto("BALONCESTO", 5, 40, "Madera");
        Natacion natacion = new Natacion("NATACION ", 60, "Piscina");
        Atletismo atletismo = new Atletismo("ATLETISMO", 30, "Pista");
        Voleibol voleibol = new Voleibol("VOLEYBOL", 6, 90, "Arena");

        Deporte[] deportes = { futbol, basket, natacion, atletismo, voleibol };

        for (Deporte d : deportes) {
            System.out.println();
            System.out.println(d.getNombre() );
            d.mostrarDuracion();
            d.descripcionCancha();
            d.mostrarReglas();
            System.out.println(d.resumen());
            System.out.println("Duracion por periodo: " + d.calcularDuracionPorPeriodo(3));
        }

        System.out.println();
        System.out.println();
        futbol.anotarGol();
        basket.anotar(3);
        natacion.cambiarEstilo("Mariposa");
        atletismo.ganarMedalla();
        voleibol.cambiarTipo("Playa");
    }
}