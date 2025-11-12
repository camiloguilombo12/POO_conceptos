package main

import "fmt"

type Baloncesto struct {
	Deporte
	puntos      int
	entrenador  string
	faltas      int
	equipo      string
	enTemporada bool
}

func NewBaloncesto(nombre string, jugadores int, cancha string, duracion float64) Baloncesto {
	return Baloncesto{
		Deporte:     NewDeporte(nombre, jugadores, "Colectivo", cancha, duracion),
		puntos:      0,
		entrenador:  "un señor",
		faltas:      0,
		equipo:      "ADSO",
		enTemporada: false,
	}
}

func (b *Baloncesto) Anotar(cantidad int) {
	b.puntos += cantidad
	fmt.Printf("Se anotaron %d puntos y en total van %d\n", cantidad, b.puntos)
}

func (b Baloncesto) MostrarReglas() {
	fmt.Println("Las reglas del baloncesto son 5 jugadores por equipo, encestar el balon y no caminar con el")
}

func (b Baloncesto) EstadoTemporada() string {
	if b.enTemporada {
		return "El equipo esta en temporada."
	}
	return "Fuera de temporada."
}
