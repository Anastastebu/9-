using My_Indexer_Project;
using System;
using System.Windows.Forms;
using My_Indexer_Project;

namespace Demo_Indexer // Цей простір імен має збігатися з тим, що у Form1.cs
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Тепер програма побачить Form1, бо вони в одному просторі імен
            Application.Run(new Form1());
        }
    }
}