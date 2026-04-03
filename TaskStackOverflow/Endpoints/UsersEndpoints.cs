using Microsoft.AspNetCore.Http.HttpResults;
using TaskApi.Core.Dtos;
using TaskApi.Core.Requests;
using TaskApi.Persistence;
using TaskApi.Services;

namespace TaskStackOverflow.Web.Endpoints
{
    public static class UsersEndpoints
    {
        public static IEndpointRouteBuilder MapUsersGroup(this IEndpointRouteBuilder endpoints)
        {
            return endpoints
                .MapMasterGroup()
                .MapGroup("users");
        }
        public static IEndpointRouteBuilder MapUsersEndpoints(this IEndpointRouteBuilder endpoints)
        {
            ArgumentNullException.ThrowIfNull(endpoints);

            IEndpointRouteBuilder usersGroup = endpoints.MapUsersGroup();


            usersGroup.MapPost("/login", Login);
            usersGroup.MapGet("/list", GetQuestionsList);
            usersGroup.MapPost("/question", CreateQuestion);
            usersGroup.MapPost("/answer", CreateAnswer);
            usersGroup.MapDelete("/question/{id}", RemoveQuestion);


            return endpoints;
        }

        private static IResult Login(CreateLoginRequest request, UserService service)
        {
            User user = service.Login(request.Username, request.Password);
            if (user == null)
            {
                return Results.Unauthorized();
            }
            return TypedResults.Ok(user);
        }
        private static Ok<IEnumerable<QuestionDto>> GetQuestionsList(UserService service)
        {
            IEnumerable<QuestionDto> questions = service.GetQuestions();
            return TypedResults.Ok(questions);

        }
        private static IResult CreateQuestion(CreateQuestionRequest request, UserService service, string username)
        {
            bool isAdded = service.AddQuestion(request, username);
            if (isAdded)
            {
                return TypedResults.Ok();
            }
            else
            {
                return TypedResults.Unauthorized();
            }
        }
        private static IResult CreateAnswer(CreateAnswerRequest request, UserService service, string username)
        {
            bool isAdded = service.AddAnswer(request, username);
            if (isAdded)
            {
                return TypedResults.Ok();
            }
            else
            {
                return TypedResults.Unauthorized();
            }
        }

        private static IResult RemoveQuestion(int id, UserService service, int userId)
        {
            bool isRemoved = service.DeleteQuestion(id, userId);
            if (isRemoved)
            {
                return TypedResults.Ok();
            }
            else
            {
                return TypedResults.Unauthorized();
            }
        }
    }
}
