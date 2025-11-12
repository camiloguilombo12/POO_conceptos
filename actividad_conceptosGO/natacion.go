package main

import "fmt"

type Natacion struct {
	Deporte
	estilo     string
	distancia  float64
	piscina    string
	indoor     bool
	entrenador string
}

func NewNatacion(nombre string, duracion float64, cancha string) Natacion {
	return Natacion{
		Deporte:    NewDeporte(nombre, 1, "Individual", cancha, duracion),
		estilo:     "Libre",
		distancia:  100,
		piscina:    "Olimpica",
		indoor:     true,
		entrenador: "un señor muy sabio",
	}
}

func (n Natacion) MostrarReglas() {
	fmt.Println("Las reglas de natacion: no tocar fondo, usar gorro y gafas")
}

func (n *Natacion) CambiarEstilo(nuevo string) {
	n.estilo = nuevo
	fmt.Printf("Nuevo estilo: %s\n", n.estilo)
}

func (n Natacion) MostrarPiscina() string {
	if n.indoor {
		return fmt.Sprintf("Piscina %s interior", n.piscina)
	}
	return fmt.Sprintf("Piscina %s exterior", n.piscina)
}
