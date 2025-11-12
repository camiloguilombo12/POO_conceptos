package main

import "fmt"

type Atletismo struct {
	Deporte
	categoria     string
	pais          string
	medallas      int
	entrenador    string
	recordMundial float64
}

func NewAtletismo(nombre string, duracion float64, cancha string) Atletismo {
	return Atletismo{
		Deporte:       NewDeporte(nombre, 1, "Individual", cancha, duracion),
		categoria:     "Carrera",
		pais:          "Colombia",
		medallas:      0,
		entrenador:    "una señora",
		recordMundial: 9.58,
	}
}

func (a Atletismo) MostrarReglas() {
	fmt.Println("Reglas del atletismo: no salir del carril y no arrancar antes de tiempo")
}

func (a *Atletismo) GanarMedalla() {
	a.medallas++
	fmt.Printf("Se gano una medalla y ahora tiene %d\n", a.medallas)
}

func (a Atletismo) MostrarRecord() string {
	return fmt.Sprintf("Record mundial %.2f segundos", a.recordMundial)
}
