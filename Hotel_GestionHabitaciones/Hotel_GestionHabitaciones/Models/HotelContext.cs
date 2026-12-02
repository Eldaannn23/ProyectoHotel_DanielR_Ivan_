using Microsoft.EntityFrameworkCore;

namespace Hotel_GestionHabitaciones.Models;

// CONTEXTO de Entity Framework: es la "puerta" a la base de datos.
// Hereda de DbContext, que es la clase de EF que sabe abrir la conexion,
// traducir nuestras consultas LINQ a SQL y guardar los cambios.
public class HotelContext : DbContext
{
    // Cada DbSet representa una tabla. Con ellas hacemos por ejemplo
    // context.Habitaciones.ToList() y EF hace un SELECT * FROM Habitaciones.
    public DbSet<Habitacion> Habitaciones { get; set; }
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Reserva> Reservas { get; set; }
    public DbSet<ClienteReserva> ClientesReservas { get; set; }

    // Aqui va la cadena de conexion: servidor, base de datos, usuario y contraseña.
    // UseMySQL viene del paquete NuGet MySql.EntityFrameworkCore.
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseMySQL("server=localhost;database=Hotel;user=root;password=1234");
    }

    // Aqui se configuran cosas que no se pueden poner con atributos en los modelos.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Clave primaria doble de la tabla intermedia: (id_cliente, id_reserva).
        // new { ... } crea un objeto anonimo con las dos propiedades que forman la clave.
        modelBuilder.Entity<ClienteReserva>().HasKey(cr => new { cr.IdCliente, cr.IdReserva });
    }
}
