using Core.Contracts.Requests.Admin;

namespace Infrastructure.Specifications;

public class AuditEntriesSpecification : BaseSpecifications<AuditEntry>
{
    public AuditEntriesSpecification(AuditFilterRequest request)
        : base(a => (string.IsNullOrEmpty(request.EntityName) || a.EntityName == request.EntityName)
                    && (string.IsNullOrEmpty(request.UserId) || a.UserId == request.UserId)
                    && (request.From == null || a.Timestamp >= request.From)
                    && (request.To == null || a.Timestamp <= request.To))
    {
        AddOrderByDescending(a => a.Timestamp);
        ApplyPagination((request.Page - 1) * request.PageSize, request.PageSize);
    }
}
