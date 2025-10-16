using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using MarcasAutosAPI.Controllers;
using MarcasAutosAPI.Data;
using MarcasAutosAPI.Models;
using Xunit;

namespace MarcasAutosAPI.Tests.Controllers
{
    /// <summary>
    /// Pruebas unitarias para el controlador MarcasAutosController
    /// </summary>
    public class MarcasAutosControllerTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly MarcasAutosController _controller;
        private readonly Mock<ILogger<MarcasAutosController>> _mockLogger;

        public MarcasAutosControllerTests()
        {
            // Configurar base de datos en memoria para las pruebas
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
            _mockLogger = new Mock<ILogger<MarcasAutosController>>();
            _controller = new MarcasAutosController(_context, _mockLogger.Object);

            // Inicializar datos de prueba
            SeedTestData();
        }

        /// <summary>
        /// Inicializa la base de datos con datos de prueba
        /// </summary>
        private void SeedTestData()
        {
            var marcas = new List<MarcaAuto>
            {
                new MarcaAuto
                {
                    Id = 1,
                    Nombre = "Toyota",
                    PaisOrigen = "Japón",
                    AnioFundacion = 1937,
                    Activa = true,
                    FechaCreacion = DateTime.UtcNow
                },
                new MarcaAuto
                {
                    Id = 2,
                    Nombre = "Ford",
                    PaisOrigen = "Estados Unidos",
                    AnioFundacion = 1903,
                    Activa = true,
                    FechaCreacion = DateTime.UtcNow
                },
                new MarcaAuto
                {
                    Id = 3,
                    Nombre = "Volkswagen",
                    PaisOrigen = "Alemania",
                    AnioFundacion = 1937,
                    Activa = true,
                    FechaCreacion = DateTime.UtcNow
                }
            };

            _context.MarcasAutos.AddRange(marcas);
            _context.SaveChanges();
        }

        /// <summary>
        /// Prueba que GetMarcasAutos retorna todas las marcas correctamente
        /// </summary>
        [Fact]
        public async Task GetMarcasAutos_ReturnsOkResult_WithListOfMarcas()
        {
            // Act
            var result = await _controller.GetMarcasAutos();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var marcas = Assert.IsAssignableFrom<IEnumerable<MarcaAuto>>(okResult.Value);
            Assert.Equal(3, marcas.Count());
        }

        /// <summary>
        /// Prueba que GetMarcasAutos retorna las marcas en orden alfabético
        /// </summary>
        [Fact]
        public async Task GetMarcasAutos_ReturnsMarcasInAlphabeticalOrder()
        {
            // Act
            var result = await _controller.GetMarcasAutos();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var marcas = Assert.IsAssignableFrom<IEnumerable<MarcaAuto>>(okResult.Value).ToList();

            Assert.Equal("Ford", marcas[0].Nombre);
            Assert.Equal("Toyota", marcas[1].Nombre);
            Assert.Equal("Volkswagen", marcas[2].Nombre);
        }

        /// <summary>
        /// Prueba que GetMarcasAutos retorna datos con las propiedades correctas
        /// </summary>
        [Fact]
        public async Task GetMarcasAutos_ReturnsCorrectData()
        {
            // Act
            var result = await _controller.GetMarcasAutos();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var marcas = Assert.IsAssignableFrom<IEnumerable<MarcaAuto>>(okResult.Value).ToList();

            var toyota = marcas.FirstOrDefault(m => m.Nombre == "Toyota");
            Assert.NotNull(toyota);
            Assert.Equal("Japón", toyota.PaisOrigen);
            Assert.Equal(1937, toyota.AnioFundacion);
            Assert.True(toyota.Activa);
        }

        /// <summary>
        /// Prueba que GetMarcaAuto retorna una marca específica por ID
        /// </summary>
        [Fact]
        public async Task GetMarcaAuto_WithValidId_ReturnsOkResult()
        {
            // Arrange
            int validId = 1;

            // Act
            var result = await _controller.GetMarcaAuto(validId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var marca = Assert.IsType<MarcaAuto>(okResult.Value);
            Assert.Equal(validId, marca.Id);
            Assert.Equal("Toyota", marca.Nombre);
        }

        /// <summary>
        /// Prueba que GetMarcaAuto retorna NotFound con ID inválido
        /// </summary>
        [Fact]
        public async Task GetMarcaAuto_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            int invalidId = 999;

            // Act
            var result = await _controller.GetMarcaAuto(invalidId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        /// <summary>
        /// Prueba que GetMarcasAutosCount retorna el conteo correcto
        /// </summary>
        [Fact]
        public async Task GetMarcasAutosCount_ReturnsCorrectCount()
        {
            // Act
            var result = await _controller.GetMarcasAutosCount();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var count = Assert.IsType<int>(okResult.Value);
            Assert.Equal(3, count);
        }

        /// <summary>
        /// Prueba que GetMarcasAutos funciona con base de datos vacía
        /// </summary>
        [Fact]
        public async Task GetMarcasAutos_WithEmptyDatabase_ReturnsEmptyList()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var emptyContext = new ApplicationDbContext(options);
            var controller = new MarcasAutosController(emptyContext, _mockLogger.Object);

            // Act
            var result = await controller.GetMarcasAutos();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var marcas = Assert.IsAssignableFrom<IEnumerable<MarcaAuto>>(okResult.Value);
            Assert.Empty(marcas);
        }

        /// <summary>
        /// Prueba que el constructor lanza excepción con parámetros nulos
        /// </summary>
        [Fact]
        public void Constructor_WithNullContext_ThrowsArgumentNullException()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() =>
                new MarcasAutosController(null!, _mockLogger.Object));
        }

        /// <summary>
        /// Prueba que el constructor lanza excepción con logger nulo
        /// </summary>
        [Fact]
        public void Constructor_WithNullLogger_ThrowsArgumentNullException()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() =>
                new MarcasAutosController(_context, null!));
        }

        /// <summary>
        /// Prueba que verifica que todas las marcas tienen IDs únicos
        /// </summary>
        [Fact]
        public async Task GetMarcasAutos_AllMarcasHaveUniqueIds()
        {
            // Act
            var result = await _controller.GetMarcasAutos();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var marcas = Assert.IsAssignableFrom<IEnumerable<MarcaAuto>>(okResult.Value).ToList();

            var uniqueIds = marcas.Select(m => m.Id).Distinct().Count();
            Assert.Equal(marcas.Count, uniqueIds);
        }

        /// <summary>
        /// Limpieza después de cada prueba
        /// </summary>
        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}