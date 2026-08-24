using Couchbase.KeyValue;
using Shared.Entities;

namespace Blog.Repositories
{
    public interface IBlogRepo
    {
        Task<bool> DeleteBlogIdAsync(string id);
        Task<BlogPost?> GetBlogId(string id);
        Task<IScope> GetScopeAsync();
        Task<IEnumerable<BlogPost>> ListBlogsAsync();
        Task<(BlogPost, bool)> SaveBlogAsync(BlogPost request);
        Task<(BlogPost, bool)> UpdateBlogIdAsync(string id, BlogPost request);
    }
}