using CampusMarket.Domain.Members;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Members.DeleteMember;

public sealed class DeleteMemberHandler : ICommandHandler<DeleteMemberCommand, Result>
{
    private readonly IMemberRepository _repository;

    public DeleteMemberHandler(IMemberRepository repository)
    {
        _repository = repository;
    }

    public Result Handle(DeleteMemberCommand command)
    {
        return _repository.Delete(command.Id)
            ? Result.Success()
            : Result.NotFound("Member not found.");
    }
}
