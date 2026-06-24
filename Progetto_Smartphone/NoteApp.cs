using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Progetto_Smartphone
{
    class NoteApp : App
    {
        Form8 form8;

        public NoteApp() : base("Note") { }

        public override void Run()
        {
            if (form8 == null || form8.IsDisposed)
            {
                form8 = new Form8();
            }

            form8.Show();
        }
    }
}
