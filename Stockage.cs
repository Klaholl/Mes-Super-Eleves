using System.IO;
using System.Text;
using System.Text.Json;

namespace GestionClasse;

// Tout est enregistré dans un seul fichier local (SQLite viendra ensuite)
public class Stockage
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    private readonly string _fichier = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "GestionClasse", "classes.json");

    public List<Classe> Charger() =>
        File.Exists(_fichier)
            ? JsonSerializer.Deserialize<List<Classe>>(File.ReadAllText(_fichier), Options) ?? new()
            : new();

    public void Enregistrer(List<Classe> classes)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_fichier)!);
        // Fichier temporaire : une coupure ne détruit pas l'ancienne sauvegarde
        File.WriteAllText(_fichier + ".tmp", JsonSerializer.Serialize(classes, Options));
        File.Move(_fichier + ".tmp", _fichier, overwrite: true);
    }

    private string FichierEvaluations => Path.Combine(Path.GetDirectoryName(_fichier)!, "evaluations.json");

    public List<Evaluation> ChargerEvaluations() =>
        File.Exists(FichierEvaluations)
            ? JsonSerializer.Deserialize<List<Evaluation>>(File.ReadAllText(FichierEvaluations), Options) ?? new()
            : new();

    public void EnregistrerEvaluations(List<Evaluation> evaluations)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_fichier)!);
        File.WriteAllText(FichierEvaluations + ".tmp", JsonSerializer.Serialize(evaluations, Options));
        File.Move(FichierEvaluations + ".tmp", FichierEvaluations, overwrite: true);
    }

    // 1re étape : comparer le fichier à l'existant, sans rien modifier
    public Import Analyser(List<Classe> classes, string json)
    {
        var importee = JsonSerializer.Deserialize<Classe>(json, Options);
        if (importee is null || string.IsNullOrWhiteSpace(importee.Nom))
            throw new JsonException("Ce fichier ne contient pas de classe.");

        var existante = classes.FirstOrDefault(c => Cle(c.Nom) == Cle(importee.Nom));
        var import = new Import(importee, existante);
        if (existante is null) return import;

        var restants = existante.Eleves.ToList(); // élèves pas encore retrouvés
        var aChercher = new List<Eleve>();

        // Correspondances exactes d'abord
        foreach (var recu in importee.Eleves)
        {
            var connu = restants.FirstOrDefault(e => e.TexteOriginal == recu.TexteOriginal);
            if (connu is null) aChercher.Add(recu);
            else Associer(connu, recu);
        }
        // Puis même nom et prénom, sans tenir compte des accents, majuscules et tirets
        foreach (var recu in aChercher)
        {
            var connu = restants.FirstOrDefault(e => Cle(e.Nom + e.Prenom) == Cle(recu.Nom + recu.Prenom));
            if (connu is null) import.Nouveaux.Add(recu);
            else Associer(connu, recu);
        }
        import.Absents.AddRange(restants);
        return import;

        void Associer(Eleve connu, Eleve recu)
        {
            restants.Remove(connu);
            var photoChangee = recu.Photo is not null && recu.Photo != connu.Photo;
            if (photoChangee || recu.TexteOriginal != connu.TexteOriginal)
                import.Modifies.Add((connu, recu));
        }
    }

    // 2e étape : appliquer, après confirmation. Genre, identifiant et plans sont conservés.
    public Classe Appliquer(List<Classe> classes, Import import)
    {
        var classe = import.Existante ?? import.Importee;
        if (import.Existante is null) classes.Add(classe);

        foreach (var (connu, recu) in import.Modifies)
        {
            connu.Photo = recu.Photo ?? connu.Photo;
            // Le nom n'est remplacé que s'il a changé dans Pronote
            if (connu.TexteOriginal != recu.TexteOriginal)
                (connu.Nom, connu.Prenom, connu.TexteOriginal) = (recu.Nom, recu.Prenom, recu.TexteOriginal);
        }
        classe.Eleves.AddRange(import.Nouveaux);
        Enregistrer(classes);
        return classe;
    }

    // "Léa-Marie" et "LEA MARIE" donnent la même clé
    private static string Cle(string texte) => new(texte
        .Normalize(NormalizationForm.FormD)
        .Where(char.IsLetterOrDigit) // retire aussi les accents, séparés par FormD
        .Select(char.ToLowerInvariant)
        .ToArray());
}

public record Import(Classe Importee, Classe? Existante)
{
    public List<Eleve> Nouveaux { get; } = new();
    public List<(Eleve Connu, Eleve Recu)> Modifies { get; } = new();
    public List<Eleve> Absents { get; } = new();
}