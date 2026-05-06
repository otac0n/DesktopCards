namespace DesktopCards.WinForms
{
    using System;
    using System.Windows.Forms;
    using DesktopCards.Model;

    public partial class CardDisplayForm : ChromaKeyForm
    {
        private readonly CardState cardState = new();

        public CardDisplayForm()
        {
            this.InitializeComponent();
        }

        private void UpdateTimer_Tick(object sender, EventArgs e)
        {
            var now = DateTime.Now;
            //this.Invalidate();
        }

        private void Form_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}
