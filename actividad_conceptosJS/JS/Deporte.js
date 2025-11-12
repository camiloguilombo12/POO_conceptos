class Deporte {
    numeroJugadores = 11;         
    duracionMinutos = 90.0;       
    tipoDeporte = "Fútbol";       
    esColectivo = true;           
    categoria = 'A';             

    nombre = "Fútbol";             
    puntuacionMaxima = 10;         
    torneoActivo = false;          
    tiempoRecord = 9.58;           

    division = 'B';               
    tipoCancha = "Césped";        
    cantidadEquipos = 2;         
    usaPelota = true;             
    grupo = 'C';                 

    constructor(nombre, numeroDeJugadores, tipoDeDeporte, tipoDeCancha, duracionEnMinutos) {
        this.nombre = nombre;
        this.numeroJugadores = numeroDeJugadores;
        this.tipoDeporte = tipoDeDeporte;
        this.tipoCancha = tipoDeCancha;
        this.duracionMinutos = duracionEnMinutos;
    }

    get Nombre() {
        return this.nombre;
    }
    set Nombre(value) {
        this.nombre = value;
    }

    get NumeroDeJugadores() {
        return this.numeroJugadores;
    }
    set NumeroDeJugadores(value) {
        this.numeroJugadores = value;
    }

    get TipoDeDeporte() {
        return this.tipoDeporte;
    }
    set TipoDeDeporte(value) {
        this.tipoDeporte = value;
    }

    get TipoDeCancha() {
        return this.tipoCancha;
    }
    set TipoDeCancha(value) {
        this.tipoCancha = value;
    }

    get DuracionEnMinutos() {
        return this.duracionMinutos;
    }
    set DuracionEnMinutos(value) {
        this.duracionMinutos = value;
    }

    MostrarDuracion() {
        console.log(`La duracion de ${this.nombre} es de ${this.duracionMinutos} minutos`);
    }

    DescripcionCancha() {
        console.log(`${this.nombre} se practica en una cancha de tipo ${this.tipoCancha}`);
    }

    Resumen() {
        return `${this.nombre} es un deporte de tipo ${this.tipoDeporte} con ${this.numeroJugadores} jugadores`;
    }

    CambiarDuracion(nuevaDuracion) {
        this.duracionMinutos = nuevaDuracion;
        console.log(`La nueva duracion asignada es de ${nuevaDuracion} minutos`);
    }

    MostrarReglas() {}
}