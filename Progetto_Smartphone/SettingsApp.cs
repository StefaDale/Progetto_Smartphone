using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Progetto_Smartphone
{
    class SettingsApp : App
    {
        Form7 form7;
        Form1 form1;

        public SettingsApp(Form1 f1) : base("Settings") { form1 = f1; }

        public override void Run()
        {
            if (form7 == null || form7.IsDisposed)
            {
                form7 = new Form7(form1);
            }

            form7.Show();
        }
    }
}
