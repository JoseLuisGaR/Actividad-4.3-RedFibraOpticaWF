namespace RedFibraOpticaWF
{
    internal static class Program
    {
        /// <summary>
        ///  Punto de entrada: cableado mínimo de fibra óptica con Kruskal + Union-Find.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
