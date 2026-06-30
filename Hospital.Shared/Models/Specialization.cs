using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Hospital.Shared.Models
{
    public class Specialization
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(10)]
        [Column("Specialization")]
        public string Name { get; set; }

        [StringLength(20)]
        public string Description { get; set; }

        [Required]
        public bool IsActive { get; set; }

        [Required]
        public int CreatedBy { get; set; }

        [Required]
        public int UpdatedBy { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime UpdatedAt { get; set; }

        public bool IsDeleted { get; set; }
    }
}
