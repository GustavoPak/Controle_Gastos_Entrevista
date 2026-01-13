using System;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using System.Text;
using System.Threading.Tasks;
using ControleGastos.Model.Models;
using ControleGastos.Application.DTOs;
using ControleGastos.Model;

namespace ControleGastos.Application.Mapping
{
    public class DomainToDTOMappingProfile : Profile
    {
        public DomainToDTOMappingProfile()
        {
            CreateMap<Categoria, CategoriaDTO>().ReverseMap();
            CreateMap<Pessoa,PessoaDTO>().ReverseMap();
            CreateMap<Transacao, TransacaoDTO>().ReverseMap();
            CreateMap<CreatePessoaDTO, Pessoa>().ReverseMap();
            CreateMap<CreateCategoriaDTO, Categoria>().ReverseMap();
            CreateMap<CreateTransacaoDTO, Transacao>().ReverseMap();
        }
    }
}
