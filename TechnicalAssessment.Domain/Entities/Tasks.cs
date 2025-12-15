
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnicalAssessment.Domain.Enums;

namespace TechnicalAssessment.Domain.Entities
{
    public class Tasks
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public int UserId { get; set; }
        public int Status { get; set; }

        public User? User { get; set; }

    }
}
