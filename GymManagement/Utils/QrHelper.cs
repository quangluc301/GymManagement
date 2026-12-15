using QRCoder;

namespace GymManagement.Utils
{
    public static class QrHelper
    {
        public static Bitmap TaoAnhQr(string maHV, int pixelsPerModule = 10)
        {
            using var qrGenerator = new QRCodeGenerator();
            using var qrData = qrGenerator.CreateQrCode(maHV.Trim(), QRCodeGenerator.ECCLevel.Q);
            using var qrCode = new QRCode(qrData);
            return qrCode.GetGraphic(pixelsPerModule);
        }

        public static Bitmap TaoTheHoiVien(string maHV, string hoTen)
        {
            using var qrBitmap = TaoAnhQr(maHV, 8);
            int width = 320;
            int height = 390;
            var card = new Bitmap(width, height);

            using var g = Graphics.FromImage(card);
            g.Clear(Color.White);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using var borderPen = new Pen(Color.FromArgb(37, 99, 235), 4);
            g.DrawRectangle(borderPen, 2, 2, width - 5, height - 5);

            using var titleFont = new Font("Segoe UI", 13F, FontStyle.Bold);
            using var nameFont = new Font("Segoe UI", 12F, FontStyle.Bold);
            using var codeFont = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            using var blueBrush = new SolidBrush(Color.FromArgb(37, 99, 235));
            using var darkBrush = new SolidBrush(Color.FromArgb(15, 23, 42));

            var centerFormat = new StringFormat { Alignment = StringAlignment.Center };
            g.DrawString("THẺ HỘI VIÊN GYM", titleFont, blueBrush, width / 2f, 18, centerFormat);

            int qrSize = 230;
            g.DrawImage(qrBitmap, (width - qrSize) / 2, 55, qrSize, qrSize);

            g.DrawString(hoTen.ToUpper(), nameFont, darkBrush, width / 2f, 300, centerFormat);
            g.DrawString($"Mã HV: {maHV}", codeFont, darkBrush, width / 2f, 332, centerFormat);

            return card;
        }
    }
}