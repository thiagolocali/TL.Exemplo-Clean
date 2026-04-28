using MediatR;
using TL.Application.Common.Exceptions;
using TL.Application.Common.Models;
using TL.Application.Features.Empresas.Commands;
using TL.Domain.Interfaces;

namespace TL.Application.Features.Empresas.Queries;

// ─── Get By Id ─────────────────────────────────────────────────────────────────

public record GetEmpresaByIdQuery(string Id) : IRequest<EmpresaResponse>;

public class GetEmpresaByIdQueryHandler(IEmpresaRepository repository)
    : IRequestHandler<GetEmpresaByIdQuery, EmpresaResponse>
{
    public async Task<EmpresaResponse> Handle(GetEmpresaByIdQuery request, CancellationToken cancellationToken)
    {
        var empresa = await repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Empresa", request.Id);

        return EmpresaMapper.ToResponse(empresa);
    }
}

// ─── Get Paged ─────────────────────────────────────────────────────────────────

public record GetEmpresasPagedQuery(int Page = 1, int PageSize = 10, string? Search = null)
    : IRequest<PaginatedResult<EmpresaResponse>>;

public class GetEmpresasPagedQueryHandler(IEmpresaRepository repository)
    : IRequestHandler<GetEmpresasPagedQuery, PaginatedResult<EmpresaResponse>>
{
    public async Task<PaginatedResult<EmpresaResponse>> Handle(GetEmpresasPagedQuery request, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await repository.GetPagedAsync(request.Page, request.PageSize, request.Search, cancellationToken);

        var mapped = items.Select(EmpresaMapper.ToResponse).ToList();

        return PaginatedResult<EmpresaResponse>.Create(mapped, request.Page, request.PageSize, totalCount);
    }
}
