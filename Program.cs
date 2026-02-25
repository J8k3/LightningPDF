using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pdfman
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            pdfman form = new pdfman();
            if (args.Length > 0 && System.IO.File.Exists(args[0]))
            {
                form.OpenPdf(args[0]);
            }
            Application.Run(form);
        }
    }
}
