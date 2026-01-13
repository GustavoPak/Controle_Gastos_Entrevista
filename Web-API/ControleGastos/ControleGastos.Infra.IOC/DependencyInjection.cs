using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using ControleGastos.Model.Interfaces;
using ControleGastos.Infra.Repositories;
using ControleGastos.Infra.Context;
using Microsoft.EntityFrameworkCore;
using ControleGastos.Application.Interfaces;
using ControleGastos.Application.Servjces;
using ControleGastos.Application.Mapping;

namespace ControleGastos.Infra.IOC
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // Registrando dbContext com SQL Server
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)));

            // Registrando repositórios
            services.AddScoped<ITransacaoRepository, TransacaoRepository>();
            services.AddScoped<ICategoriaRepository, CategoriaRepository>();
            services.AddScoped<IPessoaRepository, PessoaRepository>();

            // registrando os serviços

            services.AddScoped<IPessoaService,PessoaService>();
            services.AddScoped<ICategoriaService, CategoriaService>();
            services.AddScoped<ITransacaoService, TransacaoService>();
            services.AddAutoMapper(typeof(DomainToDTOMappingProfile));

            return services;
        }
    }
}
