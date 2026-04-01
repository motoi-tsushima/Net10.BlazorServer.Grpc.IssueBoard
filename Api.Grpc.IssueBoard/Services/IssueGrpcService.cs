using Api.Grpc.IssueBoard.Data;
using Api.Grpc.IssueBoard.Mapping;
using Api.Grpc.IssueBoard.Models;
using Grpc.Core;
using Microsoft.EntityFrameworkCore;

namespace Api.Grpc.IssueBoard.Services;

public class IssueGrpcService(IssuesDbContext db) : IssueService.IssueServiceBase
{
    public override async Task<GetAllReply> GetAll(GetAllRequest request, ServerCallContext context)
    {
        var issues = await db.Issues
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(context.CancellationToken);

        var reply = new GetAllReply();
        reply.Issues.AddRange(issues.Select(i => i.ToDto()));
        return reply;
    }

    public override async Task<IssueDto> GetById(GetByIdRequest request, ServerCallContext context)
    {
        var issue = await db.Issues.FindAsync(request.Id)
            ?? throw new RpcException(new Status(StatusCode.NotFound, $"Issue {request.Id} not found"));

        return issue.ToDto();
    }

    public override async Task<IssueDto> Create(CreateIssueRequest request, ServerCallContext context)
    {
        var issue = new Issue
        {
            AuthorName = request.AuthorName,
            Category = string.IsNullOrEmpty(request.Category) ? null : request.Category,
            Title = request.Title,
            Description = request.Description,
            Status = 0,
            CreatedAt = DateTime.Now,
        };

        db.Issues.Add(issue);
        await db.SaveChangesAsync(context.CancellationToken);
        return issue.ToDto();
    }

    public override async Task<IssueDto> Update(UpdateIssueRequest request, ServerCallContext context)
    {
        var issue = await db.Issues.FindAsync(request.Id)
            ?? throw new RpcException(new Status(StatusCode.NotFound, $"Issue {request.Id} not found"));

        issue.Category = string.IsNullOrEmpty(request.Category) ? null : request.Category;
        issue.Title = request.Title;
        issue.Description = request.Description;
        issue.Status = request.Status;
        issue.Resolution = string.IsNullOrEmpty(request.Resolution) ? null : request.Resolution;
        issue.ResolverName = string.IsNullOrEmpty(request.ResolverName) ? null : request.ResolverName;
        issue.ResolvedAt = DateTime.Now;

        await db.SaveChangesAsync(context.CancellationToken);
        return issue.ToDto();
    }

    public override async Task<DeleteIssueReply> Delete(DeleteIssueRequest request, ServerCallContext context)
    {
        var issue = await db.Issues.FindAsync(request.Id)
            ?? throw new RpcException(new Status(StatusCode.NotFound, $"Issue {request.Id} not found"));

        db.Issues.Remove(issue);
        await db.SaveChangesAsync(context.CancellationToken);
        return new DeleteIssueReply { Success = true };
    }
}
