using Blogserviceproto;
using Microsoft.AspNetCore.Mvc;
using Shared.Entities;
using System.Text.Json;

namespace ApiGateway.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly BlogServiceProto.BlogServiceProtoClient client;
        public WeatherForecastController(BlogServiceProto.BlogServiceProtoClient client)
        {
            this.client = client;
        }
        private static readonly string[] Summaries =
        [
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        ];

        [HttpGet("GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }
        [HttpGet("blog")] 

        public async Task<IActionResult> GetBlog()
        {
            var result = await client.ListBlogAsyncAsync(new());
            var content = JsonSerializer.Deserialize<IEnumerable<BlogPost>>(result.Content);

            return Ok(content);
        }
        [HttpGet("blog/{id}")]

        public async Task<IActionResult> GetBlogById(string id)
        {
            // ສ້າງ Request ສົ່ງໄປ gRPC (ເນື່ອງຈາກ gRPC ຮັບ BodyRequest ທີ່ມີ Content ເປັນ string, ເຮົາຈึงເອົາ id ໄປໃສ່ Content)
            var request = new BodyRequest { Content = id };

            var result = await client.GetBlogByIdAsyncAsync(request);

            if (!result.IsSuccess)
            {
                return NotFound(new { message = result.Detail });
            }

            var content = JsonSerializer.Deserialize<BlogPost>(result.Content);
            return Ok(content);
        }
        [HttpPost("blog")]

        public async Task<IActionResult> SaveBlog([FromBody] BlogPost newBlog)
        {
            var request = new BodyRequest
            {
                Content = JsonSerializer.Serialize(newBlog)
            };

            var result = await client.SaveBlogAsyncAsync(request);

            if (!result.IsSuccess)
            {
                return BadRequest(new { message = result.Detail });
            }

            return Ok(new { message = result.Detail, data = newBlog });
        }
        [HttpPut("blog/{id}")]

        public async Task<IActionResult> UpdateBlog(string id, [FromBody] BlogPost updatedBlog)
        {
            // ຖ້າ gRPC ຝັ່ງປາຍທາງຕ້ອງການ ID ພ້ອມກັບ Data, ທ່ານສາມາດກຳນົດວິທີການສົ່ງໄດ້
            // ຕົວຢ່າງນີ້: ເຮົາຈະ Serialize ວັດຖຸທັງໝົດ (ຫລື ຈັດການ Format ຕາມທີ່ gRPC Server ຂອງທ່ານຄາດຫວັງ)
            updatedBlog.Id = id; // ຮັບປະກັນວ່າ ID ໃນ Body ປ່ຽນຕາມ URL

            var request = new BodyRequest
            {
                Content = JsonSerializer.Serialize(updatedBlog)
            };

            // ໝາຍເຫດ: ໃຫ້ແນ່ໃຈວ່າຝັ່ງ gRPC Service ຂອງທ່ານມີ Method ທີ່ຊື່ວ່າ UpdateBlogAsync 
            var result = await client.UpdateBlogAsyncAsync(request);

            if (!result.IsSuccess)
            {
                return BadRequest(new { message = result.Detail });
            }

            return Ok(new { message = result.Detail, data = updatedBlog });
        }
        [HttpDelete("blog/{id}")]
        public async Task<IActionResult> DeleteBlog(string id)
        {
            // ສ້າງ Request ໂດຍເອົາ id ໃສ່ Content ເພື່ົອສົ່ງໄປ gRPC Service
            var request = new BodyRequest { Content = id };

            // ໝາຍເຫດ: ໃຫ້ແນ່ໃຈວ່າຝັ່ງ gRPC Service ຂອງທ່ານມີ Method ທີ່ຊື່ວ່າ DeleteBlogAsync
            var result = await client.DeleteBlogAsyncAsync(request);

            if (!result.IsSuccess)
            {
                return NotFound(new { message = result.Detail });
            }

            return Ok(new { message = result.Detail });
        }
    }
}
