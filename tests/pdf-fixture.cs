using System;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace CV_Analyser.Tests
{
    internal static class PdfFixture
    {
        public static void Write(string path, string content)
        {
            Save(path, (graphics, font) =>
            {
                if (content == null)
                {
                    graphics.DrawRectangle(XPens.Black, 40, 40, 180, 60);
                    return;
                }

                string[] lines = content.Replace("\r\n", "\n").Split('\n');
                for (int row = 0; row < lines.Length; row++)
                {
                    graphics.DrawString(lines[row], font, XBrushes.Black, 50, 60 + 16 * row);
                }
            });
        }

        public static void WriteColumns(string path, string[] left, string[] right,
            double secondColumnOffset = 0)
        {
            Save(path, (graphics, font) =>
            {
                for (int row = 0; row < Math.Max(left.Length, right.Length); row++)
                {
                    if (row < left.Length)
                        graphics.DrawString(left[row], font, XBrushes.Black, 50, 60 + 16 * row);
                    if (row < right.Length)
                        graphics.DrawString(right[row], font, XBrushes.Black, 325, 60 + 16 * row + secondColumnOffset);
                }
            });
        }

        private static void Save(string path, Action<XGraphics, XFont> draw)
        {
            using (var document = new PdfDocument())
            {
                var page = document.AddPage();
                using (var graphics = XGraphics.FromPdfPage(page))
                {
                    var font = new XFont("Arial", 12, XFontStyleEx.Regular,
                        new XPdfFontOptions(PdfFontEncoding.Unicode));
                    draw(graphics, font);
                }
                document.Save(path);
            }
        }
    }
}
