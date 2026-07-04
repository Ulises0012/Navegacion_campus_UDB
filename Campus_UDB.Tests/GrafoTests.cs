using Campus_UDB;
using Xunit;

namespace Campus_UDB.Tests
{
    public class GrafoTests
    {
        // Builds the same small campus graph used by the application so the
        // algorithms are exercised on a realistic, connected layout.
        //
        //   A --120-- B --150-- D --80-- F --100-- C
        //             |                  |
        //            300                180
        //             |                  |
        //             E --------250----- G
        private static Grafo BuildCampus()
        {
            var g = new Grafo(7);
            g.AgregarEdificio("A", "Biblioteca Central");
            g.AgregarEdificio("B", "Cafeteria");
            g.AgregarEdificio("C", "Laboratorio de Computo");
            g.AgregarEdificio("D", "Rectoria");
            g.AgregarEdificio("E", "Gimnasio");
            g.AgregarEdificio("F", "Aulas Generales");
            g.AgregarEdificio("G", "Estacionamiento");

            g.AgregarCamino("A", "B", 120);
            g.AgregarCamino("A", "C", 200);
            g.AgregarCamino("B", "D", 150);
            g.AgregarCamino("B", "E", 300);
            g.AgregarCamino("C", "F", 100);
            g.AgregarCamino("D", "F", 80);
            g.AgregarCamino("E", "G", 250);
            g.AgregarCamino("F", "G", 180);
            return g;
        }

        [Fact]
        public void AgregarEdificio_IncreasesTotalAndStoresData()
        {
            var g = new Grafo(3);
            Assert.Equal(0, g.GetTotal());

            g.AgregarEdificio("A", "Biblioteca");
            g.AgregarEdificio("B", "Cafeteria");

            Assert.Equal(2, g.GetTotal());
            Assert.Equal("A", g.GetClave(0));
            Assert.Equal("Biblioteca", g.GetNombre(0));
            Assert.Equal("B", g.GetClave(1));
            Assert.Equal("Cafeteria", g.GetNombre(1));
        }

        [Fact]
        public void GetIndice_ReturnsPositionForKnownKey_AndMinusOneForUnknown()
        {
            var g = BuildCampus();
            Assert.Equal(0, g.GetIndice("A"));
            Assert.Equal(6, g.GetIndice("G"));
            Assert.Equal(-1, g.GetIndice("Z"));
        }

        [Fact]
        public void AgregarCamino_StoresDistanceSymmetrically()
        {
            var g = new Grafo(2);
            g.AgregarEdificio("A", "Biblioteca");
            g.AgregarEdificio("B", "Cafeteria");

            g.AgregarCamino("A", "B", 120);

            int a = g.GetIndice("A");
            int b = g.GetIndice("B");
            Assert.Equal(120, g.GetDistancia(a, b));
            Assert.Equal(120, g.GetDistancia(b, a));
        }

        [Fact]
        public void AgregarCamino_WithUnknownEndpoint_IsIgnored()
        {
            var g = new Grafo(2);
            g.AgregarEdificio("A", "Biblioteca");
            g.AgregarEdificio("B", "Cafeteria");

            g.AgregarCamino("A", "Z", 500); // Z does not exist

            int a = g.GetIndice("A");
            int b = g.GetIndice("B");
            Assert.Equal(0, g.GetDistancia(a, b));
        }

        [Fact]
        public void MostrarGrafo_ListsEveryBuildingAndItsNeighbors()
        {
            var g = BuildCampus();
            string salida = g.MostrarGrafo();

            Assert.Contains("=== MAPA DEL CAMPUS ===", salida);
            Assert.Contains("Biblioteca Central (A):", salida);
            Assert.Contains("-> Cafeteria (B) [120m]", salida);
            Assert.Contains("Estacionamiento (G):", salida);
        }

        [Fact]
        public void RecorridoBFS_VisitsAllReachableNodesGroupedByLevel()
        {
            var g = BuildCampus();
            string salida = g.RecorridoBFS("A");

            Assert.Contains("=== RECORRIDO BFS desde: Biblioteca Central (A) ===", salida);
            Assert.Contains("Nivel 0: Biblioteca Central (A)", salida);
            Assert.Contains("Total de edificios visitados: 7", salida);
        }

        [Fact]
        public void ObtenerOrdenBFS_ReturnsOriginFirstAndCorrectParents()
        {
            var g = BuildCampus();
            var (orden, padre) = g.ObtenerOrdenBFS("A");

            // Every node is reachable, so BFS visits all 7.
            Assert.Equal(7, orden.Length);
            Assert.Equal(g.GetIndice("A"), orden[0]);

            // Origin has no parent.
            Assert.Equal(-1, padre[g.GetIndice("A")]);
            // A's direct neighbours (B, C) are discovered from A.
            Assert.Equal(g.GetIndice("A"), padre[g.GetIndice("B")]);
            Assert.Equal(g.GetIndice("A"), padre[g.GetIndice("C")]);
        }

        [Fact]
        public void ObtenerCaminoMasCorto_FindsMinimumWeightPath()
        {
            var g = BuildCampus();

            // A->B->D->F->C = 120+150+80+100 = 450
            // A->C directly  = 200  (shorter, so Dijkstra must pick it)
            int[] camino = g.ObtenerCaminoMasCorto("A", "C");

            Assert.Equal(new[] { g.GetIndice("A"), g.GetIndice("C") }, camino);
        }

        [Fact]
        public void ObtenerCaminoMasCorto_MultiHopPath()
        {
            var g = BuildCampus();

            // Shortest A -> G:
            //   A-C-F-G = 200+100+180 = 480
            //   A-B-D-F-G = 120+150+80+180 = 530
            //   A-B-E-G = 120+300+250 = 670
            int[] camino = g.ObtenerCaminoMasCorto("A", "G");

            Assert.Equal(
                new[]
                {
                    g.GetIndice("A"),
                    g.GetIndice("C"),
                    g.GetIndice("F"),
                    g.GetIndice("G"),
                },
                camino);
        }

        [Fact]
        public void MostrarCaminoMasCorto_IncludesRouteAndTotalDistance()
        {
            var g = BuildCampus();
            string salida = g.MostrarCaminoMasCorto("A", "G");

            Assert.Contains("=== CAMINO MÁS CORTO ===", salida);
            Assert.Contains("A -> C -> F -> G", salida);
            Assert.Contains("Distancia total: 480 metros", salida);
        }

        [Fact]
        public void ObtenerCaminoMasCorto_SameOriginAndDestination_ReturnsSingleNode()
        {
            var g = BuildCampus();
            int[] camino = g.ObtenerCaminoMasCorto("A", "A");
            Assert.Equal(new[] { g.GetIndice("A") }, camino);
        }
    }
}
