using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mvc_codefirst.Models
{
    public class Employee
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Column(TypeName ="varchar(50)")]
        public string Name { get; set; }
        public string Description { get; set; }
        
        public string address { get; set; }

        public DateTime Date { get; set; }
        public string city { get; set; }





    }
}
