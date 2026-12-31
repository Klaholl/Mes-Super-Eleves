namespace GestionClasse;

public class Acquisition
{
    public string Code { get; set; } = "";
    public string Nom { get; set; } = "";
    public bool Coche { get; set; }
    public double Points { get; set; }
}

public class Critere
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nom { get; set; } = "";
    public string Description { get; set; } = "";
    public double Coefficient { get; set; } = 1;
    public Dictionary<string, string> Textes { get; set; } = new(); // code du niveau -> descripteur
}

public class Evaluation
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Titre { get; set; } = "";
    public string Niveau { get; set; } = "6e";
    public string Competence { get; set; } = "";
    public bool AvecDescription { get; set; }
    public List<Critere> Criteres { get; set; } = new() { new Critere() };
    public List<Acquisition> Acquisitions { get; set; } = new();

    public IEnumerable<Acquisition> Cochees => Acquisitions.Where(a => a.Coche);
    public double Maximum => Cochees.Any() ? Criteres.Sum(c => c.Coefficient * Cochees.Max(a => a.Points)) : 0;

    public static Evaluation Nouvelle(string niveau)
    {
        var e = new Evaluation { Niveau = niveau };
        foreach (var (code, nom) in new[] { ("NA", "Non acquis"), ("DA", "Début d’acquisition"), ("EC", "En cours d’acquisition"),
                     ("AC", "Acquis fragile"), ("PA", "Presque acquis"), ("A", "Acquis"), ("A+", "Acquis expert") })
            e.Acquisitions.Add(new Acquisition { Code = code, Nom = nom, Coche = code is "NA" or "EC" or "A" });
        e.Renumeroter();
        return e;
    }

    // 0 pour le niveau le plus faible, puis +1
    public void Renumeroter()
    {
        var i = 0;
        foreach (var a in Cochees) a.Points = i++;
    }

    // Note d'un élève et nombre de critères évalués
    public (double Points, int Evalues) Noter(Eleve eleve)
    {
        double total = 0;
        var evalues = 0;
        if (eleve.Notes.TryGetValue(Id, out var choix))
            foreach (var c in Criteres)
                if (choix.TryGetValue(c.Id, out var code) && Cochees.FirstOrDefault(x => x.Code == code) is { } a)
                {
                    total += c.Coefficient * a.Points;
                    evalues++;
                }
        return (total, evalues);
    }
}
