using System.Globalization;
using System.Text;

namespace RedFibraOpticaWF;

/// <summary>Genera el reporte en texto: matriz, lista, aristas ordenadas, traza y resultado.</summary>
public static class ReporteExportador
{
    private static readonly CultureInfo Mx = CultureInfo.GetCultureInfo("es-MX");

    public static string TextoTramo(GrafoRed red, Tramo t) =>
        $"{red.Nombre(t.U)} — {red.Nombre(t.V)} ({t.Metros} m)";

    public static string Generar(GrafoRed red, ResultadoKruskal r, decimal precioPorMetro)
    {
        var sb = new StringBuilder();
        sb.AppendLine("═══════════════════════════════════════════════════════");
        sb.AppendLine("  REPORTE — RED DE FIBRA ÓPTICA (KRUSKAL + UNION-FIND)");
        sb.AppendLine("═══════════════════════════════════════════════════════");
        sb.AppendLine();
        sb.AppendLine("── MATRIZ DE ADYACENCIA (metros, simétrica) ──");
        sb.AppendLine(red.FormatearMatriz());
        sb.AppendLine("── LISTA DE ADYACENCIA ──");
        sb.AppendLine(red.FormatearLista());
        sb.AppendLine(Traza(red, r));
        sb.Append(Resultado(red, r, precioPorMetro));
        return sb.ToString();
    }

    public static string AristasOrdenadas(GrafoRed red, ResultadoKruskal r)
    {
        var sb = new StringBuilder();
        sb.AppendLine("── PASO 1: ARISTAS ORDENADAS POR PESO (O(E log E)) ──");
        for (int i = 0; i < r.Ordenados.Count; i++)
            sb.AppendLine($"  {i + 1,2}. {TextoTramo(red, r.Ordenados[i])}");
        return sb.ToString();
    }

    public static string FormatearPadres(GrafoRed red, int[] padre) =>
        string.Join(", ", Enumerable.Range(0, padre.Length).Select(i => $"{red.Nombre(i)}→{red.Nombre(padre[i])}"));

    public static string Traza(GrafoRed red, ResultadoKruskal r)
    {
        var sb = new StringBuilder();
        sb.Append(AristasOrdenadas(red, r));
        sb.AppendLine();
        sb.AppendLine("── PASO 2: TRAZA DE KRUSKAL + UNION-FIND ──");
        sb.AppendLine("Estado inicial: cada punto es su propio conjunto (padre[i] = i, rango[i] = 0)");
        sb.AppendLine();
        foreach (PasoKruskal p in r.Traza)
        {
            sb.AppendLine($"Iteración {p.Numero}: {TextoTramo(red, p.Tramo)}");
            sb.AppendLine($"    {p.Detalle}");
            sb.AppendLine($"    padre = [{FormatearPadres(red, p.Padre)}]");
            sb.AppendLine($"    rango = [{string.Join(", ", p.Rango)}]");
            sb.AppendLine($"    Componentes: {p.Componentes}");
            sb.AppendLine($"    Cable acumulado: {p.Acumulado} m");
            sb.AppendLine();
        }
        if (r.SinExaminar > 0)
            sb.AppendLine($"Parada anticipada: ya hay V−1 = {red.NumNodos - 1} tramos; " +
                          $"{r.SinExaminar} tramo(s) no se examinaron.");
        sb.AppendLine($"Compresiones de camino realizadas por FIND: {r.Compresiones}");
        return sb.ToString();
    }

    public static string Resultado(GrafoRed red, ResultadoKruskal r, decimal precioPorMetro)
    {
        var sb = new StringBuilder();
        sb.AppendLine("── RESULTADO ──");
        if (!r.EsConexo)
        {
            sb.AppendLine("⚠ La red NO es conexa: no hay forma de unir todos los puntos.");
            sb.AppendLine($"  Se obtuvo un BOSQUE de expansión mínima con {r.NumComponentes} componentes: " +
                          r.ComponentesFinales);
        }
        sb.AppendLine($"{(r.EsConexo ? "Árbol" : "Bosque")} de expansión mínima ({r.Arbol.Count} tramos):");
        foreach (Tramo t in r.Arbol) sb.AppendLine($"  ✔ {TextoTramo(red, t)}");

        long todo = red.MetrosTotales();
        double ahorro = todo == 0 ? 0 : 100.0 * (todo - r.Metros) / todo;
        sb.AppendLine();
        sb.AppendLine($"Cable necesario  : {r.Metros} m");
        sb.AppendLine($"Si se tendieran todos los tramos candidatos: {todo} m → ahorro de {todo - r.Metros} m " +
                      $"({ahorro.ToString("F1", Mx)} %)");
        decimal costo = r.Metros * precioPorMetro;
        sb.AppendLine($"Costo estimado   : {r.Metros.ToString("N0", Mx)} m × {precioPorMetro.ToString("C2", Mx)}/m " +
                      $"= {costo.ToString("C2", Mx)}");
        return sb.ToString();
    }
}
