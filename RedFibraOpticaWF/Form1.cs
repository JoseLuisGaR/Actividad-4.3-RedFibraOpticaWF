using System.Text;

namespace RedFibraOpticaWF;

public partial class Form1 : Form
{
    private GrafoRed _red;
    private RenderizadorGrafo _renderizador;
    private ResultadoKruskal? _ultimoResultado;
    private decimal _ultimoPrecio;

    public Form1()
    {
        InitializeComponent();
        _red = GrafoRed.CrearFraccionamiento();
        _renderizador = new RenderizadorGrafo(_red);

        ConectarEventos();
        ConfigurarColumnasTraza();
        MostrarRed();
    }

    // ────────────────────────────
    //  Inicialización
    // ────────────────────────────

    private void ConectarEventos()
    {
        btnCalcular.Click += AlCalcular;
        btnExportar.Click += AlExportar;
        btnCargar.Click += AlCargar;
        btnEjemplo.Click += (_, _) => UsarRed(GrafoRed.CrearFraccionamiento(), "Fraccionamiento de ejemplo cargado.");
        panelGrafo.Paint += (_, e) => _renderizador.Dibujar(e.Graphics, panelGrafo.ClientRectangle, _ultimoResultado);
    }

    private void ConfigurarColumnasTraza()
    {
        dgvTraza.Columns.Clear();
        dgvTraza.Columns.Add("it", "Iter.");
        dgvTraza.Columns.Add("tramo", "Tramo examinado");
        dgvTraza.Columns.Add("find", "find(u) / find(v)");
        dgvTraza.Columns.Add("decision", "Decisión");
        dgvTraza.Columns.Add("padre", "padre[]");
        dgvTraza.Columns.Add("rango", "rango[]");
        dgvTraza.Columns.Add("componentes", "Componentes");
        dgvTraza.Columns.Add("acumulado", "Cable acumulado");
        dgvTraza.Columns["it"]!.Width = 50;
        dgvTraza.Columns["tramo"]!.Width = 200;
        dgvTraza.Columns["find"]!.Width = 170;
        dgvTraza.Columns["decision"]!.Width = 210;
        dgvTraza.Columns["padre"]!.Width = 190;
        dgvTraza.Columns["rango"]!.Width = 90;
        dgvTraza.Columns["componentes"]!.Width = 260;
        dgvTraza.Columns["acumulado"]!.Width = 100;
        foreach (DataGridViewColumn c in dgvTraza.Columns) c.SortMode = DataGridViewColumnSortMode.NotSortable;
    }

    private void UsarRed(GrafoRed red, string mensaje)
    {
        _red = red;
        _renderizador = new RenderizadorGrafo(red);
        _ultimoResultado = null;
        dgvTraza.Rows.Clear();
        txtResultado.Clear();
        MostrarRed();
        lblEstado.Text = mensaje;
    }

    private void MostrarRed()
    {
        MostrarMatriz();
        txtLista.Text = _red.FormatearLista();
        panelGrafo.Invalidate();
        lblEstado.Text = $"{_red.NumNodos} puntos, {_red.Tramos.Count} tramos candidatos ({_red.MetrosTotales()} m)";
    }

    private void MostrarMatriz()
    {
        dgvMatriz.Columns.Clear();
        dgvMatriz.Rows.Clear();
        for (int j = 0; j < _red.NumNodos; j++)
        {
            int col = dgvMatriz.Columns.Add($"c{j}", _red.Nombre(j));
            dgvMatriz.Columns[col].SortMode = DataGridViewColumnSortMode.NotSortable;
        }
        for (int i = 0; i < _red.NumNodos; i++)
        {
            var fila = new string[_red.NumNodos];
            for (int j = 0; j < _red.NumNodos; j++) fila[j] = _red.Celda(i, j);
            int idx = dgvMatriz.Rows.Add(fila);
            dgvMatriz.Rows[idx].HeaderCell.Value = _red.Nombre(i);
        }
    }

    // ────────────────────────────
    //  Kruskal
    // ────────────────────────────

