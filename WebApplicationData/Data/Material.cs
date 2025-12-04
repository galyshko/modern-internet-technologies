using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace WebApplication1.WebApplicationData.Data
{
    public class Material
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string AuthorId { get; set; }
        [ForeignKey("AuthorId")]
        public WebApplicationUser Author { get; set; }
    }
}