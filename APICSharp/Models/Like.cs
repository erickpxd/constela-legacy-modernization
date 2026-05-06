using System.ComponentModel.DataAnnotations.Schema;

namespace C__API.Models;

[Table("likes")]
public class Like
{
  
    [Column("id")]
    public int Id { get; set; }

    [Column("username")]
    public string Username { get; set; }

    [Column("post_id")]
    public int PostId { get; set; }

    [ForeignKey("PostId")]
    public Post Post { get; set; }

}