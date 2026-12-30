namespace GestionClasse;

// Une disposition de référence est un calcul : n élèves -> n positions (coin haut gauche).
// Salle de L x H pixels, vignettes de w x h, tableau en haut.
public static class Dispositions
{
    private const int Marge = 30;

    public static List<(int X, int Y, int G)> Frontal(int n, int parRangee, int L, int w, int h)
    {
        var positions = new List<(int, int, int)>();
        for (var i = 0; i < n; i++)
        {
            var rangee = i / parRangee;
            var dansRangee = Math.Min(parRangee, n - rangee * parRangee);
            var pas = Math.Min(w + 20, L / parRangee);
            var gauche = (L - ((dansRangee - 1) * pas + w)) / 2; // rangée centrée
            positions.Add((gauche + i % parRangee * pas, Marge + 10 + rangee * (h + 15), rangee));
        }
        return positions;
    }

    public static List<(int X, int Y, int G)> Ilots(int n, int parIlot, int L, int w, int h)
    {
        var positions = new List<(int, int, int)>();
        if (n == 0) return positions;
        var nbIlots = (n + parIlot - 1) / parIlot;
        var largeur = 2 * w + 4;
        var hauteur = (parIlot + 1) / 2 * (h + 4);
        var colonnes = Math.Clamp((L + 40) / (largeur + 40), 1, nbIlots);
        var gauche = (L - (colonnes * (largeur + 40) - 40)) / 2;
        for (var ilot = 0; ilot < nbIlots; ilot++)
        {
            // Effectifs équilibrés : 26 élèves par 4 -> des îlots de 4 et de 3
            var taille = n / nbIlots + (ilot < n % nbIlots ? 1 : 0);
            var x = gauche + ilot % colonnes * (largeur + 40);
            var y = Marge + 10 + ilot / colonnes * (hauteur + 30);
            for (var i = 0; i < taille; i++)
                positions.Add((x + i % 2 * (w + 4), y + i / 2 * (h + 4), ilot));
        }
        return positions;
    }

    public static List<(int X, int Y, int G)> Arcs(int n, int nbArcs, int L, int H, int w, int h)
    {
        // Demi-ellipses concentriques ouvertes vers le tableau, de l'extérieur vers l'intérieur
        var rayons = Enumerable.Range(0, nbArcs)
            .Select(a => (X: (L - w) / 2 - a * (w + 15), Y: H - 2 * Marge - h - a * (h + 10)))
            .Where(r => r.X > w && r.Y > 0)
            .ToList();
        if (rayons.Count == 0) rayons.Add(((L - w) / 2, Math.Max(0, H - 2 * Marge - h)));

        var positions = new List<(int, int, int)>();
        var longueur = (double)rayons.Sum(r => r.X + r.Y);
        var restants = n;
        var arc = -1;
        foreach (var (rx, ry) in rayons)
        {
            arc++;
            // Plus un arc est long, plus il reçoit d'élèves
            var nb = Math.Min(restants, (int)Math.Ceiling(restants * (rx + ry) / longueur));
            longueur -= rx + ry;
            restants -= nb;
            for (var i = 0; i < nb; i++)
            {
                var angle = nb == 1 ? Math.PI / 2 : Math.PI * i / (nb - 1);
                positions.Add(((int)((L - w) / 2 + rx * Math.Cos(angle)), (int)(Marge + ry * Math.Sin(angle)), arc));
            }
        }
        return positions;
    }

    // Répartit n points à intervalles réguliers sur la courbe passant par les trois points
    public static List<(int X, int Y)> SurCourbe(int[] p, int n)
    {
        // Point de contrôle d'une courbe de Bézier qui passe par le milieu choisi
        double cx = 2 * p[2] - (p[0] + p[4]) / 2.0, cy = 2 * p[3] - (p[1] + p[5]) / 2.0;
        var trace = Enumerable.Range(0, 101).Select(i =>
        {
            double t = i / 100.0, u = 1 - t;
            return (X: u * u * p[0] + 2 * u * t * cx + t * t * p[4],
                    Y: u * u * p[1] + 2 * u * t * cy + t * t * p[5]);
        }).ToList();

        var longueurs = new double[101];
        for (var i = 1; i < 101; i++)
            longueurs[i] = longueurs[i - 1] + Math.Sqrt(
                Math.Pow(trace[i].X - trace[i - 1].X, 2) + Math.Pow(trace[i].Y - trace[i - 1].Y, 2));

        return Enumerable.Range(0, n).Select(k =>
        {
            var cible = longueurs[100] * (n == 1 ? 0.5 : (double)k / (n - 1));
            var i = Array.FindIndex(longueurs, l => l >= cible - 0.001);
            var point = trace[Math.Max(i, 0)];
            return ((int)point.X, (int)point.Y);
        }).ToList();
    }
}
