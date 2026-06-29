using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TarefasAPI.Domain.Entities
{
    [Table("Users")]
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; private set; }

        [Required]
        [MaxLength(200)]

        public string Name { get; private set; }

        [Required]
        [MaxLength(200)]
        public string Email { get; private set; }

        [Required]
        [MaxLength(100)]
        public string PasswordHash { get; private set; }
        [Column("criado_em")]
        public DateTime CriadoEm { get; private set; }

        [Column("atualizado_em")]
        public DateTime? AtualizadoEm { get; private set; }

        //construtor vazio (ef core exige)
        private User() { }

        public User(string name, string email, string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("O nome não pode ser vazio.");
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("O email não pode ser vazio.");

            Id = Guid.NewGuid();
            Name = name;
            Email = email;
            PasswordHash = passwordHash;
            CriadoEm = DateTime.UtcNow;
        }
    }
}
