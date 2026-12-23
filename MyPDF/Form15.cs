using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using PdfiumViewer;

// ============================================================
// 挿入・置換用のサムネイル表示フォーム
// ============================================================

namespace MyPDF
{
    public partial class Form15 : Form
    {
        // 挿入・置換元PDF
        private PdfiumViewer.PdfDocument? _sourceDocument = null;

        // PDFファイル情報
        private string? _sourcePdfPath = null;
        private string? _sourcePassword = null;

        // Form1から参照するPDF情報
        // 読み込み中のPDFファイルパス
        public string? SourcePdfPath => _sourcePdfPath;

        // 読み込み中のPDFパスワード
        public string? SourcePassword => _sourcePassword;

        // ============================================================
        // コンストラクタ
        // ============================================================
        public Form15()
        {
            InitializeComponent();

            // フォームサイズ
            this.Width = 600;
            this.Height = 500;
            this.MinimumSize = new Size(300, 200);

            pdfThumbnailViewer2.Dock = DockStyle.Fill;
            // Form15は複数ページのドラッグデータを使用
            pdfThumbnailViewer2.UsePageDragData = true;

            // サムネイル表示領域でもドロップできるようにする
            pdfThumbnailViewer2.AllowDrop = true;
            pdfThumbnailViewer2.DragEnter += Form15_DragEnter;
            pdfThumbnailViewer2.DragDrop += Form15_DragDrop;

            // サムネイルサイズの初期値
            thumbnailSizeSet.Items.AddRange(new string[] { "64", "96", "128", "160", "192", "224", "256", "320", "384", "448", "512" });
            thumbnailSizeSet.SelectedIndex = 3;
            thumbnailSizeSet.Enabled = false;


            toolStripStatusLabel1.Text = "ページの挿入または置換を行います。";


            /*
            // デバッグ用：サムネイルビューアーにイベントが届くか確認
            pdfThumbnailViewer2.DragEnter += (s, e) =>
            {
                System.Diagnostics.Debug.WriteLine(
                    "★ PdfThumbnailViewer DragEnter 発生");

                System.Diagnostics.Debug.WriteLine(
                    "FileDrop = " +
                    (e.Data?.GetDataPresent(DataFormats.FileDrop) ?? false));
            };

            pdfThumbnailViewer2.DragOver += (s, e) =>
            {
                System.Diagnostics.Debug.WriteLine(
                    "★ PdfThumbnailViewer DragOver 発生");
            };

            pdfThumbnailViewer2.DragDrop += (s, e) =>
            {
                System.Diagnostics.Debug.WriteLine(
                    "★ PdfThumbnailViewer DragDrop 発生");
            };
            */



        }

        // ============================================================
        // PDFを開くを押したとき
        // ============================================================
        private void btnOpenPdf_Click(object? sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "挿入・置換元のPDFを選択";
                ofd.Filter = "PDFファイル (*.pdf)|*.pdf";
                ofd.Multiselect = false;

                if (ofd.ShowDialog(this) != DialogResult.OK)
                    return;

                // 共通のPDF読み込み処理を呼び出す
                OpenPdf(ofd.FileName);
            }
        }


