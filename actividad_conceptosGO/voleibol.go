package main

import "fmt"

type Voleibol struct {
	Deporte
	sets       int
	tipo       string
	mixto      bool
	entrenador string
	pais       string
}

func NewVoleibol(nombre string, jugadores int, duracion float64, cancha string) Voleibol {
	return Voleibol{
		Deporte:    NewDeporte(nombre, jugadores, "Colectivo", cancha, duracion),
		sets:       5,
		tipo:       "Sala",
		mixto:      false,
		entrenador: "Instructor shagui",
		pais:       "Colombia",
	}
}

func (v Voleibol) MostrarReglas() {
	fmt.Println("Las reglas del voley son maximo 3 toques, rotacion al sacar y no tocar la red")
}

func (v *Voleibol) CambiarTipo(nuevo string) {
	v.tipo = nuevo
	fmt.Printf("Tipo de voleibol cambiado a %s\n", v.tipo)
}

func (v Voleibol) MostrarEntrenador() string {
	return fmt.Sprintf("El entrenador es %s", v.entrenador)
}
