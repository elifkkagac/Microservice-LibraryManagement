using CORE.Domain;
using System.ComponentModel.DataAnnotations;
namespace Users.APP.Domain
{
    public class Status : Record
    {
        [Required, StringLength(25)] public string Name { get; set; }
        public List<User> Users { get; set; } = new();
    }
}
