using System.ComponentModel.DataAnnotations;

namespace Prova.Models
{
    public class Tabella
    {
        // sono l'astrazione delle tabelle del db
        public int Id { get; set; }
        [Range(1, 100, ErrorMessage = "Error on amount")]
        public string Amount { get; set; }
    }
}
