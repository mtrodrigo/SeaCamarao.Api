using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace SeaCamarao.Api.Entities
{
    public class Usuario
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(255)]
        public string PasswordHash {  get; set; } = string.Empty;

        public string CpfCnpj { get; set; } = string.Empty;
        
        public Address Address { get; set; } = new Address();

        [MaxLength(20)]
        public string Phone {  get; set; } = string.Empty;

        public DateTime CreateAt { get; set; } = DateTime.Now;

        public DateTime UpdateAt {  get; set; } = DateTime.Now;

        public List<Sale> Sales { get; set; } = new();

        public bool Admin {  get; set; } = false;
    }
}
