using System.ComponentModel.DataAnnotations;

namespace SeaCamarao.Api.Entities
{
    public class Product
    {
        public Guid Id { get; set; }

        [MaxLength(120)]
        public string Name { get; set; } = string.Empty;
        
        [MaxLength(120)]
        public string Code { get; set; } = string.Empty;

        [MaxLength(255)]
        public string Description { get; set; } = string.Empty;


    }
}
