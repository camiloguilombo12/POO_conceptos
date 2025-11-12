class Futbol extends Deporte {
	goles = 0;
	entrenador = "No se";
	usaVAR = true;
	liga = "No se de ligas";
	pais = "Internacional";

	constructor(nombre, jugadores, duracion, cancha) {
		super(nombre, jugadores, "Colectivo", cancha, duracion);
		this.goles = 0;
		this.entrenador = "No se";
		this.usaVAR = true;
		this.liga = "No se de ligas";
		this.pais = "Internacional";
	}

	AnotarGol() {
		this.goles++;
		console.log(`Gooooool Ya llevan anotados ${this.goles} goles`);
	}

	MostrarReglas() {
		console.log("En el futbol no se usan las manos son 11 jugadores y se juegan 2 tiempos de 45 minutos");
	}

	InfoLiga() {
		return `Liga actual ${this.liga} y hace parte del pais ${this.pais}`;
	}
}

