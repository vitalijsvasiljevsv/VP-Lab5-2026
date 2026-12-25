using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Lab2.DataAccess
{
    public class Owner
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = null!;

        [Required]
        [StringLength(50)]
        public string Surname { get; set; } = null!;

        [Required]
        [StringLength(20)]
        public string Number { get; set; } = null!;

        [JsonIgnore]
        public List<Car> Cars { get; } = new();
    }
}
