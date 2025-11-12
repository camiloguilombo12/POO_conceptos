class Atletismo extends Deporte {
	categoria = "Carrera";
	pais = "Colombia";
	medallas = 0;
	entrenador = "una senora";
	recordMundial = 9.58;

	constructor(nombre, duracion, cancha) {
		super(nombre, 1, "Individual", cancha, duracion);
		this.categoria = "Carrera";
		this.pais = "Colombia";
		this.medallas = 0;
		this.entrenador = "una senora";
		this.recordMundial = 9.58;
	}

	MostrarReglas() {
		console.log("Reglas del atletismo no salir del carril y no arrancar antes de tiempo");
	}

	GanarMedalla() {
		this.medallas++;
		console.log(`Se gano una medalla y ahora tiene ${this.medallas}`);
	}

	MostrarRecord() {
		return `Record mundial ${this.recordMundial} segundos`;
	}
}

