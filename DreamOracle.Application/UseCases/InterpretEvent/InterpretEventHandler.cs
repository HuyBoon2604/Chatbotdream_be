using DreamOracle.Domain.DTOs;
using DreamOracle.Domain.Entities;
using DreamOracle.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DreamOracle.Application.UseCases.InterpretEvent
{
    public class InterpretEventHandler : IRequestHandler<InterpretEventCommand, InterpretationResult>
    {
        private readonly IDreamInterpreter _interpreter;
        public InterpretEventHandler(IDreamInterpreter interpreter) {
            _interpreter= interpreter;
        }
        public async Task<InterpretationResult> Handle(InterpretEventCommand request, CancellationToken cancellationToken)
        {
            return await _interpreter.InterpretEventAsync(request.Description);
        }
    }
}
