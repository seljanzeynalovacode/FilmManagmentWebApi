using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FilmRejissorProject.Models
{
    public class Review
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; } 
        public string ReviewerName { get; set; } 
        public string Comment { get; set; } 
        public int Rating { get; set; }
        public DateTime CreatedDate { get; set; } 

        // Foreign Key 
        public int FilmId { get; set; }
        public Film Film { get; set; } 
    }
}
