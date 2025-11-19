using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace SCT.SecurityMS.Models
{
    public class RestorePasswordRequest
    {
        [Required]
        public string Old_Pass { get; set; }
        [Required]
        public string New_Pass { get; set; }
        [Required]
        public string Val_Pass { get; set; }
    }
}
