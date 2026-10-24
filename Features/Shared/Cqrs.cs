namespace CampusMarket.Features.Shared;

public interface ICommandHandler<in TCommand, out TResult>
{
    TResult Handle(TCommand command);
}

public interface IQueryHandler<in TQuery, out TResult>
{
    TResult Handle(TQuery query);
}
