class Logement
{
    private protected string reference{get;set;}
    private protected string adresse{get;set;}
    private protected int surface{get;set;}
    private protected double loyerBase;
    private protected bool disponible{get;set;}

    //ver

    //constructeur; tout attributs

    public Logement (string refer, string addr, int surface, double loyerBase, bool dispo)
    {
        this.reference = refer;
        this.adresse = addr;
        this.surface = surface;
        this.loyerBase = loyerBase;
        this.disponible = dispo;
    }

    //les méthodes
    public void Afficher()
    {
        Console.WriteLine($"Réference loyer: {reference}\nAdresse: {adresse}\nSurface: {surface}\nLoyer de base: {loyerBase}\n Disponibilté: {disponible}");
        
    }
    public void CalculerLoyer()
    {
        
    }

    

    
}