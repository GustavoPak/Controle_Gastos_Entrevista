using System;
using System.Collections.Generic;
using System.Text;

// Exceção personalida para erros relacionados a entidades no domínio
namespace ControleGastos.Model.Exceptions
{
    public class EntityException : Exception
    {
        public EntityException(string error) : base(error) { }

        public static void When(bool error,string errorMessage)
        {
            if (error)
            {
                throw new EntityException(errorMessage);
            }
        }
    }
}
