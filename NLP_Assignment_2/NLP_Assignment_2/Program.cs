using System;
using System.Windows.Forms;

namespace NLP_Assignment_2 // Proje isminle aynı olmalı
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Form1'in var olduğundan emin ol
            Application.Run(new Form1());
        }
    }
}