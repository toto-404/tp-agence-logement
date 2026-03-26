namespace tp_agence_logement;

class Program
{
    static void Main(string[] args)
    {
        Logement logementValide = new Logement("L1", "1 rue Exemple", 30, 400, true);
        logementValide.Afficher();
        Console.WriteLine($"Loyer calculé: {logementValide.CalculerLoyer()} €");

        // Cas invalide : surface <= 0 (provoquera une exception à l'exécution)
        Logement logementInvalide = new Logement("L2", "2 rue Exemple", 0, 300, true);
        logementInvalide.Afficher();

        // Cas invalide : loyer négatif (provoquera une exception à l'exécution)
        Logement logementInvalide2 = new Logement("L3", "3 rue Exemple", 20, -50, true);
        logementInvalide2.Afficher();
    }
}
