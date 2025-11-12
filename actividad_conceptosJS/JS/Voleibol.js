class Voleibol extends Deporte {
	sets = 5;
	tipo = "Sala";
	mixto = false;
	entrenador = "Instructor shagui";
	pais = "Colombia";

	constructor(nombre, jugadores, duracion, cancha) {
		super(nombre, jugadores, "Colectivo", cancha, duracion);
		this.sets = 5;
		this.tipo = "Sala";
		this.mixto = false;
		this.entrenador = "Instructor shagui";
		this.pais = "Colombia";
	}

	MostrarReglas() {
		console.log("Las reglas del voley son maximo 3 toques rotacion al sacar y no tocar la red");
	}

	CambiarTipo(nuevoTipo) {
		this.tipo = nuevoTipo;
		console.log(`Tipo de voleibol cambiado a ${this.tipo}`);
	}

	MostrarEntrenador() {
		return `El entrenador es ${this.entrenador}`;
	}
}

