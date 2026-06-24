using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using WMPLib;
using System.Runtime.InteropServices;

namespace Progetto_Smartphone
{
    class ChatApp : App
    {
        Form4 form4;

        public ChatApp() : base("Chat") { }

        public override void Run()
        {
            if (form4 == null || form4.IsDisposed)
            {
                form4 = new Form4();
            }

            // Verifica se il form è già visibile, se no, mostrala
            if (!form4.Visible)
            {
                form4.Show();
            }
        }
    }
}
