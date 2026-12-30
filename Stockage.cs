using System.IO;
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

    // Crée la classe, ou ajoute seulement les nouveaux élèves si elle existe déjà
    public Classe Importer(List<Classe> classes, string json)
    {
        var importee = JsonSerializer.Deserialize<Classe>(json, Options);
        if (importee is null || string.IsNullOrWhiteSpace(importee.Nom))
            throw new JsonException("Ce fichier ne contient pas de classe.");

        var existante = classes.FirstOrDefault(c => c.Nom == importee.Nom);
        if (existante is null)
        {
            classes.Add(existante = importee);
        }
        else
        {
            foreach (var eleve in importee.Eleves)
            {
                var connu = existante.Eleves.FirstOrDefault(e => e.TexteOriginal == eleve.TexteOriginal);
                if (connu is null) existante.Eleves.Add(eleve);
                else connu.Photo = eleve.Photo ?? connu.Photo; // vos corrections sont conservées
            }
        }
        Enregistrer(classes);
        return existante;
    }
}
