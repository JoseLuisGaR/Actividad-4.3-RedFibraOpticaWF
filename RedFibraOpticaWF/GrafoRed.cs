using System.Text;
using System.Text.RegularExpressions;

namespace RedFibraOpticaWF;

/// <summary>Tramo candidato {U, V} con su longitud en metros (U &lt; V).</summary>
public sealed record Tramo(int U, int V, int Metros);

/// <summary>Vecino en la lista de adyacencia.</summary>
public sealed record Vecino(int Nodo, int Metros);

/// <summary>
/// Red de puntos modelada como grafo NO dirigido y ponderado (peso = metros de zanja).
/// Guarda la matriz de adyacencia, la lista de adyacencia y la lista de aristas
/// (esta última es la que ordena Kruskal).
/// </summary>
public sealed class GrafoRed
{
    public const int SinTramo = 0;      // 0 fuera de la diagonal = no hay tramo
    public const int MaxNodos = 30;
    public const int MaxMetros = 100_000;

    private static readonly Regex NombreValido = new(@"^[\p{L}\p{N}_-]{1,20}$");

    private readonly string[] _nombres;
    private readonly int[,] _matriz;
    private readonly List<Vecino>[] _lista;
    private readonly List<Tramo> _tramos = new();

    public int NumNodos => _nombres.Length;
    public IReadOnlyList<string> Nombres => Array.AsReadOnly(_nombres);
    public IReadOnlyList<Tramo> Tramos => _tramos.AsReadOnly();

    public GrafoRed(IReadOnlyList<string> nombres)
    {
        if (nombres is null || nombres.Count < 2 || nombres.Count > MaxNodos)
            throw new ArgumentException($"La red debe tener entre 2 y {MaxNodos} puntos.");

        var vistos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string nombre in nombres)
        {
            if (string.IsNullOrEmpty(nombre) || !NombreValido.IsMatch(nombre))
                throw new ArgumentException($"Nombre inválido: '{nombre}' (letras, dígitos, '_' o '-', máx. 20).");
            if (!vistos.Add(nombre))
                throw new ArgumentException($"Nombre repetido: {nombre}");
        }

        _nombres = nombres.ToArray();
        int n = _nombres.Length;
        _matriz = new int[n, n];
        _lista = new List<Vecino>[n];
        for (int i = 0; i < n; i++) _lista[i] = new List<Vecino>();
    }

    public string Nombre(int i) => _nombres[i];

    public IReadOnlyList<Vecino> Vecinos(int nodo) => _lista[nodo];

    public int Indice(string nombre) =>
        Array.FindIndex(_nombres, n => string.Equals(n, nombre, StringComparison.OrdinalIgnoreCase));

    public void AgregarTramo(int a, int b, int metros)
    {
        int n = _nombres.Length;
        if (a < 0 || a >= n || b < 0 || b >= n)
            throw new ArgumentException("Índice de nodo fuera de rango.");
        if (a == b)
            throw new ArgumentException("Un tramo no puede unir un punto consigo mismo.");
        if (metros < 1 || metros > MaxMetros)
            throw new ArgumentException($"La longitud debe estar entre 1 y {MaxMetros} m.");
        if (_matriz[a, b] != SinTramo)
            throw new ArgumentException($"Tramo duplicado: {_nombres[a]} — {_nombres[b]}");

        _matriz[a, b] = metros;
        _matriz[b, a] = metros;
        _lista[a].Add(new Vecino(b, metros));
        _lista[b].Add(new Vecino(a, metros));
        _tramos.Add(new Tramo(Math.Min(a, b), Math.Max(a, b), metros));
    }

    public long MetrosTotales() => _tramos.Sum(t => (long)t.Metros);

    public string Celda(int i, int j) =>
        i == j ? "0" : _matriz[i, j] == SinTramo ? "∞" : _matriz[i, j].ToString();

    public string FormatearMatriz()
    {
        int ancho = Math.Max(5, _nombres.Max(s => s.Length) + 2);
        var sb = new StringBuilder();
        sb.Append("".PadRight(ancho));
        foreach (string s in _nombres) sb.Append(s.PadRight(ancho));
        sb.AppendLine();
        for (int i = 0; i < NumNodos; i++)
        {
            sb.Append(_nombres[i].PadRight(ancho));
            for (int j = 0; j < NumNodos; j++) sb.Append(Celda(i, j).PadRight(ancho));
            sb.AppendLine();
        }
        return sb.ToString();
    }

    public string FormatearLista()
    {
        var sb = new StringBuilder();
        for (int i = 0; i < NumNodos; i++)
        {
            string vecinos = _lista[i].Count == 0
                ? "(aislado)"
                : string.Join(" → ", _lista[i].Select(v => $"[{_nombres[v.Nodo]}, {v.Metros} m]"));
            sb.AppendLine($"{_nombres[i],-11}→ {vecinos}");
        }
        return sb.ToString();
    }

    /// <summary>Fraccionamiento de ejemplo: 8 puntos y 13 tramos posibles de zanja.</summary>
    public static GrafoRed CrearFraccionamiento()
    {
        string[] puntos =
        {
            "Central", "TorreA", "TorreB", "TorreC",
            "Alberca", "Gimnasio", "Escuela", "Locales"
        };
        var g = new GrafoRed(puntos);
        //               desde             hasta            metros
        g.AgregarTramo(idx("Central"),  idx("TorreA"),   40);
        g.AgregarTramo(idx("Central"),  idx("TorreB"),   55);
        g.AgregarTramo(idx("Central"),  idx("Alberca"),  30);
        g.AgregarTramo(idx("TorreA"),   idx("TorreB"),   25);
        g.AgregarTramo(idx("TorreA"),   idx("Gimnasio"), 35);
        g.AgregarTramo(idx("TorreB"),   idx("TorreC"),   45);
        g.AgregarTramo(idx("TorreB"),   idx("Escuela"),  60);
        g.AgregarTramo(idx("TorreC"),   idx("Escuela"),  30);
        g.AgregarTramo(idx("TorreC"),   idx("Locales"),  50);
        g.AgregarTramo(idx("Alberca"),  idx("Gimnasio"), 20);
        g.AgregarTramo(idx("Alberca"),  idx("Locales"),  70);
        g.AgregarTramo(idx("TorreC"),   idx("Gimnasio"), 55);
        g.AgregarTramo(idx("Escuela"),  idx("Locales"),  30);
        return g;

        int idx(string nombre) => Array.IndexOf(puntos, nombre);
    }
}
