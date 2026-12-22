using Microsoft.AspNetCore.Identity;

namespace TatooDom.Api.Models
{
    public class Utilisateurs
    {
        public int Id { get; set; }
        public string Nom { get; set; } = "";   
        public string Prenom{ get; set; } = "";
        public string Email { get; set; } = "";
        public DateTime DateEnregistrement { get; set; } = DateTime.Now;

        public string IdIdentity { get; set; } = "";
        public IdentityUser CompteIdentity { get; set; } = null!;
    }
}
