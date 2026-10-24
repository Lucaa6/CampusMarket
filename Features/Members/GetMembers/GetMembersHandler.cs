using CampusMarket.Domain.Members;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Members.GetMembers;

public sealed class GetMembersHandler : IQueryHandler<GetMembersQuery, Result<GetMembersResponse>>
{
    private readonly IMemberRepository _repository;

    public GetMembersHandler(IMemberRepository repository)
    {
        _repository = repository;
    }

    public Result<GetMembersResponse> Handle(GetMembersQuery query)
    {
        IEnumerable<Member> members = _repository.GetAll();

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
