using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mvc_codefirst.Models
{
    public class employeeview
    {


        public int Id { get; set; }

        [DisplayName("fistname")]
        public string Name { get; set; }
        
        [DisplayName("Description")]
        public string Description { get; set; }
       
        [DisplayName("address")]
        public string address { get; set; }
      
        [DisplayName("Date")]
        public DateTime Date { get; set; }
      
        [DisplayName("city")]
        public string city { get; set; }

    }
}
