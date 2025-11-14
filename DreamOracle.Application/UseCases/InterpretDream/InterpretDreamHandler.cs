using DreamOracle.Domain.DTOs;
using DreamOracle.Domain.Entities;
using DreamOracle.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DreamOracle.Application.UseCases.InterpretDream
{
    public class InterpretDreamHandler : IRequestHandler<InterpretDreamCommand, InterpretationResult>
    {
        private readonly IDreamInterpreter _interpreter;
        public InterpretDreamHandler(IDreamInterpreter interpreter)
        {

            _interpreter = interpreter;


        }
        public async Task<InterpretationResult> Handle(InterpretDreamCommand request, CancellationToken cancellationToken)
        {
            return await _interpreter.InterpretDreamAsync(request.Description);
        }
    }
}
