using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Progetto_Smartphone
{
    public abstract class  App
    {
        public string Name { get; set; }

        public App(string Name)
        {
            this.Name = Name;
        }

        // Method to be implemented to "start" the application
        public abstract void Run();
    }
}
