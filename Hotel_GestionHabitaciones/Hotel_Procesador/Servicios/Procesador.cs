using Hotel_Procesador.Models;

namespace Hotel_Procesador.Servicios
{
    // Aqui esta lo que el enunciado llama "procesar": VALIDAR los datos que llegan
    // y hacer los CALCULOS. Es static porque no guarda nada: entra una peticion y
    // sale una respuesta.
    public static class Procesador
    {
        public static Respuesta Procesar(Peticion p)
        {
            Respuesta r = new Respuesta();
            r.IdPeticion = p.IdPeticion;

            // De entrada suponemos que hay error; si pasa todas las validaciones
            // lo cambiamos a "Correcto" al final.
            r.Estado = "Error de validación";

            // ---------- 1. VALIDAR ----------
            // Cada if comprueba una regla. Si falla, ponemos en el mensaje el CAMPO
            // que no cumple (lo pide el enunciado) y salimos con return.

            if (p.TipoOperacion != "CALCULAR_PRECIO")
            {
                r.Mensaje = "Campo tipo_operacion: no conocemos la operación " + p.TipoOperacion;
                return r;
            }

            // Cuantas personas caben segun el tipo. Usamos switch porque son valores fijos.
            int capacidad;
            switch (p.TipoHabitacion)
            {
                case "Individual": capacidad = 1; break;
                case "Doble": capacidad = 2; break;
                case "Suite": capacidad = 2; break;
                case "Familiar": capacidad = 4; break;
                default: capacidad = 0; break;
            }

            if (capacidad == 0)
            {
                r.Mensaje = "Campo tipo_habitacion: tipo desconocido";
                return r;
            }
            if (p.FechaSalida <= p.FechaEntrada)
            {
                r.Mensaje = "Campo fecha_salida: tiene que ser posterior a la entrada";
                return r;
            }
            if (p.PrecioNoche <= 0)
            {
                r.Mensaje = "Campo precio_noche: tiene que ser mayor que 0";
                return r;
            }
            if (p.Personas < 1 || p.Personas > capacidad)
            {
                r.Mensaje = "Campo personas: en una habitación " + p.TipoHabitacion +
                            " caben de 1 a " + capacidad + " y hay " + p.Personas;
                return r;
            }

            // ---------- 2. CALCULAR ----------
            // Restar dos DateTime da un TimeSpan (un intervalo de tiempo).
            // .Days nos da cuantos dias hay entre las dos fechas = noches de hotel.
            r.Noches = (p.FechaSalida - p.FechaEntrada).Days;
            r.Total = r.Noches * p.PrecioNoche;

            r.Estado = "Correcto";
            r.Mensaje = r.Noches + " noches x " + p.PrecioNoche + " € = " + r.Total + " €";
            return r;
        }
    }
}
