using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DreamOracle.Domain.Interfaces
{
    public interface IOpenAIService
    {
        Task<string> GetChatCompletionAsync(string prompt);
    }
}
