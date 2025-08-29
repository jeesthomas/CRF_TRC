using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crf_Track.Models
{
    public class CRF_ADDCRF
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CrfId { get; set; }

        [Required]
        [Column("CRF_NAME")]
        [MaxLength(255)]
        public string? CrfName { get; set; }

        [Required]
        [Column("CRF_DESCRIPTION")]
        public string? CrfDescription { get; set; }

        [Required]
        [Column("CRF_REQUESTED_DATE")]
        public DateTime CrfRequestedDate { get; set; }

        [Required]
        [Column("CRF_TARGET_DATE")]
        public DateTime CrfTargetDate { get; set; }

        [Column("CRF_LASTDATE")]
        public DateTime? CrfLastDate { get; set; }

        [Required]
        [Column("DEPARTMENT")]
        [MaxLength(255)]
        public string? CrfDepartment { get; set; }

        [Column("STATUS")]
        [MaxLength(100)]
        public string? Status { get; set; }

        // Newly added columns
        [Column("CRF_ITCSTATUS")]
        [MaxLength(15)]
        public string? CrfItcStatus { get; set; }

        [Column("CRF_CTOSTATUS")]
        [MaxLength(15)]
        public string? CrfCtoStatus { get; set; }

        [Column("CRF_CEOSTATUS")]
        [MaxLength(15)]
        public string? CrfCeoStatus { get; set; }

        [Column("CRF_ASSIGNEDDEV")]
        [MaxLength(100)]
        public string? CrfAssignedDev { get; set; }

        [Column("CRF_DEVSTATUS")]
        [MaxLength(50)]
        public string? CrfDevStatus { get; set; }

        [Column("CRF_DEVREPORT")]
        public string? CrfDevReport { get; set; }  // TEXT type mapped as string
    }
}
