using System;
using System.Collections.Generic;
using System.Text;

namespace BoardGameDesktop
{
    public class Program //create Program.cs + public
    {
        [STAThread] //add [STAThread] attribute
        public static void Main(string[] args) //add Main method
        {
            if (args.Length > 0 && args[0] == "--stat")
            {

                Statisztika.Run();
            }
            else
            {
                var app = new App();
                app.InitializeComponent();
                app.Run();
            }
        }
    }
}
