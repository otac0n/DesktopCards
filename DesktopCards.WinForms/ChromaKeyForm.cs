namespace DesktopCards.WinForms
{
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    public class ChromaKeyForm : Form
    {
        public ChromaKeyForm()
        {
            this.TopMost = true;
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.Manual;
            this.BackColor = this.TransparencyKey = Color.Magenta;
        }

        [DefaultValue(typeof(Color), "Magenta")]
        public override Color BackColor
        {
            get => base.BackColor;
            set => base.BackColor = value;
        }

        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.ExStyle |= 0x08000000; // WS_EX_NOACTIVATE
                return cp;
            }
        }
    }
}
