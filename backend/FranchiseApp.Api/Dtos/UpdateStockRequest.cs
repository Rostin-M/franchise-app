using System.ComponentModel.DataAnnotations;

namespace FranchiseApp.Api.Dtos
{
    public class UpdateStockRequest
    {
        [Required, Range(0, int.MaxValue)]
        public int? Stock { get; set; }
    }
}