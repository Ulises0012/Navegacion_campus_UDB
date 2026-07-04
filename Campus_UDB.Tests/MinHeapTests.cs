using System.Collections.Generic;
using Campus_UDB;
using Xunit;

namespace Campus_UDB.Tests
{
    public class MinHeapTests
    {
        [Fact]
        public void NewHeap_IsEmpty()
        {
            var heap = new MinHeap();
            Assert.True(heap.EstaVacio());
            Assert.Equal(0, heap.Tamano);
        }

        [Fact]
        public void ExtraerMinimo_OnEmptyHeap_ReturnsNull()
        {
            var heap = new MinHeap();
            Assert.Null(heap.ExtraerMinimo());
        }

        [Fact]
        public void Insertar_UpdatesSizeAndEmptiness()
        {
            var heap = new MinHeap();
            heap.Insertar("A", "B", 10);
            Assert.False(heap.EstaVacio());
            Assert.Equal(1, heap.Tamano);

            heap.Insertar("A", "C", 5);
            Assert.Equal(2, heap.Tamano);
        }

        [Fact]
        public void ExtraerMinimo_ReturnsSmallestDistanceFirst()
        {
            var heap = new MinHeap();
            heap.Insertar("A", "B", 30);
            heap.Insertar("A", "C", 10);
            heap.Insertar("A", "D", 20);

            NodoRuta min = heap.ExtraerMinimo();
            Assert.Equal(10, min.Distancia);
            Assert.Equal("C", min.Destino);
            Assert.Equal(2, heap.Tamano);
        }

        [Fact]
        public void ExtraerMinimo_YieldsAscendingOrder()
        {
            var heap = new MinHeap();
            int[] distancias = { 50, 20, 80, 10, 40, 30, 70, 60, 90 };
            foreach (int d in distancias)
                heap.Insertar("o", "d", d);

            var extraidas = new List<int>();
            while (!heap.EstaVacio())
                extraidas.Add(heap.ExtraerMinimo().Distancia);

            Assert.Equal(new[] { 10, 20, 30, 40, 50, 60, 70, 80, 90 }, extraidas);
            Assert.True(heap.EstaVacio());
        }

        [Fact]
        public void ExtraerMinimo_HandlesDuplicateDistances()
        {
            var heap = new MinHeap();
            heap.Insertar("A", "B", 15);
            heap.Insertar("C", "D", 15);
            heap.Insertar("E", "F", 15);

            Assert.Equal(15, heap.ExtraerMinimo().Distancia);
            Assert.Equal(15, heap.ExtraerMinimo().Distancia);
            Assert.Equal(15, heap.ExtraerMinimo().Distancia);
            Assert.True(heap.EstaVacio());
        }

        [Fact]
        public void MostrarRutasOrdenadas_ListsRoutesInAscendingOrderAndEmptiesHeap()
        {
            var heap = new MinHeap();
            heap.Insertar("Biblioteca", "Cafeteria", 120);
            heap.Insertar("Cafeteria", "Rectoria", 150);
            heap.Insertar("Rectoria", "Aulas", 80);

            string salida = heap.MostrarRutasOrdenadas();

            Assert.Contains("=== RUTAS ORDENADAS POR DISTANCIA ===", salida);
            Assert.Contains("Total de rutas: 3", salida);
            Assert.Contains("vacío", salida);

            // Smallest (80) must be reported before the largest (150).
            int idx80 = salida.IndexOf("80 metros");
            int idx150 = salida.IndexOf("150 metros");
            Assert.True(idx80 >= 0 && idx150 >= 0);
            Assert.True(idx80 < idx150);

            // The heap is drained while printing.
            Assert.True(heap.EstaVacio());
        }
    }
}
