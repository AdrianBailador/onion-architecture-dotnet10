using Microsoft.EntityFrameworkCore;
using OnionArchitecture.Application;
using OnionArchitecture.Domain;
using OnionArchitecture.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<LibraryDbContext>(options => options.UseInMemoryDatabase("library"));
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IMemberRepository, MemberRepository>();
builder.Services.AddScoped<ILoanRepository, LoanRepository>();
builder.Services.AddSingleton<IClock, SystemClock>();
builder.Services.AddScoped<BorrowBookService>();
builder.Services.AddScoped<ReturnBookService>();

var app = builder.Build();

app.MapPost("/members", async (CreateMemberRequest request, IMemberRepository members) =>
{
    var member = new Member(Guid.NewGuid(), request.Name);
    await members.AddAsync(member);
    return Results.Created($"/members/{member.Id}", member.Id);
});

app.MapPost("/books", async (CreateBookRequest request, IBookRepository books) =>
{
    var book = new Book(Guid.NewGuid(), request.Title, new Isbn(request.Isbn));
    await books.AddAsync(book);
    return Results.Created($"/books/{book.Id}", book.Id);
});

app.MapPost("/loans", async (BorrowRequest request, BorrowBookService service) =>
{
    var result = await service.BorrowAsync(request.BookId, request.MemberId);
    return result.IsAccepted
        ? Results.Ok(new { loanId = result.LoanId, dueDate = result.DueDate })
        : Results.Conflict(new { reason = result.RejectionReason });
});

app.MapPost("/loans/{loanId:guid}/return", async (Guid loanId, ReturnBookService service) =>
{
    await service.ReturnAsync(loanId);
    return Results.NoContent();
});

app.Run();

public sealed record CreateMemberRequest(string Name);

public sealed record CreateBookRequest(string Title, string Isbn);

public sealed record BorrowRequest(Guid BookId, Guid MemberId);
