package main

import "fmt"

type Futbol struct {
	Deporte
	goles      int
	entrenador string
	usaVAR     bool
	liga       string
	pais       string
}

func NewFutbol(nombre string, jugadores int, duracion float64, cancha string) Futbol {
	return Futbol{
		Deporte:    NewDeporte(nombre, jugadores, "Colectivo", cancha, duracion),
		goles:      0,
		entrenador: "No se",
		usaVAR:     true,
		liga:       "No se de ligas",
		pais:       "Internacional",
	}
}

func (f *Futbol) AnotarGol() {
	f.goles++
	fmt.Printf("Gooooool! Ya llevan anotados %d goles\n", f.goles)
}

func (f Futbol) MostrarReglas() {
	fmt.Println("En el futbol no se usan las manos, son 11 jugadores y se juegan 2 tiempos de 45 minutos")
}

func (f Futbol) InfoLiga() string {
	return fmt.Sprintf("Liga actual %s y hace parte del pais %s", f.liga, f.pais)
}
