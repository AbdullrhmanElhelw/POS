using POS.Application.Common.Paging;
using POS.Application.Modules.Sales.Sales.Queries.SearchSales;
using POS.Domain.Catalog;
using POS.Domain.Sales;

namespace POS.Application.Modules.Sales;

/// <summary>Persistence contract owned by the Sales module and implemented by Infrastructure.</summary>
public interface ISalesRepository
{
    Task<IReadOnlyList<Product>> GetProductsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken);

    Task<SaleDto?> GetSaleDtoAsync(int id, CancellationToken cancellationToken);

    Task<PagedResult<SaleListItemDto>> SearchSalesAsync(SearchSalesQuery query, CancellationToken cancellationToken);

    /// <summary>The sale with its lines, payments and returns, ready to be changed.</summary>
    Task<Sale?> GetSaleAsync(int id, CancellationToken cancellationToken);

    Task<int?> GetSaleIdBySubmissionAsync(Guid submissionId, CancellationToken cancellationToken);

    Task<int> GetNextReceiptSequenceAsync(CancellationToken cancellationToken) => Task.FromResult(1);

    void AddSale(Sale sale);
}
