namespace GestionClasse;

public enum Genre { NonPrecise, Fille, Garcon }
public enum FormatNom { PrenomInitiale, Prenom, PrenomNom, Nom }

public class Eleve
{
    public string Nom { get; set; } = "";
    public string Prenom { get; set; } = "";
    public string TexteOriginal { get; set; } = ""; // sert à reconnaître l'élève au réimport
    public string? Photo { get; set; }              // data:image/...;base64,...
    public Genre Genre { get; set; }
    public Dictionary<Guid, Dictionary<Guid, string>> Notes { get; set; } = new(); // évaluation -> critère -> niveau
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Afficher(FormatNom format) => format switch
    {
        FormatNom.Prenom => Prenom,
        FormatNom.PrenomNom => $"{Prenom} {Nom}",
        FormatNom.Nom => Nom.Length > 0 ? Nom : Prenom,
        _ => NomCourt
    };

    // Silhouette affichée quand l'élève n'a pas de photo
    private const string Silhouette = "data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 60 76'%3E%3Crect width='60' height='76' fill='%23eee'/%3E%3Ccircle cx='30' cy='28' r='14' fill='%23bbb'/%3E%3Cpath d='M6 76c0-36 48-36 48 0' fill='%23bbb'/%3E%3C/svg%3E";

    [System.Text.Json.Serialization.JsonIgnore]
    public string Image => Photo ?? Silhouette;

    public string NomCourt => Nom.Length > 0 ? $"{Prenom} {Nom[0]}." : Prenom;
}

public class Classe
{
    public string Nom { get; set; } = "";
    public List<Eleve> Eleves { get; set; } = new();
    public List<Plan> Plans { get; set; } = new();

    public static readonly string[] Niveaux = { "6e", "5e", "4e", "3e", "Autre" };

    // Tant que rien n'est choisi, le niveau est déduit du nom ("6e A" -> "6e")
    private string? _niveau;
    public string Niveau
    {
        get => _niveau ?? Niveaux.FirstOrDefault(n => Nom.TrimStart().StartsWith(n[0])) ?? "Autre";
        set => _niveau = value;
    }

    // La propriété JSON s'appelle "classe" dans le fichier de l'extension
    [System.Text.Json.Serialization.JsonPropertyName("classe")]
    public string NomImporte { set => Nom = value; }
}

public class Plan
{
    public string Nom { get; set; } = "";
    public DateTime Modifie { get; set; }
    public List<Place> Places { get; set; } = new();
    public int Largeur { get; set; } = 1000;
    public int Hauteur { get; set; } = 650;
    public int Taille { get; set; } = 100; // taille des vignettes en %
    public FormatNom Noms { get; set; }
    public bool Photos { get; set; } = true;
    public List<Courbe> Courbes { get; set; } = new();
}

public class Place
{
    public Guid EleveId { get; set; }
    public int Groupe { get; set; } = -1; // rangée, îlot ou arc ; -1 = élève libre
    public int X { get; set; } // pixels depuis le bord gauche de la salle
    public int Y { get; set; } // pixels depuis le haut (le tableau)
}

// Un arc : trois points (début, milieu, fin) = x0,y0,x1,y1,x2,y2
public class Courbe
{
    public int Groupe { get; set; }
    public int[] Points { get; set; } = new int[6];
}
