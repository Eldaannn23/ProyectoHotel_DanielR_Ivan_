using Hotel_GestionHabitaciones.Models;

namespace Hotel_GestionHabitaciones.Data
{
    // REPOSITORIO GENERICO (como el del VideoClub).
    // La <T> significa que la clase sirve para CUALQUIER tipo: cuando hacemos
    // new GenericRepository<Cliente>() la T pasa a ser Cliente, y asi no tenemos
    // que escribir el mismo CRUD tres veces (habitaciones, clientes, reservas).
    // "where T : class" obliga a que T sea una clase (EF solo trabaja con clases).
    //
    // Diferencia con el VideoClub: alli el contexto se creaba una vez y se quedaba abierto.
    // Nosotros abrimos uno nuevo en cada metodo con "using". Lo hicimos asi porque con un
    // solo contexto, al guardar un objeto que EF ya estaba "siguiendo" daba error de
    // que habia dos objetos con el mismo id. Con using el contexto se cierra (Dispose)
    // al salir de las llaves y cada operacion empieza limpia.
    public class GenericRepository<T> where T : class
    {
        // SELECT de toda la tabla. Set<T>() devuelve la tabla de tipo T y ToList() ejecuta la consulta.
        public List<T> GetAll()
        {
            using (HotelContext context = new HotelContext())
            {
                return context.Set<T>().ToList();
            }
        }

        // INSERT. Add solo lo marca como "nuevo"; el INSERT de verdad se hace en SaveChanges().
        // Despues de SaveChanges, EF rellena el id autoincremental en el propio objeto.
        public void Add(T entity)
        {
            using (HotelContext context = new HotelContext())
            {
                context.Set<T>().Add(entity);
                context.SaveChanges();
            }
        }

        // UPDATE. EF busca la fila por su clave primaria y actualiza todas las columnas.
        public void Update(T entity)
        {
            using (HotelContext context = new HotelContext())
            {
                context.Set<T>().Update(entity);
                context.SaveChanges();
            }
        }

        // DELETE por clave primaria.
        public void Delete(T entity)
        {
            using (HotelContext context = new HotelContext())
            {
                context.Set<T>().Remove(entity);
                context.SaveChanges();
            }
        }
    }
}
