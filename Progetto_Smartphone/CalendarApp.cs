using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Progetto_Smartphone
{
    class CalendarApp : App
    {
        Form3 form3;

        public CalendarApp() : base("Calendar") { }

        public override void Run()
        {
            if (form3 == null || form3.IsDisposed)
            {
                form3 = new Form3();
            }

            form3.Show();
        }
    }
}
