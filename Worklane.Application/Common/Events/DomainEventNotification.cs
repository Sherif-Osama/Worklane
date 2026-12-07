using MediatR;
using Worklane.Domain.Common;

namespace Worklane.Application.Common.Events
{
    public sealed record DomainEventNotification<TDomainEvent>(TDomainEvent DomainEvent) : INotification where TDomainEvent
        : IDomainEvent;
}