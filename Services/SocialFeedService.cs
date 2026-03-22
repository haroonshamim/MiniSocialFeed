using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

public class SocialFeedService
{
    private readonly ApplicationDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private const string GuestCookieName = "rb_guest_id";
    public SocialFeedService(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }
    private string GetOrCreateGuestId()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null)
        {
            return Guid.NewGuid().ToString();
        }

        if (httpContext.Request.Cookies.TryGetValue(GuestCookieName, out var existingGuestId)
            && !string.IsNullOrWhiteSpace(existingGuestId))
        {
            return existingGuestId;
        }

        var newGuestId = Guid.NewGuid().ToString();
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            IsEssential = true,
            Secure = httpContext.Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            Expires = DateTimeOffset.UtcNow.AddYears(1)
        };

        httpContext.Response.Cookies.Append(GuestCookieName, newGuestId, cookieOptions);
        return newGuestId;
    }
    //Create User or Get User based on GuestId
    public async Task<User> GetOrCreateUserAsync()
    {
        var guestId = GetOrCreateGuestId();
        var user = await _context.Users.FirstOrDefaultAsync(u => u.GuestId == guestId);
        if(user !=null)
        {
            return user;
        }
        else
        {
            var newUser = new User
            {
                GuestId = guestId,
                Username = $"Guest_{guestId.Substring(0, 8)}",
                IsAnonymous = true,
                CreatedAt = DateTime.UtcNow
            };
            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();
            return newUser;
        }
    }
    // Get All Posts
    public async Task<List<Post>> GetAllPostsAsync()
    {
        return await _context.Posts
        .Include(p=>p.User)
        .OrderByDescending(p=>p.CreatedAt)
        .ToListAsync();
    }
    //Create Post
    public async Task<Post> CreatePostAsync(int UserId,String content)
    {
       
        var Post=new Post
        {
          UserId=UserId,
          Content=content,
          CreatedAt=DateTime.Now
        };
        _context.Posts.Add(Post);
        await _context.SaveChangesAsync();
        return Post;
    }
    //Delete Post
    public async Task DeletePostAsync(int PostId)
    {
        var Post=await _context.Posts.FirstOrDefaultAsync(u => u.Id == PostId);
        
        if(Post!=null)
        {
            _context.Posts.Remove(Post);
            await _context.SaveChangesAsync();
        }
    }
    public async Task LikePostAsync(int PostId)
    {
         var Post=await _context.Posts.FirstOrDefaultAsync(u => u.Id == PostId);
        
        if(Post!=null)
        {
            Post.Likes++;
            await _context.SaveChangesAsync();
        }
    }
}