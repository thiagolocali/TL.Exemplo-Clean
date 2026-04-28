using MediatR;
using TL.Application.Common.Exceptions;
using TL.Application.Common.Models;
using TL.Application.Features.Clientes.Commands;
using TL.Domain.Interfaces;

namespace TL.Application.Features.Clientes.Queries;

// ─── Get By Id ─────────────────────────────────────────────────────────────────

public record GetClienteByIdQuery(string Id) : IRequest<ClienteResponse>;

public class GetClienteByIdQueryHandler(IClienteRepository repository)
    : IRequestHandler<GetClienteByIdQuery, ClienteResponse>
{
    public async Task<ClienteResponse> Handle(GetClienteByIdQuery request, CancellationToken cancellationToken)
    {
        var cliente = await repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Cliente", request.Id);

        return ClienteMapper.ToResponse(cliente);
    }
}

// ─── Get Paged ─────────────────────────────────────────────────────────────────

public record GetClientesPagedQuery(int Page = 1, int PageSize = 10, string? Search = null)
    : IRequest<PaginatedResult<ClienteResponse>>;

public class GetClientesPagedQueryHandler(IClienteRepository repository)
    : IRequestHandler<GetClientesPagedQuery, PaginatedResult<ClienteResponse>>
{
    public async Task<PaginatedResult<ClienteResponse>> Handle(GetClientesPagedQuery request, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await repository.GetPagedAsync(request.Page, request.PageSize, request.Search, cancellationToken);

        var mapped = items.Select(ClienteMapper.ToResponse).ToList();

        return PaginatedResult<ClienteResponse>.Create(mapped, request.Page, request.PageSize, totalCount);
    }
}
