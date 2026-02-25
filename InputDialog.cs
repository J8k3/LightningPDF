using System;
using System.Windows.Forms;

namespace pdfman
{
    public class InputDialog : Form
    {
        private TextBox textBox;
        private Button okButton;
        private Button cancelButton;
        private Label label;

        public string Value { get { return textBox.Text; } }

        public InputDialog(string prompt, string title, string defaultValue)
        {
            this.Text = title;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ClientSize = new System.Drawing.Size(300, 100);

            label = new Label { Text = prompt, Left = 10, Top = 10, Width = 280 };
            textBox = new TextBox { Text = defaultValue, Left = 10, Top = 35, Width = 280 };
            okButton = new Button { Text = "OK", Left = 130, Top = 65, Width = 75, DialogResult = DialogResult.OK };
            cancelButton = new Button { Text = "Cancel", Left = 215, Top = 65, Width = 75, DialogResult = DialogResult.Cancel };

            this.Controls.Add(label);
            this.Controls.Add(textBox);
            this.Controls.Add(okButton);
            this.Controls.Add(cancelButton);
            this.AcceptButton = okButton;
            this.CancelButton = cancelButton;
        }

        public static string Show(string prompt, string title, string defaultValue)
        {
            using (InputDialog dialog = new InputDialog(prompt, title, defaultValue))
            {
                return dialog.ShowDialog() == DialogResult.OK ? dialog.Value : null;
            }
        }
    }
}
