using C__API.Context;
using C__API.DTOs;
using C__API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace C__API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PostsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PostsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PostWithLikesDto>>> GetPosts()
        {
            var posts = await _context.Posts
                .Include(p => p.Likes)
                .ToListAsync();

            var result = posts.Select(p => new PostWithLikesDto
            {
                Id = p.Id,
                Title = p.Title,
                Content = p.Content,
                Username = p.Username,
                CreatedAt = p.CreatedAt,
                Topic = p.Topic,
                LikedBy = p.Likes.Select(l => l.Username).ToList()
            }).ToList();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<IEnumerable<PostWithLikesDto>>> GetPostsById(int id)
        {
            var post = await _context.Posts
                .Include(p => p.Likes)
                .FirstOrDefaultAsync(p => p.Id == id);

            var result = new PostWithLikesDto
            {
                Id = post.Id,
                Title = post.Title,
                Content = post.Content,
                Username = post.Username,
                CreatedAt = post.CreatedAt,
                LikedBy = post.Likes.Select(l => l.Username).ToList()
            };

            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<Post>> CreatePost(Post post)
        {
            post.CreatedAt = DateTime.Now;
            _context.Posts.Add(post);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPosts), new { id = post.Id }, post);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeletePost(int id)
        {

            var userName = User.Identity?.Name;
            if (string.IsNullOrEmpty(userName))
                return Unauthorized();

            var post = await _context.Posts.FirstOrDefaultAsync(p => p.Id == id);

            if (post == null)
                return NotFound();

            if (post.Username != userName)
                return Forbid();

            _context.Posts.Remove(post);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("me")]
        [Authorize]
        public IActionResult GetCurrentUser()
        {
            return Ok(new
            {
                IdentityName = User.Identity?.Name,
                Claims = User.Claims.Select(c => new { c.Type, c.Value })
            });
        }
        
        [HttpGet("user/{username}")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<Post>>> GetPostsByUsername(string username)
        {
            var posts = await _context.Posts
                .Where(p => p.Username == username)
                .ToListAsync();

            if (posts == null || posts.Count == 0)
                return NotFound($"Nenhum post encontrado para o usuário '{username}'.");

            return Ok(posts);
        }

        [HttpPost("{id}/like")]
        [Authorize]
        public async Task<IActionResult> ToggleLikePost(int id)
        {
            var username = User.Identity?.Name;
            if (string.IsNullOrEmpty(username))
                return Unauthorized();

            var post = await _context.Posts
                .Include(p => p.Likes)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (post == null)
                return NotFound();

            var existingLike = post.Likes.FirstOrDefault(l => l.Username == username);

            if (existingLike != null)
            {
                // Descurtir
                _context.Likes.Remove(existingLike);
                await _context.SaveChangesAsync();
                return Ok(new
                {
                    newLikeCount = post.Likes.Count,
                    userHasLiked = false
                });
            }

            // Curtir
            post.Likes.Add(new Like { Username = username, PostId = id });
            await _context.SaveChangesAsync();
            return Ok(new
            {
                newLikeCount = post.Likes.Count,
                userHasLiked = true
            });
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchPosts([FromQuery] SearchRequestDto searchRequest)
        {
            if (string.IsNullOrEmpty(searchRequest.Query) && string.IsNullOrEmpty(searchRequest.Category))
            {
                return BadRequest("Please provide a search query or category.");
            }

            var query = _context.Posts.AsQueryable();

            if (!string.IsNullOrEmpty(searchRequest.Query))
            {
                query = query.Where(p => p.Title.Contains(searchRequest.Query));
            }

            if (!string.IsNullOrEmpty(searchRequest.Category))
            {
                query = query.Where(p => p.Topic.Contains(searchRequest.Category));
            }

            var result = await query.ToListAsync();

            if (result.Any())
            {
                return Ok(result);
            }

            return NotFound("No posts found.");
        }

    }
}
