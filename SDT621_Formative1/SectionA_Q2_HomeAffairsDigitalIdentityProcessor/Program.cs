using HomeAffairsDigitalIdentityProcessor;
using System;
using System.Windows.Forms;

namespace SectionA_Q2_HomeAffairsDigitalIdentityProcessor  
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());  
        }
    }
}