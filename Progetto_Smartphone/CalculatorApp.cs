using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Progetto_Smartphone
{
    public class CalculatorApp : App
    {
        Form2 form2;

        public  CalculatorApp() : base("Calculator") { }

        public override void Run()
        {
            if (form2 == null || form2.IsDisposed)
            {
                form2 = new Form2();
            }

            form2.Show();
        }
    }
}