        // ============================================================
        // PDF読み込み処理
        // ボタン・ドラッグ＆ドロップ共通
        // ============================================================
        private void OpenPdf(string pdfPath)
        {
            // ファイルの存在確認
            if (!File.Exists(pdfPath))
                return;

            // PDFのパスワード・権限確認
            var result = PdfSecurityHelper.CheckPdfPermission(
                pdfPath,
                "挿入・置換元のPDFのパスワードを入力してください。",
                () => ShowPasswordDialog(
                    "挿入・置換元のPDFのパスワードを入力してください。"));

            if (!result.Success)
            {
                MessageBox.Show(
                    "PDFを開けませんでした。",
                    "確認",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // 挿入・置換元PDFには所有者権限が必要
            if (!result.IsOwner)
            {
                MessageBox.Show(
                    "このPDFは所有者パスワードで開く必要があります。",
                    "権限確認",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            PdfiumViewer.PdfDocument? newDocument = null;

            try
            {
                // 新しいPDFを読み込む
                if (string.IsNullOrEmpty(result.Password))
                {
                    newDocument = PdfiumViewer.PdfDocument.Load(pdfPath);
                }
                else
                {
                    newDocument = PdfiumViewer.PdfDocument.Load(
                        pdfPath,
                        result.Password);
                }

                // サムネイル表示を新しいPDFに切り替える
                pdfThumbnailViewer2.LoadDocument(newDocument);

                // 以前のPDFを破棄
                PdfiumViewer.PdfDocument? oldDocument = _sourceDocument;

                _sourceDocument = newDocument;
                newDocument = null;

                oldDocument?.Dispose();

                // PDF情報を保存
                _sourcePdfPath = pdfPath;
                _sourcePassword = result.Password;

                // ウィンドウタイトル
                this.Text = "挿入・置換元 - " +
                            Path.GetFileName(pdfPath);

                thumbnailSizeSet.Enabled = true;

                toolStripStatusLabel1.Text =
                    "挿入または置換を行いたいページを選択して下さい。(複数選択可)";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "PDFの読み込みに失敗しました。\n\n" + ex.Message,
                    "読み込みエラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                // 読み込みに失敗した場合の後始末
                newDocument?.Dispose();
            }
        }

        /*
        // ============================================================
        // PDFを開くを押したとき 
        // ============================================================
        private void btnOpenPdf_Click(object? sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "挿入・置換元のPDFを選択";
                ofd.Filter = "PDFファイル (*.pdf)|*.pdf";
                ofd.Multiselect = false;

                if (ofd.ShowDialog(this) != DialogResult.OK)
                    return;

                string pdfPath = ofd.FileName;

                // PDFのパスワード・権限確認
                var result = PdfSecurityHelper.CheckPdfPermission(
                    pdfPath,
                    "挿入・置換元のPDFのパスワードを入力してください。",
                    () => ShowPasswordDialog(
                        "挿入・置換元のPDFのパスワードを入力してください。"));

                if (!result.Success)
                {
                    MessageBox.Show(
                        "PDFを開けませんでした。",
                        "確認",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // 挿入・置換元PDFには所有者権限が必要
                if (!result.IsOwner)
                {
                    MessageBox.Show(
                        "このPDFは所有者パスワードで開く必要があります。",
                        "権限確認",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                PdfiumViewer.PdfDocument? newDocument = null;

                try
                {
                    // 新しいPDFを読み込む
                    if (string.IsNullOrEmpty(result.Password))
                    {
                        newDocument = PdfiumViewer.PdfDocument.Load(pdfPath);
                    }
                    else
                    {
                        newDocument = PdfiumViewer.PdfDocument.Load(
                            pdfPath,
                            result.Password);
                    }

                    // サムネイル表示を新しいPDFに切り替える
                    pdfThumbnailViewer2.LoadDocument(newDocument);

                    // 以前のPDFを破棄
                    PdfiumViewer.PdfDocument? oldDocument = _sourceDocument;

                    _sourceDocument = newDocument;
                    newDocument = null;

                    oldDocument?.Dispose();

                    // PDF情報を保存
                    _sourcePdfPath = pdfPath;
                    _sourcePassword = result.Password;

                    // ウィンドウタイトル
                    this.Text = "挿入・置換元 - " +
                                Path.GetFileName(pdfPath);

                    thumbnailSizeSet.Enabled = true;

                    toolStripStatusLabel1.Text = "挿入または置換を行いたいページを選択して下さい。(複数選択可)";


                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "PDFの読み込みに失敗しました。\n\n" + ex.Message,
                        "読み込みエラー",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                finally
                {
                    // 読み込みに失敗した場合の後始末
                    newDocument?.Dispose();
                }
            }
        }
        */

        // ============================================================
        // パスワード入力ダイアログ(Form5を呼ぶ)
        // ============================================================
        private string? ShowPasswordDialog(string message)
        {
            using (var f = new Form5(message))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    return f.Password;
                }

                return null;
            }
        }

        // ============================================================
        // Form15終了時
        // ============================================================
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            // サムネイルビューアーからPDF参照を解除
            pdfThumbnailViewer2.LoadDocument(null);

            // PDF本体を破棄
            _sourceDocument?.Dispose();
            _sourceDocument = null;

            _sourcePdfPath = null;
            _sourcePassword = null;

            base.OnFormClosed(e);
        }

        // ============================================================
        // サムネイルサイズが変更されたら
        // ============================================================
        private void thumbnailSizeSet_SelectedIndexChanged(object sender, EventArgs e)
        {
            pdfThumbnailViewer2.ThumbnailSize = int.Parse(thumbnailSizeSet.Text);
        }

        // ============================================================
        // ドラッグ中
        // PDFファイルがドロップ可能か判定
        // ============================================================
        private void Form15_DragEnter(object? sender, DragEventArgs e)
        {
            if (e.Data == null)
                return;

            if (!e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.None;
                return;
            }

            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop)!;

            // PDFファイルが含まれているか確認
            foreach (string file in files)
            {
                if (string.Equals(
                    Path.GetExtension(file),
                    ".pdf",
                    StringComparison.OrdinalIgnoreCase))
                {
                    e.Effect = DragDropEffects.Copy;
                    return;
                }
            }

            e.Effect = DragDropEffects.None;
        }


        // ============================================================
        // PDFファイルがドロップされたとき
        // ============================================================
        private void Form15_DragDrop(object? sender, DragEventArgs e)
        {
            if (e.Data == null)
                return;

            if (!e.Data.GetDataPresent(DataFormats.FileDrop))
                return;

            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop)!;

            // 最初のPDFファイルを取得
            string? pdfPath = null;

            foreach (string file in files)
            {
                if (string.Equals(
                    Path.GetExtension(file),
                    ".pdf",
                    StringComparison.OrdinalIgnoreCase))
                {
                    pdfPath = file;
                    break;
                }
            }

            if (string.IsNullOrEmpty(pdfPath))
                return;

            // 共通のPDF読み込み処理を呼び出す
            OpenPdf(pdfPath);
        }

    }
}
