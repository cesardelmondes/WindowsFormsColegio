using System.Windows.Forms;

namespace System
{
    internal class KeyEventHandler
    {
        private Action<object, KeyEventArgs> tbxQtd_KeyDown;

        public KeyEventHandler(Action<object, KeyEventArgs> tbxQtd_KeyDown)
        {
            this.tbxQtd_KeyDown = tbxQtd_KeyDown;
        }
    }
}