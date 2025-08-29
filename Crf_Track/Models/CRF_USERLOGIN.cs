using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crf_Track.Models
{
    [Table("CRF_USERLOGIN")]  
    public class CRF_USERLOGIN
    {
        [Key]
        [Column("emp_code")]  
        public int EmpCode { get; set; }

        [Required]
        [Column("emp_name")]
        [StringLength(100)]
        public string? EmpName { get; set; }

        [Required]
        [Column("emp_role")]
        [StringLength(50)]
        public string? EmpRole { get; set; }

        [Required]
        [Column("emp_password")]
        [StringLength(20)]
        public string? EmpPassword { get; set; }
    }
}
