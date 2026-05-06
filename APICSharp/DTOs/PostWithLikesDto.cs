namespace C__API.DTOs
{
    public class PostWithLikesDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string Username { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Topic { get; set; }
        public List<string> LikedBy { get; set; } = new();
    }
}