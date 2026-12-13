using System.Drawing.Drawing2D;

namespace RedFibraOpticaWF;

/// <summary>Panel con doble búfer para que el dibujo no parpadee.</summary>
public sealed class PanelDobleBuffer : Panel
{
    public PanelDobleBuffer()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }
}

/// <summary>
/// Dibuja el grafo no dirigido con GDI+. Si ya se ejecutó Kruskal, los tramos
/// del árbol de expansión mínima se pintan en verde grueso y el resto punteado.
/// </summary>
public sealed class RenderizadorGrafo
{
    private const float Radio = 28f;

    private static readonly Color[] ColoresComponente =
    {
        Color.LightSteelBlue, Color.Khaki, Color.LightPink, Color.PaleGreen,
        Color.Plum, Color.PeachPuff, Color.LightCyan, Color.Wheat
    };

    private readonly GrafoRed _red;

    public RenderizadorGrafo(GrafoRed red)
    {
        _red = red;
    }

    public void Dibujar(Graphics g, Rectangle area, ResultadoKruskal? resultado)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.White);
        if (area.Width < 100 || area.Height < 100) return;

        PointF[] pos = CalcularPosiciones(area);
        var enArbol = new HashSet<(int, int)>();
        if (resultado != null)
            foreach (Tramo t in resultado.Arbol) enArbol.Add((t.U, t.V));

        using var fuentePeso = new Font("Segoe UI", 8f, FontStyle.Bold);
        using var fuenteNodo = new Font("Segoe UI", 7.5f, FontStyle.Bold);
        using var centrado = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

        // Primero los tramos que no están en el árbol, después los del árbol (quedan encima).
        foreach (bool dibujarArbol in new[] { false, true })
        {
            foreach (Tramo t in _red.Tramos)
            {
                bool esArbol = enArbol.Contains((t.U, t.V));
                if (esArbol != dibujarArbol) continue;

                using var pluma = esArbol
                    ? new Pen(Color.SeaGreen, 4f)
                    : new Pen(resultado == null ? Color.Gray : Color.Silver, 1.5f);
                if (resultado != null && !esArbol) pluma.DashStyle = DashStyle.Dash;
                g.DrawLine(pluma, pos[t.U], pos[t.V]);

                var medio = new PointF((pos[t.U].X + pos[t.V].X) / 2, (pos[t.U].Y + pos[t.V].Y) / 2);
                string texto = $"{t.Metros} m";
                SizeF tam = g.MeasureString(texto, fuentePeso);
                var caja = new RectangleF(medio.X - tam.Width / 2, medio.Y - tam.Height / 2, tam.Width, tam.Height);
                g.FillRectangle(Brushes.White, caja);
                g.DrawString(texto, fuentePeso, esArbol ? Brushes.SeaGreen : Brushes.DimGray, caja, centrado);
            }
        }

        // Color por componente (útil cuando la red no es conexa).
        int[] componente = ComponentePorNodo(resultado);
        for (int i = 0; i < _red.NumNodos; i++)
        {
            var rect = new RectangleF(pos[i].X - Radio, pos[i].Y - Radio, 2 * Radio, 2 * Radio);
            using (var brocha = new SolidBrush(ColoresComponente[componente[i] % ColoresComponente.Length]))
                g.FillEllipse(brocha, rect);
            using (var borde = new Pen(Color.DarkSlateGray, 2f))
                g.DrawEllipse(borde, rect);
            g.DrawString(_red.Nombre(i), fuenteNodo, Brushes.Black, rect, centrado);
        }
    }

    /// <summary>Etiqueta cada nodo con el número de su componente en el árbol/bosque (0 si no hay resultado).</summary>
    private int[] ComponentePorNodo(ResultadoKruskal? resultado)
    {
        int n = _red.NumNodos;
        int[] comp = new int[n];
        if (resultado == null || resultado.EsConexo) return comp;

        var ady = new List<int>[n];
        for (int i = 0; i < n; i++) ady[i] = new List<int>();
        foreach (Tramo t in resultado.Arbol)
        {
            ady[t.U].Add(t.V);
            ady[t.V].Add(t.U);
        }

        Array.Fill(comp, -1);
        int actual = 0;
        for (int s = 0; s < n; s++)
        {
            if (comp[s] != -1) continue;
            var pila = new Stack<int>();
            pila.Push(s);
            comp[s] = actual;
            while (pila.Count > 0)
            {
                int u = pila.Pop();
                foreach (int v in ady[u])
                {
                    if (comp[v] != -1) continue;
                    comp[v] = actual;
                    pila.Push(v);
                }
            }
            actual++;
        }
        return comp;
    }

    private PointF[] CalcularPosiciones(Rectangle area)
    {
        int n = _red.NumNodos;
        var pos = new PointF[n];
        float cx = area.Left + area.Width / 2f;
        float cy = area.Top + area.Height / 2f;
        float r = Math.Min(area.Width, area.Height) / 2f - Radio - 15f;
        for (int i = 0; i < n; i++)
        {
            double ang = -Math.PI / 2 + 2 * Math.PI * i / n;
            pos[i] = new PointF(cx + r * (float)Math.Cos(ang), cy + r * (float)Math.Sin(ang));
        }
        return pos;
    }
}
