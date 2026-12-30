using POS.Application.Modules.Leads;
using POS.Domain.Leads;
using POS.Infrastructure.Persistence;

namespace POS.Infrastructure.Leads;

public sealed class DemoRequestRepository(PosDbContext db) : IDemoRequestRepository
{
    public void Add(DemoRequest request) => db.DemoRequests.Add(request);
}
