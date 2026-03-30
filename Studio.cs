class Studio : Logement
{
    protected private bool meuble;
        public Studio(string reference, string adresse, int surface, double loyerBase, bool disponible, bool meuble) :base(reference, adresse, surface, loyerBase, disponible)
    {
        this.meuble = meuble;
    }

    public override void Afficher()
    {
        base.Afficher();
        Console.WriteLine($"Studio Meublé: {meuble}");

    }
    public override double CalculerLoyer()
    {
        return base.CalculerLoyer();
    }


}