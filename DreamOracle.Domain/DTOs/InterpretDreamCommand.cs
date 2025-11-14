using DreamOracle.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DreamOracle.Domain.DTOs
{
    public record InterpretDreamCommand(string Description) : IRequest<InterpretationResult>;

    public record InterpretEventCommand(string Description) : IRequest<InterpretationResult>;

    public record InterpretationResponse(
        string Interpretation,
        string[] LuckyNumbers,
        string Response
    );
}
