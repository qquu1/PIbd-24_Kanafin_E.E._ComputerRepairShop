using PdfSharp.Fonts;
using System;
using System.IO;

namespace ComputerRepairShop.Builders
{
    public class WindowsFontResolver : IFontResolver
    {
        public byte[]? GetFont(string faceName)
        {
            var fontsFolder = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
            var filePath = Path.Combine(fontsFolder, faceName);

            return File.Exists(filePath) ? File.ReadAllBytes(filePath) : null;
        }

        public FontResolverInfo? ResolveTypeface(string familyName, bool isBold, bool isItalic)
        {
            // Для простоты и надежности отдаем Arial (он всегда есть в Windows и поддерживает кириллицу)
            // либо Segoe UI, если указан он
            string name = familyName.ToLower();

            if (name.Contains("segoe"))
            {
                if (isBold && isItalic) return new FontResolverInfo("segoeuiz.ttf");
                if (isBold) return new FontResolverInfo("segoeuib.ttf");
                if (isItalic) return new FontResolverInfo("segoeuii.ttf");
                return new FontResolverInfo("segoeui.ttf");
            }

            // По умолчанию возвращаем Arial (в том числе для резервного Courier New)
            if (isBold && isItalic) return new FontResolverInfo("arialbi.ttf");
            if (isBold) return new FontResolverInfo("arialbd.ttf");
            if (isItalic) return new FontResolverInfo("ariali.ttf");
            return new FontResolverInfo("arial.ttf");
        }
    }
}
