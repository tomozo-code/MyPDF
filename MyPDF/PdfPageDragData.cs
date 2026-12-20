using System;
using System.Collections.Generic;
using System.Text;

// ==============================
// Form15とForm1の両方から参照できるように
// ドラッグデータを保持するためのクラス
// ==============================

namespace MyPDF
{
    public class PdfPageDragData
    {
        // ドラッグ元のサムネイルビューアー
        public PdfThumbnailViewer SourceViewer { get; }

        // 選択されているページ番号（0始まり）
        public List<int> PageIndices { get; }

        public PdfPageDragData(
            PdfThumbnailViewer sourceViewer,
            IEnumerable<int> pageIndices)
        {
            SourceViewer = sourceViewer;
            PageIndices = new List<int>(pageIndices);
        }

        public class PdfPagesDroppedEventArgs : EventArgs
        {
            public PdfPageDragData DragData { get; }

            public int TargetIndex { get; }

            public bool Before { get; }

            // true：置換、false：挿入
            public bool IsReplace { get; }

            public PdfPagesDroppedEventArgs(
                PdfPageDragData dragData,
                int targetIndex,
                bool before,
                bool isReplace)
            {
                DragData = dragData;
                TargetIndex = targetIndex;
                Before = before;
                IsReplace = isReplace;
            }
        }

        /*
        public class PdfPagesDroppedEventArgs : EventArgs
        {
            public PdfPageDragData DragData { get; }

            // ドロップ先のページ（0始まり）
            public int TargetIndex { get; }

            // trueなら対象ページの前、falseなら後
            public bool Before { get; }

            public PdfPagesDroppedEventArgs(
                PdfPageDragData dragData,
                int targetIndex,
                bool before)
            {
                DragData = dragData;
                TargetIndex = targetIndex;
                Before = before;
            }
        }
        */

    }



}
