package main

import "fmt"

type Deporte struct {
	nombre          string
	numeroJugadores int
	tipoDeporte     string
	tipoCancha      string
	duracionMinutos float64
}

func NewDeporte(nombre string, numeroJugadores int, tipoDeporte, tipoCancha string, duracionMinutos float64) Deporte {
	return Deporte{
		nombre:          nombre,
		numeroJugadores: numeroJugadores,
		tipoDeporte:     tipoDeporte,
		tipoCancha:      tipoCancha,
		duracionMinutos: duracionMinutos,
	}
}

func (d Deporte) MostrarDuracion() {
	fmt.Printf("La duracion de %s es de %.2f minutos\n", d.nombre, d.duracionMinutos)
}

func (d Deporte) DescripcionCancha() {
	fmt.Printf("%s se practica en una cancha de tipo %s\n", d.nombre, d.tipoCancha)
}

func (d Deporte) Resumen() string {
	return fmt.Sprintf("%s es un deporte de tipo %s con %d jugadores", d.nombre, d.tipoDeporte, d.numeroJugadores)
}

func (d *Deporte) CambiarDuracion(nuevaDuracion float64) {
	d.duracionMinutos = nuevaDuracion
	fmt.Printf("La nueva duracion asignada es de %.2f minutos\n", nuevaDuracion)
}

type Deportista interface {
	MostrarReglas()
}
