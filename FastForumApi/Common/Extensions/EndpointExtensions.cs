using FastForumApi.Features.Users.Register;
using FastForumApi.Features.Users.Login;
using FastForumApi.Features.Users.GetProfile;
using FastForumApi.Features.Forums.CreateForum;
using FastForumApi.Features.Forums.GetForums;
using FastForumApi.Features.Threads.CreateThread;
using FastForumApi.Features.Threads.GetThreads;
using FastForumApi.Features.Posts.CreatePost;
using FastForumApi.Features.Posts.GetPosts;

namespace FastForumApi.Common.Extensions;

public static class EndpointExtensions
{
    public static IEndpointRouteBuilder MapEndpoints(this IEndpointRouteBuilder app)
    {
        // Map User endpoints
        app.MapRegister();
        app.MapLogin();
        app.MapGetProfile();

        // Map Forum endpoints
        app.MapCreateForum();
        app.MapGetForums();

        // Map Thread endpoints
        app.MapCreateThread();
        app.MapGetThreads();

        // Map Post endpoints
        app.MapCreatePost();
        app.MapGetPosts();

        return app;
    }
}
