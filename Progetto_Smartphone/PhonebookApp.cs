using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Progetto_Smartphone
{
    class PhonebookApp : App
    {
        Form5 form5;

        public PhonebookApp() : base("Phonebook") { }

        public override void Run()
        {
            if (form5 == null || form5.IsDisposed)
            {
                form5 = new Form5();
            }

            form5.Show();
        }
    }
}
