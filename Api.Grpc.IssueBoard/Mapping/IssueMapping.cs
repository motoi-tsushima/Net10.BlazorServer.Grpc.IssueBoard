using Google.Protobuf.WellKnownTypes;
using Api.Grpc.IssueBoard.Models;

namespace Api.Grpc.IssueBoard.Mapping;

public static class IssueMapping
{
    public static IssueDto ToDto(this Issue issue)
    {
        var dto = new IssueDto
        {
            Id = issue.Id,
            AuthorName = issue.AuthorName,
            CreatedAt = Timestamp.FromDateTime(issue.CreatedAt.ToUniversalTime()),
            Category = issue.Category ?? "",
            Title = issue.Title,
            Description = issue.Description,
            Status = issue.Status,
            Resolution = issue.Resolution ?? "",
            ResolverName = issue.ResolverName ?? "",
        };

        if (issue.ResolvedAt.HasValue)
            dto.ResolvedAt = Timestamp.FromDateTime(issue.ResolvedAt.Value.ToUniversalTime());

        return dto;
    }
}
