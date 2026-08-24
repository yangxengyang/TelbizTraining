using Blog.Repositories;
using Blogserviceproto;
using Grpc.Core;
using Shared.Entities;
using System.Text.Json;

namespace Blog.Services
{
    public class BlogServices : BlogServiceProto.BlogServiceProtoBase
    {

        private readonly IBlogRepo blogRepo;
        public BlogServices(IBlogRepo blogRepo)
        {
            this.blogRepo = blogRepo;
        }
        public override async Task<BodyResponse> SaveBlogAsync(BodyRequest request, ServerCallContext context)
        {
            try
            {
                // 1. ตรวจสอบว่า Content ว่างเปล่าหรือไม่
                if (string.IsNullOrEmpty(request.Content))
                {
                    return new BodyResponse { Content = "", IsSuccess = false, Detail = "Content cannot be empty" };
                }

                // 2. ตั้งค่าให้รองรับตัวพิมพ์เล็ก-ใหญ่ (Case-insensitive)
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                // 3. แปลง string JSON เป็น Object BlogPost
                var deserialized = JsonSerializer.Deserialize<BlogPost>(request.Content, options);
                if (deserialized is null)
                {
                    return new BodyResponse { Content = "", IsSuccess = false, Detail = "Invalid blog post data format" };
                }

                var (body, isSuccess) = await blogRepo.SaveBlogAsync(deserialized);

                if (!isSuccess)
                {
                    return new BodyResponse { Content = "", IsSuccess = false, Detail = "Failed to save the blog post in database" };
                }

                return new BodyResponse
                {
                    Content = JsonSerializer.Serialize(body),
                    IsSuccess = true,
                    Detail = "Blog post saved successfully"
                };
            }
            catch (Exception ex)
            {
                // ดักจับ Error ทั้งหมดเพื่อไม่ให้ gRPC หลุด Exception พัง
                return new BodyResponse
                {
                    Content = "",
                    IsSuccess = false,
                    Detail = $"Internal Error: {ex.Message}"
                };
            }
        }
        public override async Task<BodyResponse> ListBlogAsync(EmptyRequest request, ServerCallContext context)
        {
            try
            {
                // 1. ເອີ້ນ Repository ເພື່ອດຶງຂໍ້ມູນ Blog ທັງໝົດຈາກ Couchbase
                // (ໝາຍເຫດ: ຖ້າຊື່ Method ໃນ IBlogRepo ຂອງທ່ານຕ່າງຈາກນີ້ ເຊັ່ນ GetAllAsync, ໃຫ້ປ່ຽນຊື່ຕາມນັ້ນໄດ້ເລີຍ)
                var blogs = await blogRepo.ListBlogsAsync();

                // 2. ກວດສອບວ່າພົບຂໍ້ມູນຫຼືບໍ່
                if (blogs is null)
                {
                    return new BodyResponse
                    {
                        IsSuccess = false,
                        Detail = "No blogs found"
                    };
                }

                // 3. แปลງ List ຂອງ Blog ໃຫ້ເປັນ JSON string ແລ້ວສົ່ງກັບໄປຫາ Client
                return new BodyResponse
                {
                    Content = JsonSerializer.Serialize(blogs),
                    IsSuccess = true,
                    Detail = "Blogs retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                // 4. ດັກຈັບ Error ປ້ອງກັນ Server ພັງ
                return new BodyResponse
                {
                    Content = "",
                    IsSuccess = false,
                    Detail = $"Internal Error: {ex.Message}"
                };
            }
        }
        public override async Task<BodyResponse> GetBlogByIdAsync(BodyRequest request, ServerCallContext context)
        {
            try
            {
                if (string.IsNullOrEmpty(request.Content))
                {
                    return new BodyResponse { Content = "", IsSuccess = false, Detail = "Blog ID cannot be empty" };
                }

                // สมมຸດว่า request.Content ส่งมาเป็น ID โดยตรง หรือเป็น JSON ที่มี id
                string blogId = request.Content;

                var blog = await blogRepo.GetBlogId(blogId);
                if (blog is null)
                {
                    return new BodyResponse { Content = "", IsSuccess = false, Detail = "Blog not found" };
                }

                return new BodyResponse
                {
                    Content = JsonSerializer.Serialize(blog),
                    IsSuccess = true,
                    Detail = "Blog retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new BodyResponse { Content = "", IsSuccess = false, Detail = $"Internal Error: {ex.Message}" };
            }
        }

        public override async Task<BodyResponse> UpdateBlogAsync(BodyRequest request, ServerCallContext context)
        {
            try
            {
                if (string.IsNullOrEmpty(request.Content))
                {
                    return new BodyResponse { Content = "", IsSuccess = false, Detail = "Content cannot be empty" };
                }

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var deserialized = JsonSerializer.Deserialize<BlogPost>(request.Content, options);

                if (deserialized is null || string.IsNullOrEmpty(deserialized.Id))
                {
                    return new BodyResponse { Content = "", IsSuccess = false, Detail = "Invalid blog data or ID is missing" };
                }

                var (body, isSuccess) = await blogRepo.UpdateBlogIdAsync(deserialized.Id, deserialized);

                if (!isSuccess)
                {
                    return new BodyResponse { Content = "", IsSuccess = false, Detail = "Failed to update the blog post" };
                }

                return new BodyResponse
                {
                    Content = JsonSerializer.Serialize(body),
                    IsSuccess = true,
                    Detail = "Blog post updated successfully"
                };
            }
            catch (Exception ex)
            {
                return new BodyResponse { Content = "", IsSuccess = false, Detail = $"Internal Error: {ex.Message}" };
            }
        }

        public override async Task<BodyResponse> DeleteBlogAsync(BodyRequest request, ServerCallContext context)
        {
            try
            {
                if (string.IsNullOrEmpty(request.Content))
                {
                    return new BodyResponse { Content = "", IsSuccess = false, Detail = "Blog ID cannot be empty" };
                }

                string blogId = request.Content;
                bool isDeleted = await blogRepo.DeleteBlogIdAsync(blogId);

                if (!isDeleted)
                {
                    return new BodyResponse { Content = "", IsSuccess = false, Detail = "Failed to delete the blog or blog not found" };
                }

                return new BodyResponse
                {
                    Content = "",
                    IsSuccess = true,
                    Detail = "Blog deleted successfully"
                };
            }
            catch (Exception ex)
            {
                return new BodyResponse { Content = "", IsSuccess = false, Detail = $"Internal Error: {ex.Message}" };
            }
        }
    }
   
}
