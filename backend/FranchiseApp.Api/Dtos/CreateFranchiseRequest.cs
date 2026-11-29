using System.ComponentModel.DataAnnotations;

namespace FranchiseApp.Api.Dtos
{
    public class CreateFranchiseRequest
    {
        [Required, StringLength(100)]
        public string Name { get; set; } = "";
    }
}