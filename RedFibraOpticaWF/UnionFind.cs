namespace RedFibraOpticaWF;

/// <summary>
/// Conjuntos disjuntos con unión por rango y compresión de caminos.
/// m operaciones cuestan O(m · α(n)), con α ≤ 4 en la práctica.
/// </summary>
public sealed class UnionFind
{
    private readonly int[] _padre;
    private readonly int[] _rango;

    public int Compresiones { get; private set; }

    public UnionFind(int n)
    {
        _padre = new int[n];
        _rango = new int[n];
        for (int i = 0; i < n; i++) _padre[i] = i;     // MAKE-SET
    }

    /// <summary>FIND con compresión de caminos: los nodos recorridos apuntan directo a la raíz.</summary>
    public int Find(int x)
    {
        int raiz = x;
        while (_padre[raiz] != raiz) raiz = _padre[raiz];
        while (_padre[x] != raiz)
        {
            int siguiente = _padre[x];
            _padre[x] = raiz;
            Compresiones++;
            x = siguiente;
        }
        return raiz;
    }

    /// <summary>Raíz SIN modificar la estructura (sólo para mostrar la traza sin alterarla).</summary>
    public int RaizSinComprimir(int x)
    {
        while (_padre[x] != x) x = _padre[x];
        return x;
    }

    /// <summary>UNION por rango de dos raíces. Devuelve la nueva raíz.</summary>
    public int Union(int raizA, int raizB)
    {
        if (_rango[raizA] < _rango[raizB]) { _padre[raizA] = raizB; return raizB; }
        if (_rango[raizA] > _rango[raizB]) { _padre[raizB] = raizA; return raizA; }
        _padre[raizB] = raizA;
        _rango[raizA]++;
        return raizA;
    }

    public int[] Padres() => (int[])_padre.Clone();

    public int[] Rangos() => (int[])_rango.Clone();
}
