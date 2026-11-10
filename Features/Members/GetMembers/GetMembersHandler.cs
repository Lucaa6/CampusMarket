using CampusMarket.Domain.Members;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Members.GetMembers;

public sealed class GetMembersHandler(IMemberRepository repository) : IQueryHandler<GetMembersQuery, Result<GetMembersResponse>>
{
    private readonly IMemberRepository _repository = repository;

    public async Task<Result<GetMembersResponse>> HandleAsync(GetMembersQuery query, CancellationToken cancellationToken)
    {
        IEnumerable<Member> members = await _repository.GetAllAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(query.Email))
        {
            var email = query.Email.Trim();
            members = members.Where(m => m.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }

        var items = members
            .OrderBy(m => m.RegisteredAt)
            .Select(GetMembersItem.From)
            .ToList();

        return Result<GetMembersResponse>.Success(new GetMembersResponse(items.Count, items));
    }
}
