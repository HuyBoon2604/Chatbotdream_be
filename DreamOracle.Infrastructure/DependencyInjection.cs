using DreamOracle.Domain.Interfaces;
using DreamOracle.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DreamOracle.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHttpClient();
           
            services.AddScoped<IOpenAIService, GeminiService>();
            services.AddScoped<IDreamInterpreter, DreamInterpreterService>();

            return services;
        }
    }
}
