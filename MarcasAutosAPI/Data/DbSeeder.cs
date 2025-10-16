using MarcasAutosAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace MarcasAutosAPI.Data
{
    /// <summary>
    /// Clase responsable de inicializar la base de datos con datos de prueba
    /// </summary>
    public static class DbSeeder
    {
        /// <summary>
        /// Inicializa la base de datos con datos semilla
        /// </summary>
        /// <param name="context">Contexto de base de datos</param>
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            try
            {
                // Asegurar que la base de datos está creada
                await context.Database.MigrateAsync();

                // Verificar si ya existen datos
                if (await context.MarcasAutos.AnyAsync())
                {
                    Console.WriteLine("La base de datos ya contiene datos. No se ejecutará el seed.");
                    return;
                }

                // Datos semilla para MarcasAutos
                var marcasAutos = new List<MarcaAuto>
                {
                    new MarcaAuto
                    {
                        Nombre = "Toyota",
                        PaisOrigen = "Japón",
                        AnioFundacion = 1937,
                        Activa = true,
                        FechaCreacion = DateTime.UtcNow
                    },
                    new MarcaAuto
                    {
                        Nombre = "Ford",
                        PaisOrigen = "Estados Unidos",
                        AnioFundacion = 1903,
                        Activa = true,
                        FechaCreacion = DateTime.UtcNow
                    },
                    new MarcaAuto
                    {
                        Nombre = "Volkswagen",
                        PaisOrigen = "Alemania",
                        AnioFundacion = 1937,
                        Activa = true,
                        FechaCreacion = DateTime.UtcNow
                    },
                    new MarcaAuto
                    {
                        Nombre = "Honda",
                        PaisOrigen = "Japón",
                        AnioFundacion = 1948,
                        Activa = true,
                        FechaCreacion = DateTime.UtcNow
                    },
                    new MarcaAuto
                    {
                        Nombre = "Chevrolet",
                        PaisOrigen = "Estados Unidos",
                        AnioFundacion = 1911,
                        Activa = true,
                        FechaCreacion = DateTime.UtcNow
                    }
                };

                // Agregar los datos a la base de datos
                await context.MarcasAutos.AddRangeAsync(marcasAutos);
                await context.SaveChangesAsync();

                Console.WriteLine($"Se han insertado {marcasAutos.Count} marcas de autos exitosamente.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al ejecutar el seed de datos: {ex.Message}");
                throw;
            }
        }
    }
}