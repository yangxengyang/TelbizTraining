using Blog;
using Blogserviceproto;
using Grpc.Net.Client;

namespace UnitTest_api
{
    public class UnitTest1
    {
        private readonly BlogServiceProto.BlogServiceProtoClient client;
        public UnitTest1()
        {
            using var channel = GrpcChannel.ForAddress("https://localhost:7251");
            this.client = new BlogServiceProto.BlogServiceProtoClient(channel);
        }

        [Fact]
        public async Task Test1()
        {
            var result = await client.ListBlogAsyncAsync(new());
        }
    }
}