    private void AlCalcular(object? sender, EventArgs e)
    {
        decimal precio = nudPrecio.Value;
        if (precio <= 0)
        {
            MessageBox.Show("El costo por metro debe ser mayor que cero.", "Dato inválido",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _ultimoResultado = Kruskal.Resolver(_red);
        _ultimoPrecio = precio;
        MostrarTraza(_ultimoResultado);
        txtResultado.Text = ReporteExportador.AristasOrdenadas(_red, _ultimoResultado)
                            + Environment.NewLine
                            + ReporteExportador.Resultado(_red, _ultimoResultado, precio);
        panelGrafo.Invalidate();

        lblEstado.Text = _ultimoResultado.EsConexo
            ? $"MST: {_ultimoResultado.Metros} m en {_ultimoResultado.Arbol.Count} tramos"
            : $"Red no conexa: bosque con {_ultimoResultado.NumComponentes} componentes";
        tabControl.SelectedTab = tabTraza;

        if (!_ultimoResultado.EsConexo)
            MessageBox.Show("La red no es conexa: se calculó un bosque de expansión mínima." + Environment.NewLine +
                            _ultimoResultado.ComponentesFinales, "Aviso",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void MostrarTraza(ResultadoKruskal r)
    {
        dgvTraza.Rows.Clear();
        int fila0 = dgvTraza.Rows.Add("0", "(inicio)", "—", "MAKE-SET para cada punto",
            ReporteExportador.FormatearPadres(_red, Enumerable.Range(0, _red.NumNodos).ToArray())
                .Replace(", ", Environment.NewLine),
            string.Join(" ", new int[_red.NumNodos]),
            string.Join(" ", Enumerable.Range(0, _red.NumNodos).Select(i => "{" + _red.Nombre(i) + "}")),
            "0 m");
        dgvTraza.Rows[fila0].DefaultCellStyle.BackColor = Color.WhiteSmoke;

        foreach (PasoKruskal p in r.Traza)
        {
            int idx = dgvTraza.Rows.Add(
                p.Numero,
                ReporteExportador.TextoTramo(_red, p.Tramo),
                $"{_red.Nombre(p.RaizU)} / {_red.Nombre(p.RaizV)}",
                p.Aceptado ? "✔ ACEPTAR (une componentes)" : "✘ RECHAZAR (formaría ciclo)",
                ReporteExportador.FormatearPadres(_red, p.Padre).Replace(", ", Environment.NewLine),
                string.Join(" ", p.Rango),
                p.Componentes.Replace("} {", "}" + Environment.NewLine + "{"),
                $"{p.Acumulado} m");
            dgvTraza.Rows[idx].DefaultCellStyle.BackColor = p.Aceptado ? Color.Honeydew : Color.MistyRose;
        }
    }

    // ────────────────────────────
    //  Archivos
    // ────────────────────────────

    private void AlCargar(object? sender, EventArgs e)
    {
        using var dialogo = new OpenFileDialog
        {
            Title = "Cargar red de puntos",
            Filter = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*"
        };
        if (dialogo.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            UsarRed(LectorRed.Leer(dialogo.FileName), $"Red cargada: {Path.GetFileName(dialogo.FileName)}");
        }
        catch (ArchivoRedException ex)
        {
            MessageBox.Show(ex.Message + Environment.NewLine + Environment.NewLine + "Se conserva la red anterior.",
                "Archivo inválido", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AlExportar(object? sender, EventArgs e)
    {
        if (_ultimoResultado is null)
        {
            MessageBox.Show("Primero ejecute Kruskal.", "Sin resultados",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialogo = new SaveFileDialog
        {
            Title = "Exportar reporte",
            Filter = "Archivo de texto (*.txt)|*.txt",
            FileName = "reporte_kruskal.txt"
        };
        if (dialogo.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            string reporte = ReporteExportador.Generar(_red, _ultimoResultado, _ultimoPrecio);
            File.WriteAllText(dialogo.FileName, reporte, new UTF8Encoding(true));
            lblEstado.Text = $"Reporte guardado: {Path.GetFileName(dialogo.FileName)}";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show($"No se pudo guardar el archivo:{Environment.NewLine}{ex.Message}",
                "Error al exportar", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
