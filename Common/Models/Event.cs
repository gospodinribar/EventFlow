using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.Models
{
    public class Event
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Title Cannot be left blank")]
        [StringLength(50)]
        public string Title { get; set; }

        [Required]
        [StringLength(50)]
        public string Description { get; set; }

        [Column(TypeName = "date")]
        public DateTime Date {  get; set; }

        [Required]
        [StringLength(50)]
        public string Venue { get; set; }

        [Required]
        [StringLength(50)]
        public string Category { get; set; }

        [Required]
        [StringLength(50)]
        public string Organiser {  get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal TicketPrice { get; set; }

        public int Capacity { get; set; }

        [StringLength(200)]
        public string? ImagePath { get; set; }
    }
}
