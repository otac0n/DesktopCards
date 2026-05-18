namespace DesktopCards.WinForms
{
    using System.Drawing;
    using System.Windows.Forms;

    partial class CardDisplayForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.boxMenu = new ContextMenuStrip(this.components);
            this.exitToolStripMenuItem = new ToolStripMenuItem();
            this.resetDeckToolStripMenuItem = new ToolStripMenuItem();
            this.dealToolStripMenuItem = new ToolStripMenuItem();
            this.klondikeToolStripMenuItem = new ToolStripMenuItem();
            this.freeCellToolStripMenuItem = new ToolStripMenuItem();
            this.spiderToolStripMenuItem = new ToolStripMenuItem();
            this.pyramidToolStripMenuItem = new ToolStripMenuItem();
            this.golfToolStripMenuItem = new ToolStripMenuItem();
            this.pickUpToolStripMenuItem = new ToolStripMenuItem();
            this.colorToolStripMenuItem = new ToolStripMenuItem();
            this.lightToolStripMenuItem = new ToolStripMenuItem();
            this.darkToolStripMenuItem = new ToolStripMenuItem();
            this.toolStripSeparator1 = new ToolStripSeparator();
            this.blueToolStripMenuItem = new ToolStripMenuItem();
            this.blueplainToolStripMenuItem = new ToolStripMenuItem();
            this.redToolStripMenuItem = new ToolStripMenuItem();
            this.redPlainToolStripMenuItem = new ToolStripMenuItem();
            this.trayIcon = new NotifyIcon(this.components);
            this.boxMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // boxMenu
            // 
            this.boxMenu.ImageScalingSize = new Size(24, 24);
            this.boxMenu.Items.AddRange(new ToolStripItem[] { this.exitToolStripMenuItem, this.resetDeckToolStripMenuItem, this.dealToolStripMenuItem, this.colorToolStripMenuItem });
            this.boxMenu.Name = "boxMenu";
            this.boxMenu.Size = new Size(171, 132);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new Size(170, 32);
            this.exitToolStripMenuItem.Text = "E&xit";
            this.exitToolStripMenuItem.Click += this.exitToolStripMenuItem_Click;
            // 
            // resetDeckToolStripMenuItem
            // 
            this.resetDeckToolStripMenuItem.Name = "resetDeckToolStripMenuItem";
            this.resetDeckToolStripMenuItem.Size = new Size(170, 32);
            this.resetDeckToolStripMenuItem.Text = "Reset Deck";
            this.resetDeckToolStripMenuItem.Click += this.resetDeckToolStripMenuItem_Click;
            // 
            // dealToolStripMenuItem
            // 
            this.dealToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { this.klondikeToolStripMenuItem, this.freeCellToolStripMenuItem, this.spiderToolStripMenuItem, this.pyramidToolStripMenuItem, this.golfToolStripMenuItem, this.pickUpToolStripMenuItem });
            this.dealToolStripMenuItem.Name = "dealToolStripMenuItem";
            this.dealToolStripMenuItem.Size = new Size(170, 32);
            this.dealToolStripMenuItem.Text = "Deal";
            // 
            // klondikeToolStripMenuItem
            // 
            this.klondikeToolStripMenuItem.Name = "klondikeToolStripMenuItem";
            this.klondikeToolStripMenuItem.Size = new Size(198, 34);
            this.klondikeToolStripMenuItem.Text = "Klondike";
            this.klondikeToolStripMenuItem.Click += this.klondikeToolStripMenuItem_Click;
            // 
            // freeCellToolStripMenuItem
            // 
            this.freeCellToolStripMenuItem.Name = "freeCellToolStripMenuItem";
            this.freeCellToolStripMenuItem.Size = new Size(198, 34);
            this.freeCellToolStripMenuItem.Text = "Free Cell";
            this.freeCellToolStripMenuItem.Click += this.freeCellToolStripMenuItem_Click;
            // 
            // spiderToolStripMenuItem
            // 
            this.spiderToolStripMenuItem.Name = "spiderToolStripMenuItem";
            this.spiderToolStripMenuItem.Size = new Size(198, 34);
            this.spiderToolStripMenuItem.Text = "Spider";
            this.spiderToolStripMenuItem.Click += this.spiderToolStripMenuItem_Click;
            // 
            // pyramidToolStripMenuItem
            // 
            this.pyramidToolStripMenuItem.Name = "pyramidToolStripMenuItem";
            this.pyramidToolStripMenuItem.Size = new Size(198, 34);
            this.pyramidToolStripMenuItem.Text = "Pyramid";
            this.pyramidToolStripMenuItem.Click += this.pyramidToolStripMenuItem_Click;
            // 
            // golfToolStripMenuItem
            // 
            this.golfToolStripMenuItem.Name = "golfToolStripMenuItem";
            this.golfToolStripMenuItem.Size = new Size(198, 34);
            this.golfToolStripMenuItem.Text = "Golf";
            this.golfToolStripMenuItem.Click += this.golfToolStripMenuItem_Click;
            // 
            // pickUpToolStripMenuItem
            // 
            this.pickUpToolStripMenuItem.Name = "pickUpToolStripMenuItem";
            this.pickUpToolStripMenuItem.Size = new Size(198, 34);
            this.pickUpToolStripMenuItem.Text = "52 Pick Up";
            this.pickUpToolStripMenuItem.Click += this.pickUpToolStripMenuItem_Click;
            // 
            // colorToolStripMenuItem
            // 
            this.colorToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { this.lightToolStripMenuItem, this.darkToolStripMenuItem, this.toolStripSeparator1, this.blueToolStripMenuItem, this.blueplainToolStripMenuItem, this.redToolStripMenuItem, this.redPlainToolStripMenuItem });
            this.colorToolStripMenuItem.Name = "colorToolStripMenuItem";
            this.colorToolStripMenuItem.Size = new Size(170, 32);
            this.colorToolStripMenuItem.Text = "Color";
            // 
            // lightToolStripMenuItem
            // 
            this.lightToolStripMenuItem.Name = "lightToolStripMenuItem";
            this.lightToolStripMenuItem.Size = new Size(200, 34);
            this.lightToolStripMenuItem.Text = "Light";
            this.lightToolStripMenuItem.Click += this.lightToolStripMenuItem_Click;
            // 
            // darkToolStripMenuItem
            // 
            this.darkToolStripMenuItem.Name = "darkToolStripMenuItem";
            this.darkToolStripMenuItem.Size = new Size(200, 34);
            this.darkToolStripMenuItem.Text = "Dark";
            this.darkToolStripMenuItem.Click += this.darkToolStripMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new Size(197, 6);
            // 
            // blueToolStripMenuItem
            // 
            this.blueToolStripMenuItem.Name = "blueToolStripMenuItem";
            this.blueToolStripMenuItem.Size = new Size(200, 34);
            this.blueToolStripMenuItem.Text = "Blue";
            this.blueToolStripMenuItem.Click += this.blueToolStripMenuItem_Click;
            // 
            // blueplainToolStripMenuItem
            // 
            this.blueplainToolStripMenuItem.Name = "blueplainToolStripMenuItem";
            this.blueplainToolStripMenuItem.Size = new Size(200, 34);
            this.blueplainToolStripMenuItem.Text = "Blue (plain)";
            this.blueplainToolStripMenuItem.Click += this.bluePlainToolStripMenuItem_Click;
            // 
            // redToolStripMenuItem
            // 
            this.redToolStripMenuItem.Name = "redToolStripMenuItem";
            this.redToolStripMenuItem.Size = new Size(200, 34);
            this.redToolStripMenuItem.Text = "Red";
            this.redToolStripMenuItem.Click += this.redToolStripMenuItem_Click;
            // 
            // redPlainToolStripMenuItem
            // 
            this.redPlainToolStripMenuItem.Name = "redPlainToolStripMenuItem";
            this.redPlainToolStripMenuItem.Size = new Size(200, 34);
            this.redPlainToolStripMenuItem.Text = "Red (plain)";
            this.redPlainToolStripMenuItem.Click += this.redPlainToolStripMenuItem_Click;
            // 
            // trayIcon
            // 
            this.trayIcon.ContextMenuStrip = this.boxMenu;
            this.trayIcon.Text = "Cards";
            this.trayIcon.Visible = true;
            // 
            // CardDisplayForm
            // 
            this.AutoScaleDimensions = new SizeF(10F, 25F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(800, 450);
            this.Name = "CardDisplayForm";
            this.Text = "Cards";
            this.Paint += this.Form_Paint;
            this.boxMenu.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private ContextMenuStrip boxMenu;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem dealToolStripMenuItem;
        private ToolStripMenuItem klondikeToolStripMenuItem;
        private ToolStripMenuItem freeCellToolStripMenuItem;
        private ToolStripMenuItem spiderToolStripMenuItem;
        private ToolStripMenuItem pyramidToolStripMenuItem;
        private ToolStripMenuItem golfToolStripMenuItem;
        private ToolStripMenuItem pickUpToolStripMenuItem;
        private ToolStripMenuItem resetDeckToolStripMenuItem;
        private ToolStripMenuItem colorToolStripMenuItem;
        private ToolStripMenuItem lightToolStripMenuItem;
        private ToolStripMenuItem darkToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem blueToolStripMenuItem;
        private ToolStripMenuItem blueplainToolStripMenuItem;
        private ToolStripMenuItem redToolStripMenuItem;
        private ToolStripMenuItem redPlainToolStripMenuItem;
        private NotifyIcon trayIcon;
    }
}
