namespace FranchiseApp.Api.Models
{
    public class Branch
    {
        public int Id { get; set; }
        public int FranchiseId { get; set; }
        public string Name { get; set; } = "";
    }
}