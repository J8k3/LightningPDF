using AxAcroPDFLib;
using iTextSharp.text.pdf;
using System;
using System.IO;
using System.Windows.Forms;

namespace pdfman
{
    public partial class pdfman : Form
    {
        private string m_OpenDocumentPath;
        private AxAcroPDF m_PdfViewer;
        private Timer m_ResetStatusTimer;

        public pdfman()
        {
            InitializeComponent();
            this.FormClosing += Pdfman_FormClosing;
            this.m_ResetStatusTimer = new Timer();
            this.m_ResetStatusTimer.Interval = 10000;
            this.m_ResetStatusTimer.Tick += this.Time_Tick;
            this.CreatePdfViewer();
        }

        private void Pdfman_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.DestroyPdfViewer();
            if (this.m_ResetStatusTimer != null)
            {
                this.m_ResetStatusTimer.Dispose();
                this.m_ResetStatusTimer = null;
            }
        }

        private void mergeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (this.openFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                this.MergePDFS(this.openFileDialog.FileNames);
            }
        }

        public void MergePDFS(params string[] filePaths)
        {
            this.toolStripStatusLabel1.Text = "Merging PDFs";

            this.toolStripProgressBar1.Value = 0;

            DialogResult deleteAfter = MessageBox.Show("Would you like to delete the original PDFs?",
                                     "Confirm Delete!!",
                                     MessageBoxButtons.YesNo);

            FileInfo firstInputFile = new FileInfo(filePaths[0]);

            string outputPath = Path.Combine(firstInputFile.Directory.FullName, string.Format("{0}_m.pdf", firstInputFile.Name.Substring(0, firstInputFile.Name.Length - 4)));

            iTextSharp.text.Document document = new iTextSharp.text.Document();

            using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                PdfCopy writer = new PdfCopy(document, outputStream);

                if (writer == null)
                {
                    return;
                }

                document.Open();

                foreach (string filePath in filePaths)
                {
                    PdfReader reader = new PdfReader(filePath);

                    for (int i = 1; i <= reader.NumberOfPages; i++)
                    {
                        writer.AddPage(writer.GetImportedPage(reader, i));
                    }
                    if (reader.AcroForm != null)
                    {
                        writer.CopyAcroForm(reader);
                    }

                    reader.Close();

                    this.toolStripProgressBar1.Value += (100 / filePaths.Length);
                }

                writer.Close();
                document.Close();
            }

            if (deleteAfter == DialogResult.Yes)
            {
                foreach (string filePath in filePaths)
                {
                    File.Delete(filePath);
                }
            }

            this.toolStripStatusLabel1.Text = "Merge Completed";

            this.m_ResetStatusTimer.Start();
        }

        private void Time_Tick(object sender, EventArgs e)
        {
            Timer timer = (Timer)sender;
            timer.Stop();
            this.toolStripStatusLabel1.Text = string.Empty;
            this.toolStripProgressBar1.Value = 0;
        }

        public void ReorderPages(params string[] filePaths)
        {
            this.toolStripStatusLabel1.Text = "Reordering Pages";
            this.toolStripProgressBar1.Value = 0;

            DialogResult replace = MessageBox.Show("Would you like to replace the original PDF?",
                                     "Confirm Replace!!",
                                     MessageBoxButtons.YesNo);

            foreach (string filePath in filePaths)
            {
                FileInfo file = new FileInfo(filePath);
                string outputPath = Path.Combine(file.DirectoryName, string.Format("{0}.pdf", DateTime.UtcNow.ToFileTimeUtc()));
                iTextSharp.text.Document document = new iTextSharp.text.Document();

                using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    PdfCopy writer = new PdfCopy(document, outputStream);
                    writer.SetLinearPageMode();

                    if (writer == null)
                    {
                        return;
                    }

                    document.Open();
                    PdfReader reader = new PdfReader(file.FullName);
                    int[] newOrder = OrderingUtil.StandardFrontToBackReorder(reader);
                    writer.ReorderPages(newOrder);

                    for (int i = 1; i <= reader.NumberOfPages; i++)
                    {
                        writer.AddPage(writer.GetImportedPage(reader, i));
                    }
                    if (reader.AcroForm != null)
                    {
                        writer.CopyAcroForm(reader);
                    }
                    reader.Close();
                    writer.Close();
                    document.Close();
                }

                this.toolStripProgressBar1.Value += (100 / filePaths.Length);

                if (replace == DialogResult.Yes)
                {
                    File.Delete(filePath);
                    File.Move(outputPath, filePath);
                }
                else
                {
                    string name = file.Name.Remove(file.Name.Length - 4, 4);
                    string newPath = Path.Combine(file.Directory.FullName, string.Format("{0}_ordered.pdf", name));
                    File.Move(outputPath, newPath);
                }
            }
            
            this.toolStripStatusLabel1.Text = "Reorder Completed";
            this.m_ResetStatusTimer.Start();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.openFileDialog.Multiselect = false;
            if (this.openFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                this.OpenPdf(this.openFileDialog.FileName);
            }
            this.openFileDialog.Multiselect = true;
        }

        public void OpenPdf(string filePath)
        {
            this.m_OpenDocumentPath = filePath;
            this.m_PdfViewer.LoadFile(filePath);
            this.closeToolStripMenuItem.Enabled = true;
            this.rotateToolStripMenuItem.Enabled = true;
            this.deleteCurrentPageToolStripMenuItem.Enabled = true;
        }

        private void reorderPagesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (this.openFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                this.ReorderPages(this.openFileDialog.FileNames);
            }
        }

        private void closeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.m_OpenDocumentPath = null;
            this.closeToolStripMenuItem.Enabled = false;
            this.rotateToolStripMenuItem.Enabled = false;
            this.deleteCurrentPageToolStripMenuItem.Enabled = false;
        }

        private void CreatePdfViewer()
        {
            if (this.m_PdfViewer != null) return;
            this.SuspendLayout();
            this.m_PdfViewer = new AxAcroPDFLib.AxAcroPDF()
            {
                Dock = DockStyle.Fill
            };
            ((System.ComponentModel.ISupportInitialize)(this.m_PdfViewer)).BeginInit();
            this.Controls.Add(this.m_PdfViewer);
            ((System.ComponentModel.ISupportInitialize)(this.m_PdfViewer)).EndInit();
            this.m_PdfViewer.setShowToolbar(false);
            this.m_PdfViewer.setShowScrollbars(true);
            this.m_PdfViewer.setView("FitH");
            this.m_PdfViewer.setLayoutMode("SinglePage");
            this.ResumeLayout();
        }

        private void DestroyPdfViewer()
        {
            if (this.m_PdfViewer != null)
            {
                this.SuspendLayout();
                this.Controls.Remove(this.m_PdfViewer);
                this.m_PdfViewer.Dispose();
                this.m_PdfViewer = null;
                this.ResumeLayout();
            }
        }

        private void rotate90DegressClockwiseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(this.m_OpenDocumentPath))
            {
                this.Rotate(90, Direction.Clockwise);
            }
        }

        private void rotate180DegressClockwiseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(this.m_OpenDocumentPath))
            {
                this.Rotate(180, Direction.Clockwise);
            }
        }

        private void rotate90DegressCounterClockwiseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(this.m_OpenDocumentPath))
            {
                this.Rotate(90, Direction.CounterClockwise);
            }
        }

        private void rotate180DegressCounterClockwise_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(this.m_OpenDocumentPath))
            {
                this.Rotate(180, Direction.CounterClockwise);
            }
        }

        private void Rotate(int degrees, Direction direction)
        {
            this.toolStripStatusLabel1.Text = "Rotating PDF " + degrees + " degrees " + direction.ToString();
            this.toolStripProgressBar1.Value = 0;

            FileInfo inputFile = new FileInfo(this.m_OpenDocumentPath);
            PdfReader reader = new PdfReader(inputFile.FullName);
            string tempPath = Path.Combine(inputFile.Directory.FullName, string.Format("{0}.pdf", DateTime.UtcNow.ToFileTimeUtc()));

            using (FileStream outputStream = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                PdfStamper stamper = new PdfStamper(reader, outputStream);
            
                int rot = direction == Direction.Clockwise ? degrees : -degrees;
                for (int n = 1; n <= reader.NumberOfPages; n++)
                {
                    PdfDictionary page = reader.GetPageN(n);
                    PdfNumber currentRotation = page.GetAsNumber(PdfName.ROTATE);
                    int current = currentRotation != null ? currentRotation.IntValue : 0;
                    stamper.Reader.GetPageN(n).Put(PdfName.ROTATE, new PdfNumber((current + rot) % 360));
                }

                stamper.Close();
            }

            inputFile.Delete();
            File.Move(tempPath, inputFile.FullName);

            this.toolStripProgressBar1.Value = 100;
            this.toolStripStatusLabel1.Text = "PDF Rotated";

            if (this.m_PdfViewer != null)
            {
                this.m_PdfViewer.LoadFile(this.m_OpenDocumentPath);
            }

            this.m_ResetStatusTimer.Start();
        }

        private void deleteCurrentPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.m_OpenDocumentPath)) return;

            string input = InputDialog.Show("Enter page number to delete:", "Delete Page", "1");
            if (string.IsNullOrEmpty(input)) return;

            int pageToDelete;
            if (!int.TryParse(input, out pageToDelete) || pageToDelete <= 0)
            {
                MessageBox.Show("Invalid page number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult result = MessageBox.Show(string.Format("Delete page {0}?", pageToDelete), "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;

            this.toolStripStatusLabel1.Text = "Deleting page...";
            this.toolStripProgressBar1.Value = 0;

            FileInfo inputFile = new FileInfo(this.m_OpenDocumentPath);
            PdfReader reader = new PdfReader(inputFile.FullName);

            if (pageToDelete > reader.NumberOfPages)
            {
                reader.Close();
                MessageBox.Show(string.Format("Page {0} does not exist. Document has {1} pages.", pageToDelete, reader.NumberOfPages), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.toolStripStatusLabel1.Text = string.Empty;
                return;
            }

            string tempPath = Path.Combine(inputFile.Directory.FullName, string.Format("{0}.pdf", DateTime.UtcNow.ToFileTimeUtc()));
            iTextSharp.text.Document document = new iTextSharp.text.Document();

            using (FileStream outputStream = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                PdfCopy writer = new PdfCopy(document, outputStream);
                document.Open();

                for (int i = 1; i <= reader.NumberOfPages; i++)
                {
                    if (i != pageToDelete)
                    {
                        writer.AddPage(writer.GetImportedPage(reader, i));
                    }
                }

                reader.Close();
                writer.Close();
                document.Close();
            }

            inputFile.Delete();
            File.Move(tempPath, inputFile.FullName);

            this.toolStripProgressBar1.Value = 100;
            this.toolStripStatusLabel1.Text = "Page deleted";

            if (this.m_PdfViewer != null)
            {
                this.m_PdfViewer.LoadFile(this.m_OpenDocumentPath);
            }

            this.m_ResetStatusTimer.Start();
        }

        public enum Direction
        {
            Clockwise,
            CounterClockwise
        }
    }
}
