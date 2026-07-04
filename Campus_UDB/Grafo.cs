using System.Collections.Generic;
using System.Text;

namespace Campus_UDB
{
    public class Grafo
    {
        private string[] claves;
        private string[] nombres;
        private int[,] matriz;
        private int total;

        public Grafo(int capacidad)
        {
            claves = new string[capacidad];
            nombres = new string[capacidad];
            matriz = new int[capacidad, capacidad];
            total = 0;
        }

        private int BuscarIndice(string clave)
        {
            for (int i = 0; i < total; i++)
                if (claves[i] == clave) return i;

            return -1;
        }

        
        public void AgregarEdificio(string clave, string nombre)
        {
            claves[total] = clave;
            nombres[total] = nombre;
            total++;
        }

        public void AgregarCamino(string origen, string destino, int distancia)
        {
            int i = BuscarIndice(origen);
            int j = BuscarIndice(destino);

            if (i != -1 && j != -1)
            {
                matriz[i, j] = distancia;
                matriz[j, i] = distancia;
            }
        }

        public string MostrarGrafo()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("=== MAPA DEL CAMPUS ===\n");

            for (int i = 0; i < total; i++)
            {
                sb.Append($"{nombres[i]} ({claves[i]}): ");

                for (int j = 0; j < total; j++)
                {
                    if (matriz[i, j] > 0)
                    {
                        sb.Append($"-> {nombres[j]} ({claves[j]}) [{matriz[i, j]}m]  ");
                    }
                }

                sb.AppendLine();
            }

            return sb.ToString();
        }

        private (int[] orden, int[] padre, int[] nivel) CoreBFS(int idx)
        {
            bool[] visitado = new bool[total];
            int[] padre = new int[total];
            int[] nivelArr = new int[total];
            List<int> orden = new List<int>();
            Queue<int> cola = new Queue<int>();

            for (int i = 0; i < total; i++)
            {
                padre[i] = -1;
                nivelArr[i] = -1;
            }

            cola.Enqueue(idx);
            visitado[idx] = true;
            nivelArr[idx] = 0;

            while (cola.Count > 0)
            {
                int actual = cola.Dequeue();
                orden.Add(actual);

                for (int j = 0; j < total; j++)
                {
                    if (matriz[actual, j] > 0 && !visitado[j])
                    {
                        visitado[j] = true;
                        padre[j] = actual;
                        nivelArr[j] = nivelArr[actual] + 1;
                        cola.Enqueue(j);
                    }
                }
            }

            return (orden.ToArray(), padre, nivelArr);
        }

        public string RecorridoBFS(string inicio)
        {
            int idx = BuscarIndice(inicio);
            var (orden, padre, nivel) = CoreBFS(idx);

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"=== RECORRIDO BFS desde: {nombres[idx]} ({inicio}) ===\n");

            int nivelActual = 0;
            StringBuilder linea = new StringBuilder($"Nivel 0: ");
            bool primeroEnNivel = true;

            for (int i = 0; i < orden.Length; i++)
            {
                int nodo = orden[i];
                int niv = nivel[nodo] < 0 ? 0 : nivel[nodo];

                if (niv != nivelActual)
                {
                    sb.AppendLine(linea.ToString());
                    nivelActual = niv;
                    linea = new StringBuilder($"Nivel {niv}: ");
                    primeroEnNivel = true;
                }

                if (!primeroEnNivel)
                    linea.Append(" | ");

                linea.Append($"{nombres[nodo]} ({claves[nodo]})");
                primeroEnNivel = false;
            }

            sb.AppendLine(linea.ToString());
            sb.AppendLine($"\nTotal de edificios visitados: {orden.Length}");

            return sb.ToString();
        }

        public (int[] orden, int[] padre) ObtenerOrdenBFS(string inicio)
        {
            int idx = BuscarIndice(inicio);
            var (orden, padre, _) = CoreBFS(idx);
            return (orden, padre);
        }

        public int[] ObtenerCaminoMasCorto(string inicio, string destino)
        {
            int origen = BuscarIndice(inicio);
            int fin = BuscarIndice(destino);

            int[] distancia = new int[total];
            bool[] visitado = new bool[total];
            int[] padre = new int[total];

            for (int i = 0; i < total; i++)
            {
                distancia[i] = int.MaxValue;
                padre[i] = -1;
            }

            distancia[origen] = 0;

            for (int i = 0; i < total - 1; i++)
            {
                int actual = -1;
                int menor = int.MaxValue;

                for (int j = 0; j < total; j++)
                {
                    if (!visitado[j] && distancia[j] < menor)
                    {
                        menor = distancia[j];
                        actual = j;
                    }
                }

                if (actual == -1)
                    break;

                visitado[actual] = true;

                for (int vecino = 0; vecino < total; vecino++)
                {
                    if (matriz[actual, vecino] > 0 && !visitado[vecino])
                    {
                        int nuevaDistancia =
                            distancia[actual] + matriz[actual, vecino];

                        if (nuevaDistancia < distancia[vecino])
                        {
                            distancia[vecino] = nuevaDistancia;
                            padre[vecino] = actual;
                        }
                    }
                }
            }

            List<int> camino = new List<int>();

            int nodo = fin;

            while (nodo != -1)
            {
                camino.Insert(0, nodo);
                nodo = padre[nodo];
            }

            return camino.ToArray();
        }

        public string MostrarCaminoMasCorto(string inicio, string destino, int[] caminoPrecalculado = null)
        {
            int[] camino = caminoPrecalculado ?? ObtenerCaminoMasCorto(inicio, destino);

            StringBuilder sb = new StringBuilder();

            sb.AppendLine("=== CAMINO MÁS CORTO ===\n");

            int distanciaTotal = 0;

            for (int i = 0; i < camino.Length; i++)
            {
                sb.Append($"{claves[camino[i]]}");

                if (i < camino.Length - 1)
                {
                    distanciaTotal += matriz[camino[i], camino[i + 1]];
                    sb.Append(" -> ");
                }
            }

            sb.AppendLine($"\n\nDistancia total: {distanciaTotal} metros");

            return sb.ToString();
        }

        public List<(int i, int j, string nombreOrigen, string nombreDestino, int distancia)> ObtenerAristas()
        {
            var aristas = new List<(int, int, string, string, int)>();
            for (int i = 0; i < total; i++)
                for (int j = i + 1; j < total; j++)
                {
                    int dist = matriz[i, j];
                    if (dist > 0)
                        aristas.Add((i, j, nombres[i], nombres[j], dist));
                }
            return aristas;
        }

        

        public int GetTotal() => total;

        public string GetClave(int i) => claves[i];

        public string GetNombre(int i) => nombres[i];

        public int GetDistancia(int i, int j) => matriz[i, j];

        public int GetIndice(string clave) => BuscarIndice(clave);
    }
}