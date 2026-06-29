using System;
using System.Collections.Generic;
using System.Text;

namespace TarefasAPI.Application.DTOs
{
    public class CadastrarUserRequestDTO
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
