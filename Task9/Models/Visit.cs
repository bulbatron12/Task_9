using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Task9.Models
{
    [Table("visits")]
    public class Visit
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("patient_id")]
        public int PatientId { get; set; }

        [Column("doctor_id")]
        public int DoctorId { get; set; }

        [Column("visit_type_id")]
        public int VisitTypeId { get; set; }

        [Column("record_date")]
        public DateTime RecordDate { get; set; }

        [Column("visit_date")]
        public DateTime VisitDate { get; set; }

        [Column("visit_time")]
        public TimeSpan VisitTime { get; set; }

        public Patient Patient { get; set; } = null!;
        public Doctor Doctor { get; set; } = null!;
        public VisitType VisitType { get; set; } = null!;
    }
}
