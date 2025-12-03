using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace APIdk.Models
{
    public class Book
    {
        public int ID { get; set; }

        [Required, MaxLength(100)]
        public string Title { get; set; }

        [Required, MaxLength(50)]
        public string Author { get; set; }

        [Range(1000, 2100)]
        public int Year { get; set; }
    }
}
