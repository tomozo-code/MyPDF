namespace MyPDF
{
    partial class Form15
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form15));
            pdfThumbnailViewer2 = new PdfThumbnailViewer();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            toolStrip1 = new ToolStrip();
            btnOpenPdf = new ToolStripButton();
            panel5 = new Panel();
            label4 = new Label();
            thumbnailSizeSet = new ComboBox();
            label3 = new Label();
            statusStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            panel5.SuspendLayout();
            SuspendLayout();
            // 
            // pdfThumbnailViewer2
            // 
            pdfThumbnailViewer2.AllowDrop = true;
            pdfThumbnailViewer2.Location = new Point(114, 217);
            pdfThumbnailViewer2.Name = "pdfThumbnailViewer2";
            pdfThumbnailViewer2.Size = new Size(204, 194);
            pdfThumbnailViewer2.TabIndex = 0;
            // 
            // statusStrip1
            // 
            statusStrip1.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1 });
            statusStrip1.Location = new Point(0, 471);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(531, 26);
            statusStrip1.TabIndex = 1;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(159, 21);
            toolStripStatusLabel1.Text = "toolStripStatusLabel1";
            // 
            // toolStrip1
            // 
            toolStrip1.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            toolStrip1.Items.AddRange(new ToolStripItem[] { btnOpenPdf });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(531, 39);
            toolStrip1.TabIndex = 2;
            toolStrip1.Text = "toolStrip1";
            // 
            // btnOpenPdf
            // 
            btnOpenPdf.Image = (Image)resources.GetObject("btnOpenPdf.Image");
            btnOpenPdf.ImageScaling = ToolStripItemImageScaling.None;
            btnOpenPdf.ImageTransparentColor = Color.Magenta;
            btnOpenPdf.Name = "btnOpenPdf";
            btnOpenPdf.Size = new Size(112, 36);
            btnOpenPdf.Text = "PDFを開く";
            btnOpenPdf.Click += btnOpenPdf_Click;
            // 
            // panel5
            // 
            panel5.BorderStyle = BorderStyle.FixedSingle;
            panel5.Controls.Add(label4);
            panel5.Controls.Add(thumbnailSizeSet);
            panel5.Controls.Add(label3);
            panel5.Dock = DockStyle.Top;
            panel5.Location = new Point(0, 39);
            panel5.Name = "panel5";
            panel5.Size = new Size(531, 39);
            panel5.TabIndex = 13;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(215, 8);
            label4.Name = "label4";
            label4.Size = new Size(26, 21);
            label4.TabIndex = 2;
            label4.Text = "px";
            // 
            // thumbnailSizeSet
            // 
            thumbnailSizeSet.DropDownStyle = ComboBoxStyle.DropDownList;
            thumbnailSizeSet.Enabled = false;
            thumbnailSizeSet.FormattingEnabled = true;
            thumbnailSizeSet.Location = new Point(125, 5);
            thumbnailSizeSet.Name = "thumbnailSizeSet";
            thumbnailSizeSet.Size = new Size(84, 29);
            thumbnailSizeSet.TabIndex = 1;
            thumbnailSizeSet.SelectedIndexChanged += thumbnailSizeSet_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(7, 8);
            label3.Name = "label3";
            label3.Size = new Size(123, 21);
            label3.TabIndex = 0;
            label3.Text = "サムネイルサイズ：";
            // 
            // Form15
            // 
            AllowDrop = true;
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(531, 497);
            Controls.Add(pdfThumbnailViewer2);
            Controls.Add(panel5);
            Controls.Add(toolStrip1);
            Controls.Add(statusStrip1);
            Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form15";
            StartPosition = FormStartPosition.CenterParent;
            Text = "ページ挿入・置換";
            DragDrop += Form15_DragDrop;
            DragEnter += Form15_DragEnter;
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PdfThumbnailViewer pdfThumbnailViewer2;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStrip toolStrip1;
        private ToolStripButton btnOpenPdf;
        private Panel panel5;
        private Label label4;
        private ComboBox thumbnailSizeSet;
        private Label label3;
    }
}