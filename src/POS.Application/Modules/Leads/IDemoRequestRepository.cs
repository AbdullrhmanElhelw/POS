using POS.Domain.Leads;

namespace POS.Application.Modules.Leads;

public interface IDemoRequestRepository
{
    void Add(DemoRequest request);
}
