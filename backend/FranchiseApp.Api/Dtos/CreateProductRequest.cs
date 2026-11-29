using System.ComponentModel.DataAnnotations;

namespace FranchiseApp.Api.Dtos
{
    public class CreateProductRequest
    {
        [Required, StringLength(100)]
        public string Name { get; set; } = "";

        [Required, Range(0, int.MaxValue)]
        public int? Stock { get; set; }
    }
}