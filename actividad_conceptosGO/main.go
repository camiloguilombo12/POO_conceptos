package main

import "fmt"

func main() {
	futbol := NewFutbol("Futbol", 11, 90, "Cesped")
	basket := NewBaloncesto("Baloncesto", 5, "Madera", 40)
	atletismo := NewAtletismo("Atletismo", 10, "Pista sintetica")
	natacion := NewNatacion("Natacion", 15, "Piscina olimpica")
	voley := NewVoleibol("Voleibol", 6, 60, "Cancha de madera")

	futbol.MostrarReglas()
	futbol.AnotarGol()
	fmt.Println(futbol.InfoLiga())
	fmt.Println("--------------------------------")

	basket.MostrarReglas()
	basket.Anotar(2)
	fmt.Println(basket.EstadoTemporada())
	fmt.Println("--------------------------------")

	atletismo.MostrarReglas()
	atletismo.GanarMedalla()
	fmt.Println(atletismo.MostrarRecord())
	fmt.Println("--------------------------------")

	natacion.MostrarReglas()
	natacion.CambiarEstilo("mariposa")
	fmt.Println(natacion.MostrarPiscina())
	fmt.Println("--------------------------------")

	voley.MostrarReglas()
	voley.CambiarTipo("Playa")
	fmt.Println(voley.MostrarEntrenador())
	fmt.Println(voley.Resumen())
}
