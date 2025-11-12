class Natacion extends Deporte {
	estilo = "Libre";
	distancia = 100;
	piscina = "Olimpica";
	indoor = true;
	entrenador = "Un señor muy sabio";

	constructor(nombre, duracion, cancha) {
		super(nombre, 1, "Individual", cancha, duracion);
		this.estilo = "Libre";
		this.distancia = 100;
		this.piscina = "Olimpica";
		this.indoor = true;
		this.entrenador = "Un señor muy sabio";
	}

	MostrarReglas() {
		console.log("Las reglas de natacion no tocar fondo usar gorro y gafas");
	}

	CambiarEstilo(nuevo) {
		this.estilo = nuevo;
		console.log(`Nuevo estilo ${this.estilo}`);
	}

	MostrarPiscina() {
		return `Piscina ${this.piscina} ${this.indoor ? "interior" : "exterior"}`;
	}
}

