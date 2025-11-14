using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DreamOracle.Domain.Entities
{
    public class InterpretationResult
    {
        public string Interpretation { get; set; } = string.Empty;
        public string[] LuckyNumbers { get; set; } = Array.Empty<string>();
        public string Response { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
