using Campus_UDB;
using Xunit;

namespace Campus_UDB.Tests
{
    public class NodoRutaTests
    {
        [Fact]
        public void Constructor_SetsAllProperties()
        {
            var nodo = new NodoRuta("Biblioteca", "Cafeteria", 120);
            Assert.Equal("Biblioteca", nodo.Origen);
            Assert.Equal("Cafeteria", nodo.Destino);
            Assert.Equal(120, nodo.Distancia);
        }

        [Fact]
        public void Properties_AreMutable()
        {
            var nodo = new NodoRuta("A", "B", 1)
            {
                Origen = "X",
                Destino = "Y",
                Distancia = 99,
            };
            Assert.Equal("X", nodo.Origen);
            Assert.Equal("Y", nodo.Destino);
            Assert.Equal(99, nodo.Distancia);
        }
    }

    public class NodoHashTests
    {
        [Fact]
        public void Constructor_InitializesCountToOneAndNoNext()
        {
            var nodo = new NodoHash("A", "Biblioteca");
            Assert.Equal("A", nodo.Clave);
            Assert.Equal("Biblioteca", nodo.Nombre);
            Assert.Equal(1, nodo.Conteo);
            Assert.Null(nodo.Siguiente);
        }

        [Fact]
        public void Siguiente_CanFormChain()
        {
            var primero = new NodoHash("A", "Biblioteca");
            var segundo = new NodoHash("B", "Cafeteria");
            primero.Siguiente = segundo;

            Assert.Same(segundo, primero.Siguiente);
            Assert.Equal("B", primero.Siguiente.Clave);
        }
    }
}
