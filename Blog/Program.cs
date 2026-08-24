using Blog.Repositories;
using Blog.Services;
using Couchbase.Extensions.DependencyInjection;
using Shared.Entities;

var builder = WebApplication.CreateBuilder(args);
var couchBaseDbConf = builder.Configuration.GetSection("Couchbase").Get<CouchbaseDbConfig>();


// Add services to the container.
builder.Services.AddGrpc();
builder.Services.AddCouchbase(client =>
{
    client.ConnectionString = couchBaseDbConf!.ConnectionString;
    client.WithPasswordAuthentication(couchBaseDbConf!.UserName, couchBaseDbConf!.Password);
});

builder.Services.AddSingleton<IBlogRepo, BlogRepo>();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapGrpcService<GreeterService>();
app.MapGrpcService<BlogServices>();
app.MapGet("/blog", async (IBlogRepo repo) =>
{
    var blogs = new BlogPost()
    {
        Content = "Hello World 2026",

    };

    var result = await repo.SaveBlogAsync(blogs);

    return result;
});
//Configure the HTTP Request 

app.Run();
