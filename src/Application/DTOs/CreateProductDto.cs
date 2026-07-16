using System.Collections.Generic;

namespace Application.DTOs
{
    public class CreateProductDto
    {
        public string ProductName { get; set; } = null!;
        public ICollection<CreateProductItemDto> Items { get; set; } = new List<CreateProductItemDto>();
    }

    public class CreateProductItemDto
    {
        public int Quantity { get; set; }
    }
}
