namespace pdfman
{
    partial class pdfman
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolstripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.closeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mergeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reorderPagesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.rotateToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.clockwiseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.rotate90DegressClockwiseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.rotate180DegressClockwiseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.counterClockwiseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.rotate90DegressCounterClockwiseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.rotate180DegressCounterClockwise = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteCurrentPageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripProgressBar1 = new System.Windows.Forms.ToolStripProgressBar();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolstripMenuItem,
            this.rotateToolStripMenuItem,
            this.deleteCurrentPageToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(677, 42);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolstripMenuItem
            // 
            this.fileToolstripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openToolStripMenuItem,
            this.closeToolStripMenuItem,
            this.toolStripSeparator1,
            this.mergeToolStripMenuItem,
            this.reorderPagesToolStripMenuItem});
            this.fileToolstripMenuItem.Name = "fileToolstripMenuItem";
            this.fileToolstripMenuItem.Size = new System.Drawing.Size(64, 38);
            this.fileToolstripMenuItem.Text = "File";
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.Size = new System.Drawing.Size(266, 38);
            this.openToolStripMenuItem.Text = "Open";
            this.openToolStripMenuItem.Click += new System.EventHandler(this.openToolStripMenuItem_Click);
            // 
            // closeToolStripMenuItem
            // 
            this.closeToolStripMenuItem.Enabled = false;
            this.closeToolStripMenuItem.Name = "closeToolStripMenuItem";
            this.closeToolStripMenuItem.Size = new System.Drawing.Size(266, 38);
            this.closeToolStripMenuItem.Text = "Close";
            this.closeToolStripMenuItem.Click += new System.EventHandler(this.closeToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(263, 6);
            // 
            // mergeToolStripMenuItem
            // 
            this.mergeToolStripMenuItem.Name = "mergeToolStripMenuItem";
            this.mergeToolStripMenuItem.Size = new System.Drawing.Size(266, 38);
            this.mergeToolStripMenuItem.Text = "Merge";
            this.mergeToolStripMenuItem.Click += new System.EventHandler(this.mergeToolStripMenuItem_Click);
            // 
            // reorderPagesToolStripMenuItem
            // 
            this.reorderPagesToolStripMenuItem.Name = "reorderPagesToolStripMenuItem";
            this.reorderPagesToolStripMenuItem.Size = new System.Drawing.Size(407, 38);
            this.reorderPagesToolStripMenuItem.Text = "Double Sided Scan Reorder";
            this.reorderPagesToolStripMenuItem.Click += new System.EventHandler(this.reorderPagesToolStripMenuItem_Click);
            // 
            // rotateToolStripMenuItem
            // 
            this.rotateToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.clockwiseToolStripMenuItem,
            this.counterClockwiseToolStripMenuItem});
            this.rotateToolStripMenuItem.Enabled = false;
            this.rotateToolStripMenuItem.Name = "rotateToolStripMenuItem";
            this.rotateToolStripMenuItem.Size = new System.Drawing.Size(95, 38);
            this.rotateToolStripMenuItem.Text = "Rotate";
            // 
            // deleteCurrentPageToolStripMenuItem
            // 
            this.deleteCurrentPageToolStripMenuItem.Enabled = false;
            this.deleteCurrentPageToolStripMenuItem.Name = "deleteCurrentPageToolStripMenuItem";
            this.deleteCurrentPageToolStripMenuItem.Size = new System.Drawing.Size(180, 38);
            this.deleteCurrentPageToolStripMenuItem.Text = "Delete Current Page";
            this.deleteCurrentPageToolStripMenuItem.Click += new System.EventHandler(this.deleteCurrentPageToolStripMenuItem_Click);
            // 
            // clockwiseToolStripMenuItem
            // 
            this.clockwiseToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.rotate90DegressClockwiseToolStripMenuItem,
            this.rotate180DegressClockwiseToolStripMenuItem});
            this.clockwiseToolStripMenuItem.Name = "clockwiseToolStripMenuItem";
            this.clockwiseToolStripMenuItem.Size = new System.Drawing.Size(312, 38);
            this.clockwiseToolStripMenuItem.Text = "Clockwise";
            // 
            // rotate90DegressClockwiseToolStripMenuItem
            // 
            this.rotate90DegressClockwiseToolStripMenuItem.Name = "rotate90DegressClockwiseToolStripMenuItem";
            this.rotate90DegressClockwiseToolStripMenuItem.Size = new System.Drawing.Size(269, 38);
            this.rotate90DegressClockwiseToolStripMenuItem.Text = "90 Degrees";
            this.rotate90DegressClockwiseToolStripMenuItem.Click += new System.EventHandler(this.rotate90DegressClockwiseToolStripMenuItem_Click);
            // 
            // rotate180DegressClockwiseToolStripMenuItem
            // 
            this.rotate180DegressClockwiseToolStripMenuItem.Name = "rotate180DegressClockwiseToolStripMenuItem";
            this.rotate180DegressClockwiseToolStripMenuItem.Size = new System.Drawing.Size(269, 38);
            this.rotate180DegressClockwiseToolStripMenuItem.Text = "180 Degrees";
            this.rotate180DegressClockwiseToolStripMenuItem.Click += new System.EventHandler(this.rotate180DegressClockwiseToolStripMenuItem_Click);
            // 
            // counterClockwiseToolStripMenuItem
            // 
            this.counterClockwiseToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.rotate90DegressCounterClockwiseToolStripMenuItem,
            this.rotate180DegressCounterClockwise});
            this.counterClockwiseToolStripMenuItem.Name = "counterClockwiseToolStripMenuItem";
            this.counterClockwiseToolStripMenuItem.Size = new System.Drawing.Size(312, 38);
            this.counterClockwiseToolStripMenuItem.Text = "Counter Clockwise";
            // 
            // rotate90DegressCounterClockwiseToolStripMenuItem
            // 
            this.rotate90DegressCounterClockwiseToolStripMenuItem.Name = "rotate90DegressCounterClockwiseToolStripMenuItem";
            this.rotate90DegressCounterClockwiseToolStripMenuItem.Size = new System.Drawing.Size(269, 38);
            this.rotate90DegressCounterClockwiseToolStripMenuItem.Text = "90 Degrees";
            this.rotate90DegressCounterClockwiseToolStripMenuItem.Click += new System.EventHandler(this.rotate90DegressCounterClockwiseToolStripMenuItem_Click);
            // 
            // rotate180DegressCounterClockwise
            // 
            this.rotate180DegressCounterClockwise.Name = "rotate180DegressCounterClockwise";
            this.rotate180DegressCounterClockwise.Size = new System.Drawing.Size(269, 38);
            this.rotate180DegressCounterClockwise.Text = "180 Degrees";
            this.rotate180DegressCounterClockwise.Click += new System.EventHandler(this.rotate180DegressCounterClockwise_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripProgressBar1,
            this.toolStripStatusLabel1});
            this.statusStrip1.Location = new System.Drawing.Point(0, 691);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(677, 38);
            this.statusStrip1.TabIndex = 1;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripProgressBar1
            // 
            this.toolStripProgressBar1.Name = "toolStripProgressBar1";
            this.toolStripProgressBar1.Size = new System.Drawing.Size(100, 32);
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(0, 33);
            // 
            // openFileDialog
            // 
            this.openFileDialog.Filter = "PDF File | *.pdf";
            this.openFileDialog.Multiselect = true;
            this.openFileDialog.Title = "Open PDF File";
            // 
            // pdfman
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(677, 729);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "pdfman";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LightningPDF";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolstripMenuItem;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mergeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reorderPagesToolStripMenuItem;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private System.Windows.Forms.ToolStripMenuItem rotateToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem clockwiseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem rotate90DegressClockwiseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem rotate180DegressClockwiseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem counterClockwiseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem rotate90DegressCounterClockwiseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem rotate180DegressCounterClockwise;
        private System.Windows.Forms.ToolStripProgressBar toolStripProgressBar1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripMenuItem closeToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem deleteCurrentPageToolStripMenuItem;
    }
}

