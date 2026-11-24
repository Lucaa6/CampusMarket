using CampusMarket.Domain.Members;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Members.GetMemberById;

public sealed class GetMemberByIdHandler(IMemberRepository repository) : IQueryHandler<GetMemberByIdQuery, Result<GetMemberByIdResponse>>
{
    private readonly IMemberRepository _repository = repository;

    public async Task<Result<GetMemberByIdResponse>> HandleAsync(GetMemberByIdQuery query, CancellationToken cancellationToken)
    {
        var member = await _repository.GetByIdAsync(query.Id, cancellationToken);
        if (member is null)
            return Result<GetMemberByIdResponse>.NotFound("Member not found.");

        return Result<GetMemberByIdResponse>.Success(GetMemberByIdResponse.From(member));
    }
}
