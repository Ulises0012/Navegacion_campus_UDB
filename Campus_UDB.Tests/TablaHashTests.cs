using Campus_UDB;
using Xunit;

namespace Campus_UDB.Tests
{
    public class TablaHashTests
    {
        [Fact]
        public void ObtenerConteo_UnknownKey_ReturnsZero()
        {
            var tabla = new TablaHash();
            Assert.Equal(0, tabla.ObtenerConteo("A"));
        }

        [Fact]
        public void RegistrarVisita_FirstVisit_CountsOne()
        {
            var tabla = new TablaHash();
            tabla.RegistrarVisita("A", "Biblioteca");
            Assert.Equal(1, tabla.ObtenerConteo("A"));
        }

        [Fact]
        public void RegistrarVisita_RepeatedVisits_Accumulate()
        {
            var tabla = new TablaHash();
            tabla.RegistrarVisita("A", "Biblioteca");
            tabla.RegistrarVisita("A", "Biblioteca");
            tabla.RegistrarVisita("A", "Biblioteca");
            Assert.Equal(3, tabla.ObtenerConteo("A"));
        }

        [Fact]
        public void RegistrarVisita_DistinctKeys_TrackedIndependently()
        {
            var tabla = new TablaHash();
            tabla.RegistrarVisita("A", "Biblioteca");
            tabla.RegistrarVisita("B", "Cafeteria");
            tabla.RegistrarVisita("B", "Cafeteria");

            Assert.Equal(1, tabla.ObtenerConteo("A"));
            Assert.Equal(2, tabla.ObtenerConteo("B"));
        }

        [Fact]
        public void RegistrarVisita_CollidingKeys_AreChainedAndCountedSeparately()
        {
            // FuncionHash sums char codes mod 13. "AB" and "BA" collide
            // (same character sum) which forces the separate-chaining path.
            var tabla = new TablaHash();
            tabla.RegistrarVisita("AB", "Primero");
            tabla.RegistrarVisita("BA", "Segundo");
            tabla.RegistrarVisita("BA", "Segundo");

            Assert.Equal(1, tabla.ObtenerConteo("AB"));
            Assert.Equal(2, tabla.ObtenerConteo("BA"));
        }

        [Fact]
        public void EdificioMasVisitado_EmptyTable_ReturnsNinguno()
        {
            var tabla = new TablaHash();
            Assert.Equal("Ninguno", tabla.EdificioMasVisitado());
        }

        [Fact]
        public void EdificioMasVisitado_ReturnsHighestCount()
        {
            var tabla = new TablaHash();
            tabla.RegistrarVisita("A", "Biblioteca");
            tabla.RegistrarVisita("B", "Cafeteria");
            tabla.RegistrarVisita("B", "Cafeteria");
            tabla.RegistrarVisita("B", "Cafeteria");
            tabla.RegistrarVisita("C", "Laboratorio");

            string resultado = tabla.EdificioMasVisitado();
            Assert.Contains("Cafeteria", resultado);
            Assert.Contains("(B)", resultado);
            Assert.Contains("3 visitas", resultado);
        }

        [Fact]
        public void MostrarEstadisticas_IncludesEntriesSortedAndBucketState()
        {
            var tabla = new TablaHash();
            tabla.RegistrarVisita("A", "Biblioteca");
            tabla.RegistrarVisita("B", "Cafeteria");
            tabla.RegistrarVisita("B", "Cafeteria");

            string salida = tabla.MostrarEstadisticas();

            Assert.Contains("=== ESTADÍSTICAS DE VISITAS ===", salida);
            Assert.Contains("Biblioteca", salida);
            Assert.Contains("Cafeteria", salida);
            Assert.Contains("Estado interno de la tabla hash", salida);
            Assert.Contains("Capacidad: 13 cubetas", salida);

            // Most-visited entry (Cafeteria, 2) should precede Biblioteca (1).
            Assert.True(salida.IndexOf("Cafeteria") < salida.IndexOf("Biblioteca"));
        }

        [Fact]
        public void MostrarEstadisticas_SingularVisitWording()
        {
            var tabla = new TablaHash();
            tabla.RegistrarVisita("A", "Biblioteca");

            string salida = tabla.MostrarEstadisticas();
            // The bar-chart line uses the singular form: the bar ends in a block
            // immediately followed by "1 visita" (no trailing "s").
            Assert.Contains("\u2588 1 visita", salida);
        }

        [Fact]
        public void Limpiar_ResetsAllCounts()
        {
            var tabla = new TablaHash();
            tabla.RegistrarVisita("A", "Biblioteca");
            tabla.RegistrarVisita("B", "Cafeteria");

            tabla.Limpiar();

            Assert.Equal(0, tabla.ObtenerConteo("A"));
            Assert.Equal(0, tabla.ObtenerConteo("B"));
            Assert.Equal("Ninguno", tabla.EdificioMasVisitado());
        }
    }
}
