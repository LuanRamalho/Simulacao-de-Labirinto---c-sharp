using System;
using System.Windows.Forms;

namespace Labirinto95
{
    internal static class Program
    {
        /// <summary>
        /// Ponto de entrada principal para o aplicativo.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Habilita estilos visuais modernos para os controles
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Inicia o formulário que contém a lógica do labirinto
            Application.Run(new Form1());
        }
    }
}