using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Progetto_Smartphone
{
    class ClockApp : App
    {
        Form9 form9;

        public ClockApp() : base("Clock") { }

        public override void Run()
        {
            if (form9 == null || form9.IsDisposed)
            {
                form9 = new Form9();
            }

            form9.Show();
        }
    }
}
