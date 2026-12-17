using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace SeaCamarao.Api.Entities
{
    [Owned]
    public class Address
    {
        public Guid Id { get; set; }

        [MaxLength(150)]
        public string Street { get; set; } = string.Empty;

        [MaxLength(60)]
        public string City { get; set; } = string.Empty;

        [MaxLength(2)]
        public string State { get; set; } = string.Empty;
    }
}
