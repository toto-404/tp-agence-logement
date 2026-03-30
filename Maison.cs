class Maison : Logement
{
    protected int surfaceJardin;

    public Maison (string reference, string adresse, int surface, double loyerBase, bool disponible, int surfaceJardin) :base(reference, adresse, surface, loyerBase, disponible)
    {
        this.surfaceJardin = surfaceJardin;
    }

    public override void Afficher()
    {
        base.Afficher();
        Console.WriteLine($"Surface Jardin: {surfaceJardin}");
    }
    public override double CalculerLoyer()
    {
        return base.CalculerLoyer();
    }
}