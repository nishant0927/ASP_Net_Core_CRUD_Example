using ASP_Core_CRUD_Example.Data;
using ASP_Core_CRUD_Example.DTOs;
using ASP_Core_CRUD_Example.Models;
using Microsoft.EntityFrameworkCore;

namespace ASP_Core_CRUD_Example.Services
{
    public class SalesOrderService : ISalesOrderService
    {
        private readonly SalesOrderDbContext _dbContext;
        public SalesOrderService(SalesOrderDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<SalesOrderResponse> CreateAsync(SalesOrderRequest request)
        {
            using var transaction = await _dbContext.Database.BeginTransactionAsync();
            try
            {
                var header=new SalesOrderHeader(request.CustomerName, request.OrderDate);
                foreach (var detailRequest in request.OrderDetails)
                {
                    var detail = new SalesOrderDetail(detailRequest.ProductName, detailRequest.Quantity, detailRequest.Price);
                    header.AddDetail(detail);
                }
                _dbContext.SalesOrderHeaders.Add(header);
                await _dbContext.SaveChangesAsync();
                await transaction.CommitAsync();
                return MapToResponse(header);
            }
            catch(Exception ex)
            {
              await  transaction.RollbackAsync();
                throw new Exception($"An error occurred while creating the sales order: {ex.Message}");
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var header = await _dbContext.SalesOrderHeaders.FirstOrDefaultAsync(x => x.Id == id);
            if (header == null)
                return false;
            _dbContext.SalesOrderHeaders.Remove(header);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<List<SalesOrderResponse>> GetAllAsync()
        {
            var order=await _dbContext.SalesOrderHeaders.AsNoTracking().Include(h => h.OrderDetails).ToListAsync(); 
            
            return order.Select(MapToResponse).ToList();

        }

        public async Task<SalesOrderResponse?> GetByIdAsync(int id)
        {
           var order=await _dbContext.SalesOrderHeaders.Include(h => h.OrderDetails).FirstOrDefaultAsync(h => h.Id == id);
            if(order == null)
                return null;
            return MapToResponse(order);
        }

        public async Task<SalesOrderResponse?> UpdateAsync(int id,SalesOrderRequest request)
        {
            var header = await _dbContext.SalesOrderHeaders.Include(h => h.OrderDetails).FirstOrDefaultAsync(h => h.Id == id);
            if (header == null)
                return null;
            header.UpdateSalesOrderHeader(request.CustomerName, request.OrderDate);
            var details=request.OrderDetails.Select(d => new SalesOrderDetail(d.ProductName, d.Quantity, d.Price)).ToList();
            header.UpdateDetails(details);
            await _dbContext.SaveChangesAsync();
            return MapToResponse(header);

        }

        private static SalesOrderResponse MapToResponse(SalesOrderHeader header)
        {
            return new SalesOrderResponse
            {
                Id = header.Id,
                CustomerName = header.CustomerName,
                OrderDate = header.OrderDate,
                TotalAmount = header.TotalAmount,
                OrderDetails = header.OrderDetails.Select(d => new SalesOrderDetailResponse
                {
                    Id = d.Id,
                    ProductName = d.ProductName,
                    Quantity = d.Quantity,
                    Price = d.Price,
                    Amount = d.Amount
                }).ToList()
            };
        }
    }
}
