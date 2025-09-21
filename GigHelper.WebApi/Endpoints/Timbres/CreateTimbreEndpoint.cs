using System.ComponentModel.DataAnnotations;
using GigHelper.Requests.Timbre;
using Microsoft.AspNetCore.Mvc;

namespace GigHelper.Endpoints.Timbres;

public static class CreateTimbreEndpoint
{
        public static void MapCreateTimbre(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/api/timbre", HandleAsync)
            .WithName("CreateTimbre")
            .WithSummary("Create a new timbre")
            .WithDescription("Create a new timbre to use with songs")
            .WithTags("Timbre")
            // .Produces<UserResponse>(StatusCodes.Status201Created)
            // .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            // .Produces(StatusCodes.Status409Conflict, description: "User with email already exists")
            // .RequireAuthorization()
            .WithOpenApi();
    }

    private static async Task<IResult> HandleAsync(
        [FromBody] CreateTimbreRequest request)
    {
        try
        {
            // logger.LogInformation(
            //     "Starting user creation process for email: {Email}", 
            //     request.Email);
            //
            // // Comando com dados do request
            // var command = new CreateUserCommand(
            //     Name: request.Name,
            //     Email: request.Email,
            //     PhoneNumber: request.PhoneNumber);
            //
            // // Envio via MediatR
            // var result = await mediator.Send(command, cancellationToken);
            //
            // logger.LogInformation(
            //     "User created successfully with ID: {UserId} and email: {Email}", 
            //     result.Id, 
            //     result.Email);
            //
            // // Retorna 201 Created com Location header
            return Results.Ok("KOK");
        }
        catch (ValidationException ex)
        {
            // logger.LogWarning(
            //     "Validation failed for user creation with email {Email}: {ValidationErrors}", 
            //     request.Email, 
            //     string.Join(", ", ex.Errors.Select(e => e.ErrorMessage)));
            //
            return Results.BadRequest();
        }
        // catch (DuplicateEmailException ex)
        // {
        //     // logger.LogWarning(
        //     //     "Attempt to create user with duplicate email: {Email}", 
        //     //     request.Email);
        //     //
        //     // return Results.Conflict(new { 
        //     //     message = ex.Message, 
        //     //     email = request.Email 
        //     // });
        // }
        catch (Exception ex)
        {
        //     logger.LogError(ex, 
        //         "Unexpected error occurred while creating user with email: {Email}", 
        //         request.Email);
        //
        return Results.Problem(
            title: "User Creation Failed",
            detail: "An unexpected error occurred while creating the user. Please try again later.",
            statusCode: StatusCodes.Status500InternalServerError);
        }
    }
}