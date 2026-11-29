using System.ComponentModel.DataAnnotations;

namespace FranchiseApp.Api.Dtos
{
    public class CreateBranchRequest
    {
        [Required, StringLength(100)]
        public string Name { get; set; } = "";
    }
}