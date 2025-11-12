class Baloncesto extends Deporte {
	puntos = 0;
	entrenador = "un señor";
	faltas = 0;
	equipo = "ADSO";
	enTemporada = false;

	constructor(nombre, numeroDeJugadores, tipoDeCancha, duracionEnMinutos) {
		super(nombre, numeroDeJugadores, "Colectivo", tipoDeCancha, duracionEnMinutos);
		this.puntos = 0;
		this.entrenador = "un señor";
		this.faltas = 0;
		this.equipo = "ADSO";
		this.enTemporada = false;
	}

	Anotar(cantidad) {
		this.puntos += cantidad;
		console.log(`Se anotaron ${cantidad} puntos y en total van ${this.puntos}`);
	}

	MostrarReglas() {
		console.log("Las reglas del baloncesto son 5 jugadores por equipo, encestar el balon y no caminar con el");
	}

	EstadoTemporada() {
		return this.enTemporada ? "El equipo esta en temporada." : "Fuera de temporada.";
	}
}

