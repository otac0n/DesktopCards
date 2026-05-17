namespace DesktopCards.WinForms
{
    using System.Drawing;
    using System.Windows.Forms;

    /// <summary>
    /// A ToolStripMenuItem that renders a suffix span of its text underlined, intended for "@username" style attribution links.
    /// </summary>
    public class AttributionMenuItem : ToolStripMenuItem
    {
        private readonly string prefix;
        private readonly string suffix;
        private bool displayText;

        public AttributionMenuItem(string prefix, string suffix)
            : base(prefix + suffix)
        {
#pragma warning disable CA2245 // We want to trigger the logic in the setter to initialize displayText based on the initial DisplayStyle, but we have to set it to itself to do that.
            this.DisplayStyle = this.DisplayStyle;
#pragma warning restore CA2245
            this.prefix = prefix;
            this.suffix = suffix;
        }

        public override ToolStripItemDisplayStyle DisplayStyle
        {
            get => base.DisplayStyle | (this.displayText ? ToolStripItemDisplayStyle.Text : 0);
            set
            {
                this.displayText = (value & ToolStripItemDisplayStyle.Text) != 0;
                base.DisplayStyle = value & ~ToolStripItemDisplayStyle.Text;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var style = this.DisplayStyle;
            try
            {
                this.DisplayStyle = style & ~ToolStripItemDisplayStyle.Text;
                base.OnPaint(e);
            }
            finally
            {
                this.DisplayStyle = style;
            }

            if (this.displayText)
            {
                var g = e.Graphics;
                var renderer = this.Renderer!;
                var textColor = this.Selected ? SystemColors.HighlightText : this.ForeColor;
                var rightToLeft = this.RightToLeft == RightToLeft.Yes;
                var rect = this.ContentRectangle;
                rect.X += 32;
                rect.Width -= 32;
                using var normalFont = new Font(this.Font, FontStyle.Regular);
                using var underFont = new Font(this.Font, FontStyle.Underline);

                renderer.DrawItemText(new ToolStripItemTextRenderEventArgs(g, this, this.prefix, rect, textColor, normalFont, rightToLeft ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft));
                renderer.DrawItemText(new ToolStripItemTextRenderEventArgs(g, this, this.suffix, rect, textColor, underFont, rightToLeft ? ContentAlignment.MiddleLeft : ContentAlignment.MiddleRight));
            }
        }
    }
}
