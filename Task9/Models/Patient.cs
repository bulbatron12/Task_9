using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Task9.Models
{
    [Table("patients")]
    public class Patient
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("full_name")]
        public string FullName { get; set; } = string.Empty;

        [Column("phone")]
        public string? Phone { get; set; }

        [Column("oms_policy")]
        public string? OmsPolicy { get; set; }

        [Column("birth_date")]
        public DateTime? BirthDate { get; set; }

        [Column("email")]
        public string? Email { get; set; }

        public List<Visit> Visits { get; set; } = new();
    }
}
