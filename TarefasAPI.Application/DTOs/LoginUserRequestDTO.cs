using System;
using System.Collections.Generic;
using System.Text;

namespace TarefasAPI.Application.DTOs
{
    public class LoginUserRequestDTO
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
