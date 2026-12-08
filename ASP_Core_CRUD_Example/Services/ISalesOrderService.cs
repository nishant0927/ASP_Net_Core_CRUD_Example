using ASP_Core_CRUD_Example.DTOs;

namespace ASP_Core_CRUD_Example.Services
{
    public interface ISalesOrderService
    {
        Task<SalesOrderResponse> CreateAsync(SalesOrderRequest request);
        Task<List<SalesOrderResponse>> GetAllAsync();
        Task<SalesOrderResponse?> GetByIdAsync(int id);
        Task<SalesOrderResponse?> UpdateAsync(int id, SalesOrderRequest request);
        Task<bool> DeleteAsync(int id);

    }
}
