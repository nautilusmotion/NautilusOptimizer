// Generador del icono de NauTilus Optimizer.
// Dibuja el logo (cuadrado rojo redondeado con "N" blanca) en varios tamanos
// y los empaqueta en un .ico (entradas PNG). Tambien exporta un PNG de 256px.
//
// Uso:  IconGen.exe <salida.ico> <salida.png>

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace IconGen
{
    public static class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            string icoPath = args.Length > 0 ? args[0] : "appicon.ico";
            string pngPath = args.Length > 1 ? args[1] : "appicon.png";

            int[] sizes = new int[] { 256, 128, 64, 48, 32, 24, 16 };
            var pngs = new List<byte[]>();
            foreach (int s in sizes)
                pngs.Add(RenderPng(s));

            WriteIco(icoPath, sizes, pngs);
            File.WriteAllBytes(pngPath, pngs[0]);
            Console.WriteLine("Icono generado: " + icoPath);
        }

        private static byte[] RenderPng(int s)
        {
            var dv = new DrawingVisual();
            using (DrawingContext dc = dv.RenderOpen())
            {
                double margin = s * 0.045;
                double radius = s * 0.225;
                var rect = new Rect(margin, margin, s - 2 * margin, s - 2 * margin);

                var grad = new LinearGradientBrush(
                    (Color)ColorConverter.ConvertFromString("#FF3742"),
                    (Color)ColorConverter.ConvertFromString("#B70D16"),
                    new Point(0.15, 0), new Point(0.85, 1));
                dc.DrawRoundedRectangle(grad, null, rect, radius, radius);

                var tf = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
#pragma warning disable 0618
                var ft = new FormattedText("N", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, tf, s * 0.6, Brushes.White);
#pragma warning restore 0618
                double x = (s - ft.Width) / 2.0;
                double y = (s - ft.Height) / 2.0;
                dc.DrawText(ft, new Point(x, y));
            }

            var rtb = new RenderTargetBitmap(s, s, 96, 96, PixelFormats.Pbgra32);
            rtb.Render(dv);
            var enc = new PngBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(rtb));
            using (var ms = new MemoryStream())
            {
                enc.Save(ms);
                return ms.ToArray();
            }
        }

        private static void WriteIco(string path, int[] sizes, List<byte[]> pngs)
        {
            using (var fs = new FileStream(path, FileMode.Create))
            using (var bw = new BinaryWriter(fs))
            {
                bw.Write((short)0);            // reservado
                bw.Write((short)1);            // tipo = icono
                bw.Write((short)sizes.Length); // numero de imagenes

                int offset = 6 + 16 * sizes.Length;
                for (int i = 0; i < sizes.Length; i++)
                {
                    int s = sizes[i];
                    bw.Write((byte)(s >= 256 ? 0 : s)); // ancho (0 = 256)
                    bw.Write((byte)(s >= 256 ? 0 : s)); // alto  (0 = 256)
                    bw.Write((byte)0);                  // colores de paleta
                    bw.Write((byte)0);                  // reservado
                    bw.Write((short)1);                 // planos
                    bw.Write((short)32);                // bits por pixel
                    bw.Write(pngs[i].Length);           // tamano de la imagen
                    bw.Write(offset);                   // desplazamiento
                    offset += pngs[i].Length;
                }
                foreach (byte[] p in pngs)
                    bw.Write(p);
            }
        }
    }
}
