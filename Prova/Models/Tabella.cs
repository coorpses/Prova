namespace Prova.Models
{
    public class Tabella
    {
        // sono l'astrazione delle tabelle del db
        public int Id { get; set; }
        public required string Name { get; set; }
    }
}
