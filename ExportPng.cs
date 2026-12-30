using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace GestionClasse;

// Redessine le plan avec WPF : aucune bibliothèque supplémentaire
public static class ExportPng
{
    public static async Task<bool> Exporter(Classe classe, Plan plan, bool vueProf)
    {
        // La boîte de dialogue s'ouvre après la fin de l'événement du navigateur
        return await System.Windows.Application.Current.Dispatcher.InvokeAsync(() =>
        {
            var dialogue = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "Image PNG|*.png",
                FileName = string.Concat($"{classe.Nom} - {plan.Nom}".Split(Path.GetInvalidFileNameChars())) + ".png"
            };
            if (dialogue.ShowDialog() != true) return false;

            var image = new RenderTargetBitmap(plan.Largeur * 2, plan.Hauteur * 2, 192, 192, PixelFormats.Pbgra32);
            image.Render(Dessiner(classe, plan, vueProf));
            var png = new PngBitmapEncoder();
            png.Frames.Add(BitmapFrame.Create(image));
            using var flux = File.Create(dialogue.FileName);
            png.Save(flux);
            return true;
        }, DispatcherPriority.Background);
    }

    private static DrawingVisual Dessiner(Classe classe, Plan plan, bool vueProf)
    {
        var visuel = new DrawingVisual();
        using var dc = visuel.RenderOpen();
        dc.DrawRectangle(Brushes.White, null, new Rect(0, 0, plan.Largeur, plan.Hauteur));

        var tableau = new Rect(plan.Largeur / 2 - 150, vueProf ? plan.Hauteur - 24 : 0, 300, 24);
        dc.DrawRectangle(Brushes.MidnightBlue, null, tableau);
        Ecrire(dc, "Tableau", tableau.X, tableau.Y + 3, 300, 13, Brushes.White);

        var e = plan.Taille / 100.0;
        double w = 90 * e, h = 110 * e;
        foreach (var place in plan.Places)
        {
            var eleve = classe.Eleves.FirstOrDefault(x => x.Id == place.EleveId);
            if (eleve is null) continue;
            var x = vueProf ? plan.Largeur - w - place.X : place.X;
            var y = vueProf ? plan.Hauteur - h - place.Y : place.Y;

            var photo = plan.Photos ? Lire(eleve.Photo) : null;
            if (photo is not null) dc.DrawImage(photo, new Rect(x + 15 * e, y, 60 * e, 76 * e));
            Ecrire(dc, eleve.Afficher(plan.Noms), x, y + (plan.Photos ? 80 : 45) * e, w, 13 * e, Brushes.Black);
        }
        return visuel;
    }

    private static void Ecrire(DrawingContext dc, string texte, double x, double y, double largeur, double taille, Brush couleur)
    {
        var t = new FormattedText(texte, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
            new Typeface("Segoe UI"), taille, couleur, 1.0)
        { MaxTextWidth = largeur, TextAlignment = TextAlignment.Center };
        dc.DrawText(t, new Point(x, y));
    }

    private static BitmapImage? Lire(string? dataUrl)
    {
        if (dataUrl is null) return null;
        try
        {
            var image = new BitmapImage();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.StreamSource = new MemoryStream(Convert.FromBase64String(dataUrl[(dataUrl.IndexOf(',') + 1)..]));
            image.EndInit();
            return image;
        }
        catch { return null; } // photo illisible : seul le nom est dessiné
    }
}
