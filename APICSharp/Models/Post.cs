using System.ComponentModel.DataAnnotations.Schema;

namespace C__API.Models
{
    [Table("posts")]
    public class Post
    {
        [Column("id")]
        public int Id { get; set; }
        
        [Column("title")]
        public string Title { get; set; }
        
        [Column("content")]
        public string Content { get; set; }
        
        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("username")]
        public string Username { get; set; }
        
        [Column(name:"topic")]
        public string Topic { get; set; }

        public List<Like> Likes { get; set; } = new();
    }
}
