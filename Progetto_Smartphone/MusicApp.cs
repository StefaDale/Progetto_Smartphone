using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Progetto_Smartphone
{
    class MusicApp : App
    {
        Form6 form6;

        public MusicApp() : base("Music") { }

        public override void Run()
        {
            if (form6 == null || form6.IsDisposed)
            {
                form6 = new Form6();
            }

            form6.Show();
        }
    }
}
