using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Text.Json.Serialization;

namespace Lab2.DataAccess
{
    public class Car
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Brand { get; set; } = null!;

        [Required]
        [StringLength(100)]
        public string Model { get; set; } = null!;

        [Required]
        [Range(1900, 2030)]
        public int Year { get; set; }

        [Column("OwnersId")]
        public int OwnerId { get; set; }

        [ForeignKey(nameof(OwnerId))]
        [JsonIgnore]
        public Owner Owners { get; set; } = null!;

    }
}
