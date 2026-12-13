using System.Text;

namespace RedFibraOpticaWF;

/// <summary>Error de formato o de contenido en el archivo de la red.</summary>
public sealed class ArchivoRedException : Exception
{
    public ArchivoRedException(string mensaje) : base(mensaje) { }
}

/// <summary>
/// Lee la red desde un archivo de texto, validando línea por línea.
/// Formato (líneas vacías y '#' se ignoran):
///     NODOS Central TorreA TorreB ...
///     TRAMO Central TorreA 40
/// </summary>
public static class LectorRed
{
    public static GrafoRed Leer(string ruta)
    {
        if (string.IsNullOrWhiteSpace(ruta))
            throw new ArchivoRedException("No se indicó un archivo.");
        if (!File.Exists(ruta))
            throw new ArchivoRedException($"No existe el archivo: {ruta}");

        string[] lineas;
        try
        {
            if (new FileInfo(ruta).Length > 1_000_000)
                throw new ArchivoRedException("El archivo es demasiado grande.");
            lineas = File.ReadAllLines(ruta, Encoding.UTF8);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            throw new ArchivoRedException($"No se pudo leer el archivo: {e.Message}");
        }

        GrafoRed? red = null;
        for (int i = 0; i < lineas.Length; i++)
        {
            string linea = lineas[i];
            int hash = linea.IndexOf('#');
            if (hash >= 0) linea = linea[..hash];
            linea = linea.Trim();
            if (linea.Length == 0) continue;

            string[] t = linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            try
            {
                switch (t[0].ToUpperInvariant())
                {
                    case "NODOS":
                        if (red != null) throw new ArchivoRedException("NODOS aparece dos veces.");
                        red = new GrafoRed(t.Skip(1).ToArray());
                        break;

                    case "TRAMO":
                        if (red == null) throw new ArchivoRedException("Debe declarar NODOS primero.");
                        if (t.Length != 4) throw new ArchivoRedException("Se esperaba: TRAMO <a> <b> <metros>");
                        int a = red.Indice(t[1]);
                        int b = red.Indice(t[2]);
                        if (a < 0) throw new ArchivoRedException($"Punto desconocido: {t[1]}");
                        if (b < 0) throw new ArchivoRedException($"Punto desconocido: {t[2]}");
                        if (!int.TryParse(t[3], out int metros))
                            throw new ArchivoRedException($"Longitud no entera: {t[3]}");
                        red.AgregarTramo(a, b, metros);
                        break;

                    default:
                        throw new ArchivoRedException($"Instrucción desconocida: {t[0]}");
                }
            }
            catch (Exception e) when (e is ArchivoRedException or ArgumentException)
            {
                throw new ArchivoRedException($"Línea {i + 1}: {e.Message}");
            }
        }

        if (red == null) throw new ArchivoRedException("El archivo no declara NODOS.");
        if (red.Tramos.Count == 0) throw new ArchivoRedException("La red no tiene tramos.");
        return red;
    }
}
