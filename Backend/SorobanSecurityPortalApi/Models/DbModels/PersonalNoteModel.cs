using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SorobanSecurityPortalApi.Models.DbModels
{
    [Table("personal_note")]
    public class PersonalNoteModel
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Login")]
        public int LoginId { get; set; }
        public LoginModel? Login { get; set; }

        [ForeignKey("Vulnerability")]
        public int VulnerabilityId { get; set; }
        public VulnerabilityModel? Vulnerability { get; set; }

        public string Note { get; set; } = "";

        public DateTime UpdatedAt { get; set; }
    }
}
