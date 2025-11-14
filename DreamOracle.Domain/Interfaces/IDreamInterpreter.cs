using DreamOracle.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DreamOracle.Domain.Interfaces
{
    public interface IDreamInterpreter
    {
        Task<InterpretationResult> InterpretDreamAsync(string description);
        Task<InterpretationResult> InterpretEventAsync(string description);
    }
}
