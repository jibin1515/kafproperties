using System.Text;
using Kafproperties.Application.DTOs.Social;

namespace Kafproperties.Application.Helpers
{
    public static class SocialImageHelper
    {
        public const int RecommendedWidth = 1200;
        public const int RecommendedHeight = 630;
        public const int MinWidth = 600;
        public const double Ratio = 1200d / 630d;
        public const double RatioTolerance = 0.05;
        public const long WarnBytes = 600 * 1024;
        public const long MaxBytes = 5 * 1024 * 1024;

        public const string Requirement = "JPG or PNG, 1200 × 630 px (ratio 1.91 : 1), under 600 KB (5 MB max)";

        public static (int Width, int Height, string Extension) ReadDimensions(Stream stream)
        {
            if (stream.CanSeek) stream.Position = 0;
            using var reader = new BinaryReader(stream, Encoding.Default, leaveOpen: true);
            var bytes = new byte[Math.Min(stream.Length, 65536)];
            var read = reader.Read(bytes, 0, bytes.Length);
            if (stream.CanSeek) stream.Position = 0;

            if (read < 10) return (0, 0, string.Empty);

            if (bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47 &&
                bytes[4] == 0x0D && bytes[5] == 0x0A && bytes[6] == 0x1A && bytes[7] == 0x0A)
            {
                if (read >= 24)
                {
                    int width = (bytes[16] << 24) | (bytes[17] << 16) | (bytes[18] << 8) | bytes[19];
                    int height = (bytes[20] << 24) | (bytes[21] << 16) | (bytes[22] << 8) | bytes[23];
                    return (width, height, ".png");
                }
            }

            if (bytes[0] == 0xFF && bytes[1] == 0xD8)
            {
                int pos = 2;
                while (pos + 4 < read)
                {
                    if (bytes[pos] != 0xFF)
                    {
                        pos++;
                        continue;
                    }

                    byte marker = bytes[pos + 1];
                    if (marker == 0xFF || marker == 0x00 || (marker >= 0xD0 && marker <= 0xD7))
                    {
                        pos += 2;
                        continue;
                    }

                    if (marker == 0xD9 || marker == 0xDA) break;
                    if (pos + 3 >= read) break;

                    int length = (bytes[pos + 2] << 8) | bytes[pos + 3];
                    if ((marker >= 0xC0 && marker <= 0xC3) || (marker >= 0xC5 && marker <= 0xC7) ||
                        (marker >= 0xC9 && marker <= 0xCB) || (marker >= 0xCD && marker <= 0xCF))
                    {
                        if (pos + 8 < read)
                        {
                            int height = (bytes[pos + 5] << 8) | bytes[pos + 6];
                            int width = (bytes[pos + 7] << 8) | bytes[pos + 8];
                            return (width, height, ".jpg");
                        }
                    }

                    pos += 2 + length;
                }
                return (0, 0, ".jpg");
            }

            return (0, 0, string.Empty);
        }

        public static SocialImageCheck Validate(int width, int height, long bytes, string extension)
        {
            var errors = new List<string>();
            var warnings = new List<string>();

            if (string.IsNullOrEmpty(extension))
            {
                errors.Add("The file is not a supported image. Use a JPG or PNG image.");
            }

            if (width > 0 && height > 0)
            {
                double ratio = (double)width / height;
                if (Math.Abs(ratio - Ratio) / Ratio > RatioTolerance)
                {
                    errors.Add($"The image is {width} × {height} px (ratio {ratio:0.00} : 1). It must be 1.91 : 1, for example {RecommendedWidth} × {RecommendedHeight} px.");
                }
                else if (width < MinWidth)
                {
                    errors.Add($"The image is only {width} px wide. The minimum width is {MinWidth} px (recommended {RecommendedWidth} × {RecommendedHeight} px).");
                }
                else if (width < RecommendedWidth)
                {
                    warnings.Add($"The image is {width} × {height} px. It works, though {RecommendedWidth} × {RecommendedHeight} px renders sharper on high-DPI screens.");
                }
            }

            if (bytes > MaxBytes)
            {
                errors.Add($"The file is {bytes / 1024 / 1024.0:0.0} MB. The maximum limit is 5 MB.");
            }
            else if (bytes > WarnBytes)
            {
                warnings.Add($"The file is {bytes / 1024} KB. WhatsApp may ignore preview images above 600 KB; consider compressing it.");
            }

            return new SocialImageCheck(width, height, bytes, errors, warnings, extension);
        }
    }
}
