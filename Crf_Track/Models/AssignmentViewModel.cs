using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Crf_Track.Models
{
    public class AssignmentViewModel
    {
        public int CrfId { get; set; }
        public string? CrfName { get; set; }
        public string? CrfDescription { get; set; }
        public DateTime? CrfLastDate { get; set; }

        // List of developers available for assignment
        public List<DeveloperViewModel> Developers { get; set; } = new List<DeveloperViewModel>();

        // The selected developer codes (as strings from the multi‑select dropdown)
        [Required(ErrorMessage = "Please select at least one developer.")]
        public string[] SelectedDeveloperCodes { get; set; } = Array.Empty<string>();
    }
}