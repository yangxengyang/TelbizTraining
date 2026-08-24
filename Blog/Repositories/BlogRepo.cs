using Couchbase.Extensions.DependencyInjection;
using Couchbase.KeyValue;
using Shared.Entities;

namespace Blog.Repositories
{
    public class BlogRepo : IBlogRepo
    {
        private readonly IBucketProvider bucketProvider;
        private readonly string bucketName = "telbiztraining", scopeName = "blog", collectionName = "posts";
        public BlogRepo(IBucketProvider bucketProvider)
        {
            this.bucketProvider = bucketProvider;
        }
        #region Helper
        public async Task<IScope> GetScopeAsync()
        {
            var bucket = await bucketProvider.GetBucketAsync(bucketName);
            var scope = await bucket.ScopeAsync(scopeName);
            return scope;
        }
        #endregion


        //SaveBlog
        public async Task<(BlogPost, bool)> SaveBlogAsync(BlogPost request)
        {
            try
            {
                var scope = await GetScopeAsync();

                var collection = await scope.CollectionAsync(collectionName);

                var result = await collection.InsertAsync(request.Id, request);

                return (request, true);
            }
            catch (Exception)
            {
                return (request, false);
            }
        }

        // ListBlogs
        public async Task<IEnumerable<BlogPost>> ListBlogsAsync()
        {
            try
            {
                var scope = await GetScopeAsync();

                var query = $"SELECT t.* FROM {collectionName} t";

                var result = await scope.QueryAsync<BlogPost>(query);

                var rows = await result.ToListAsync();

                return rows;
            }
            catch (Exception)
            {
                throw;
            }
        }
        //GetBlogId
        public async Task<BlogPost?> GetBlogId(string id)
        {
            try
            {
                var scope = await GetScopeAsync();

                var collection = await scope.CollectionAsync(collectionName);

                var result = await collection.GetAsync(id);

                var blogPost = result.ContentAs<BlogPost>();

                return blogPost;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<bool> DeleteBlogIdAsync(string id)
        {
            try
            {
                var scope = await GetScopeAsync();

                var collection = await scope.CollectionAsync(collectionName);

                await collection.RemoveAsync(id);

                return true;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<(BlogPost, bool)> UpdateBlogIdAsync(string id, BlogPost request)
        {
            try
            {
                var scope = await GetScopeAsync();

                var collection = await scope.CollectionAsync(collectionName);

                var isExist = await collection.ExistsAsync(id);
                if (!isExist.Exists) return (request, false);

                var result = await collection.UpsertAsync(id, request);

                return (request, true);
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}