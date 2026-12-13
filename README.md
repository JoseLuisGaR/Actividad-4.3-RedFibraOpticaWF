# RedFibraOpticaWF — Cableado mínimo con Kruskal + Union-Find

Grafo **no dirigido** ponderado (metros de zanja). Resultado: árbol (o bosque) de expansión mínima.
Algoritmo: Kruskal con unión por rango y compresión de caminos — **O(E log E) = O(E log V)** tiempo, **O(V + E)** espacio.

Abrir `RedFibraOpticaWF.slnx` en Visual Studio 2022 17.13+ (o `dotnet run --project RedFibraOpticaWF`), .NET 10, Windows.

Pestañas: matriz · lista · grafo (MST en verde) · traza (find, decisión, padre[], rango[], componentes) · resultado con costo.
Botones: ejecutar Kruskal, cargar red `.txt` (ver `red_ejemplo.txt`), red de ejemplo, exportar reporte `.txt`.
