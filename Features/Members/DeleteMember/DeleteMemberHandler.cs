using CampusMarket.Domain.Members;
using CampusMarket.Features.Shared;

namespace CampusMarket.Features.Members.DeleteMember;

public sealed class DeleteMemberHandler(IMemberRepository repository) : ICommandHandler<DeleteMemberCommand, Result>
{
    private readonly IMemberRepository _repository = repository;

    public async Task<Result> HandleAsync(DeleteMemberCommand command, CancellationToken cancellationToken)
    {
        return await _repository.DeleteAsync(command.Id, cancellationToken)
            ? Result.Success()
            : Result.NotFound("Member not found.");
    }
}
