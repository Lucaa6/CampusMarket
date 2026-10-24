using CampusMarket.Domain.Members;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Members.GetMemberById;

public sealed class GetMemberByIdHandler : IQueryHandler<GetMemberByIdQuery, Result<GetMemberByIdResponse>>
{
    private readonly IMemberRepository _repository;

    public GetMemberByIdHandler(IMemberRepository repository)
    {
        _repository = repository;
    }

    public Result<GetMemberByIdResponse> Handle(GetMemberByIdQuery query)
    {
        var member = _repository.GetById(query.Id);
        if (member is null)
            return Result<GetMemberByIdResponse>.NotFound("Member not found.");

        return Result<GetMemberByIdResponse>.Success(GetMemberByIdResponse.From(member));
    }
}
