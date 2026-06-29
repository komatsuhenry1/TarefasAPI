using System;
using System.Collections.Generic;
using System.Text;

namespace TarefasAPI.Application.DTOs
{
    public class LoginUserResponseDTO
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
        public string Token { get; set; }
    }
}
