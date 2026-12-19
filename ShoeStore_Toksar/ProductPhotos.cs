using System;
using System.IO;
using System.Linq;
using System.Windows.Media.Imaging;

namespace ShoeStore_Toksar
{
    public partial class Products
    {
        public BitmapSource PhotoImage => ProductPhotos.Load(Photo);
    }

    internal static class ProductPhotos
    {
        // При запуске из Visual Studio фотографии остаются рядом с исходниками.
        public static string Folder
        {
            get
            {
                string root = AppDomain.CurrentDomain.BaseDirectory;
                string project = Path.GetFullPath(Path.Combine(root, @"..\.."));
                return Path.Combine(File.Exists(Path.Combine(project, "ShoeStore_Toksar.csproj")) ? project : root, "Images");
            }
        }

        public static BitmapSource Load(string path)
        {
            try
            {
                if (!File.Exists(path) && !string.IsNullOrEmpty(path))
                    path = Path.Combine(Folder, Path.GetFileName(path));
                if (File.Exists(path)) return Read(path);
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
            return new BitmapImage(new Uri("pack://application:,,,/ShoeStore_Toksar;component/Resources/picture.png"));
        }

        public static BitmapSource Read(string path)
        {
            using (var stream = File.OpenRead(path))
            {
                var image = BitmapFrame.Create(stream, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
                image.Freeze();
                return image;
            }
        }

        public static string Save(BitmapSource image)
        {
            Directory.CreateDirectory(Folder);
            string path = Path.Combine(Folder, "upload_" + Guid.NewGuid().ToString("N") + ".png");
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(image));
            using (var stream = File.Create(path)) encoder.Save(stream);
            return path;
        }

        public static void RemoveUnused(string path)
        {
            try
            {
                if (string.IsNullOrEmpty(path) || !File.Exists(path) ||
                    !string.Equals(Path.GetDirectoryName(Path.GetFullPath(path)), Folder, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(Path.GetFileName(path), "picture.png", StringComparison.OrdinalIgnoreCase)) return;
                using (var db = ShoeStore_ToxarEntities.GetContext())
                    if (!db.Products.Any(p => p.Photo == path)) File.Delete(path);
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
        }
    }
}