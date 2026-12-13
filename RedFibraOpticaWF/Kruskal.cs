namespace RedFibraOpticaWF;

/// <summary>Una iteración de Kruskal: un tramo examinado y el estado del Union-Find.</summary>
public sealed record PasoKruskal(
    int Numero,
    Tramo Tramo,
    int RaizU,
    int RaizV,
    bool Aceptado,
    string Detalle,
    int[] Padre,
    int[] Rango,
    string Componentes,
    long Acumulado);

/// <summary>Resultado de Kruskal: aristas ordenadas, árbol (o bosque), traza y métricas.</summary>
public sealed class ResultadoKruskal
{
    public List<Tramo> Ordenados { get; }
    public List<Tramo> Arbol { get; }
    public List<PasoKruskal> Traza { get; }
    public long Metros { get; }
    public int NumComponentes { get; }
    public string ComponentesFinales { get; }
    public int SinExaminar { get; }
    public int Compresiones { get; }

    public bool EsConexo => NumComponentes == 1;

    public ResultadoKruskal(List<Tramo> ordenados, List<Tramo> arbol, List<PasoKruskal> traza, long metros,
                            int numComponentes, string componentesFinales, int sinExaminar, int compresiones)
    {
        Ordenados = ordenados;
        Arbol = arbol;
        Traza = traza;
        Metros = metros;
        NumComponentes = numComponentes;
        ComponentesFinales = componentesFinales;
        SinExaminar = sinExaminar;
        Compresiones = compresiones;
    }
}

/// <summary>
/// Kruskal: ordenar aristas por peso y aceptar cada una que una dos componentes distintos.
/// Tiempo O(E log E) = O(E log V) — Espacio O(V + E).
/// </summary>
public static class Kruskal
{
    public static ResultadoKruskal Resolver(GrafoRed red)
    {
        int n = red.NumNodos;

        // 1) Ordenar aristas por peso; empates por índices → traza determinista. O(E log E)
        List<Tramo> ordenados = red.Tramos
            .OrderBy(t => t.Metros).ThenBy(t => t.U).ThenBy(t => t.V)
            .ToList();

        var uf = new UnionFind(n);
        var arbol = new List<Tramo>();
        var traza = new List<PasoKruskal>();
        long total = 0;
        int examinados = 0;

        // 2) Aceptar el tramo si no forma ciclo (find(u) ≠ find(v)).
        foreach (Tramo t in ordenados)
        {
            if (arbol.Count == n - 1) break;           // ya es árbol de expansión: parada anticipada
            examinados++;

            int ru = uf.Find(t.U);
            int rv = uf.Find(t.V);
            bool acepta = ru != rv;
            string detalle;
            if (acepta)
            {
                int nuevaRaiz = uf.Union(ru, rv);
                arbol.Add(t);
                total += t.Metros;
                detalle = $"find({red.Nombre(t.U)})={red.Nombre(ru)} ≠ find({red.Nombre(t.V)})={red.Nombre(rv)} " +
                          $"→ ACEPTAR; union → raíz {red.Nombre(nuevaRaiz)}";
            }
            else
            {
                detalle = $"find({red.Nombre(t.U)})={red.Nombre(ru)} = find({red.Nombre(t.V)})={red.Nombre(rv)} " +
                          "→ RECHAZAR (formaría ciclo)";
            }

            traza.Add(new PasoKruskal(examinados, t, ru, rv, acepta, detalle,
                uf.Padres(), uf.Rangos(), Componentes(uf, red), total));
        }

        string grupos = Componentes(uf, red);
        int numComponentes = grupos.Count(c => c == '{');
        return new ResultadoKruskal(ordenados, arbol, traza, total, numComponentes, grupos,
            ordenados.Count - examinados, uf.Compresiones);
    }

    /// <summary>Agrupa los puntos por su raíz actual: {A, B} {C} ...</summary>
    public static string Componentes(UnionFind uf, GrafoRed red)
    {
        var grupos = Enumerable.Range(0, red.NumNodos)
            .GroupBy(i => uf.RaizSinComprimir(i))
            .Select(g => "{" + string.Join(", ", g.Select(red.Nombre)) + "}");
        return string.Join(" ", grupos);
    }
}
