namespace pdfman
{
    partial class pdfmandlp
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
            this.label1 = new System.Windows.Forms.Label();
            this.OkButton = new System.Windows.Forms.Button();
            this.FormCancelButton = new System.Windows.Forms.Button();
            this.SelectedPDFLabel = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.FromNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.ToNumericUpDown = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.FromNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ToNumericUpDown)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(150, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Selected PDF:";
            // 
            // OkButton
            // 
            this.OkButton.Location = new System.Drawing.Point(346, 190);
            this.OkButton.Name = "OkButton";
            this.OkButton.Size = new System.Drawing.Size(125, 50);
            this.OkButton.TabIndex = 1;
            this.OkButton.Text = "OK";
            this.OkButton.UseVisualStyleBackColor = true;
            // 
            // CancelButton
            // 
            this.FormCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.FormCancelButton.Location = new System.Drawing.Point(198, 190);
            this.FormCancelButton.Name = "CancelButton";
            this.FormCancelButton.Size = new System.Drawing.Size(125, 50);
            this.FormCancelButton.TabIndex = 2;
            this.FormCancelButton.Text = "Cancel";
            this.FormCancelButton.UseVisualStyleBackColor = true;
            // 
            // SelectedPDFLabel
            // 
            this.SelectedPDFLabel.AutoSize = true;
            this.SelectedPDFLabel.Location = new System.Drawing.Point(18, 42);
            this.SelectedPDFLabel.Name = "SelectedPDFLabel";
            this.SelectedPDFLabel.Size = new System.Drawing.Size(0, 25);
            this.SelectedPDFLabel.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(284, 125);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(43, 25);
            this.label3.TabIndex = 5;
            this.label3.Text = "To:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(49, 125);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(67, 25);
            this.label4.TabIndex = 4;
            this.label4.Text = "From:";
            // 
            // FromNumericUpDown
            // 
            this.FromNumericUpDown.Location = new System.Drawing.Point(123, 122);
            this.FromNumericUpDown.Name = "FromNumericUpDown";
            this.FromNumericUpDown.Size = new System.Drawing.Size(120, 31);
            this.FromNumericUpDown.TabIndex = 6;
            // 
            // ToNumericUpDown
            // 
            this.ToNumericUpDown.Location = new System.Drawing.Point(334, 122);
            this.ToNumericUpDown.Name = "ToNumericUpDown";
            this.ToNumericUpDown.Size = new System.Drawing.Size(120, 31);
            this.ToNumericUpDown.TabIndex = 7;
            // 
            // pdfmandlp
            // 
            this.AcceptButton = this.OkButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.FormCancelButton;
            this.ClientSize = new System.Drawing.Size(508, 274);
            this.ControlBox = false;
            this.Controls.Add(this.ToNumericUpDown);
            this.Controls.Add(this.FromNumericUpDown);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.SelectedPDFLabel);
            this.Controls.Add(this.FormCancelButton);
            this.Controls.Add(this.OkButton);
            this.Controls.Add(this.label1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "pdfmandlp";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.Text = "Delete PDF Page(s)";
            ((System.ComponentModel.ISupportInitialize)(this.FromNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ToNumericUpDown)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button OkButton;
        private System.Windows.Forms.Button FormCancelButton;
        private System.Windows.Forms.Label SelectedPDFLabel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown FromNumericUpDown;
        private System.Windows.Forms.NumericUpDown ToNumericUpDown;
    }
}