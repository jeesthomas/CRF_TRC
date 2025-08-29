using System;
using System.ComponentModel.DataAnnotations;

namespace Crf_Track.Models
{
    public class CostViewModel
    {
        // Primary key or identifier if needed
        public int Id { get; set; }

        [Display(Name = "Modification or Purchase Mode")]
        public string PurchaseMode { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date")]
        public DateTime? Date { get; set; }

        // Possibly the description of the modifications or other changes
        public string Changes { get; set; }

        [Display(Name = "Number of Changes")]
        public int NumberOfChanges { get; set; }

        // This might be a comment, remark, or short text
        public string Remarks { get; set; }

        // The developer’s name or identifier
        public string Developer { get; set; }

        [Display(Name = "Real Work")]
        public string RealWork { get; set; }

        // Possibly a numeric value for cost
        public decimal? Cost { get; set; }

        // This could be High, Medium, or Low
        [Display(Name = "Module Complexity")]
        public string ModuleComplexity { get; set; }

        [Display(Name = "Cost in Critical Complexity")]
        public string CriticalComplexity { get; set; }

        // Additional fields that might appear in the screenshot
        public string WBSId { get; set; }

        [Display(Name = "Cost Procedure Code")]
        public string CostProcedureCode { get; set; }

        // If you have more fields (e.g., "Tickets", "Estimated Cost", "Revised Cost"), add them here
        // public int Tickets { get; set; }
        // public decimal EstimatedCost { get; set; }
        // public decimal RevisedCost { get; set; }
    }
}
