using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;
using System.Text;

namespace TarefasAPI.Domain.Entities
{
    [Table("Tarefas")]
    public class Tarefa
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; private set; }

        [Required]
        [MaxLength(200)]
        public string Titulo { get; private set; }

        [Required]
        [MaxLength(1000)]
        public string Descricao { get; private set; }

        [Required]
        public TarefaStatus Status { get; private set; }

        [Column("criado_em")]
        public DateTime CriadoEm { get; private set; }
        
        [Column("atualizado_em")]
        public DateTime? AtualizadoEm { get; private set; }

        [Column("data_vencimento", TypeName = "datetime2")] // para definir o tipo exato para que o EF nao precise adivinhar
        public DateTime? DataVencimento { get; private set; }

        private Tarefa() {  }

        public Tarefa(string titulo, string descricao, DateTime? dataVencimento = null)
        {
            Id = Guid.NewGuid(); // gera-se sozinho aqui, mas precisa dessa linha de codigo

            if (string.IsNullOrWhiteSpace(titulo))
            {
                throw new ArgumentException("O Título não pode ser vazio.");
            }

            if (titulo.Length > 200 )
            {
                throw new ArgumentException("O Título não pode ter mais de 200 caracteres");
            }
            
            if (string.IsNullOrWhiteSpace(descricao))
            {
                throw new ArgumentException("A descrição não pode ser vazia.");
            }

            Titulo = titulo;
            Descricao = descricao;
            Status = TarefaStatus.Pendente;
            CriadoEm = DateTime.UtcNow;
            AtualizadoEm = DateTime.UtcNow;
        }

        public void Concluir(int id)
        {
            if (Status == TarefaStatus.Concluida)
            {
                throw new ArgumentException($"Não é possível atualizar a tarefa: {id}. Tarefa já concluída. ");
            }

            Status = TarefaStatus.Concluida;
        }

        public void Reabrr()
        {
            if (Status == TarefaStatus.Pendente)
                throw new InvalidOperationException("Tarefa já está pendente");

            Status = TarefaStatus.Pendente;
        }

        public void AtualizarTitulo(string novoTitulo)
        {
            if (string.IsNullOrWhiteSpace(novoTitulo))
                throw new ArgumentException("Título não pode ser vazio");

            Titulo = novoTitulo;
        }

        public void AtualizarDescricao(string novaDescricao)
        {
            if (string.IsNullOrWhiteSpace(novaDescricao))
                throw new ArgumentException("Descrição não pode ser vazia");

            Descricao = novaDescricao;
        }
    }
}
