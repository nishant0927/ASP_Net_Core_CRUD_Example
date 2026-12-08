using ASP_Core_CRUD_Example.Common;
using ASP_Core_CRUD_Example.DTOs;
using ASP_Core_CRUD_Example.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ASP_Core_CRUD_Example.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesOrdersController : ControllerBase
    {
        private readonly ISalesOrderService _salesOrderService;
        public SalesOrdersController(ISalesOrderService salesOrderService)
        {
            _salesOrderService = salesOrderService;
        }
        [HttpGet]
        [Route("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var orders = await _salesOrderService.GetAllAsync();
                if (orders.Count==0)
                {
                    return NotFound(new ApiResponse<object>
                    {
                        IsSuccess = false,
                        Message = "Record not found",
                        ErrorMessage = new List<string> { "No sales orders found." }
                    });
                }
                return Ok(new ApiResponse<List<SalesOrderResponse>>
                {
                    IsSuccess = true,
                    Message = "Sales orders retrieved successfully.",
                    Result = orders
                });
            }
            catch(Exception ex)
            {
                return BadRequest(new ApiResponse<SalesOrderResponse>
                {
                    IsSuccess = false,
                    ErrorMessage = new List<string> { ex.Message },
                   
                });
            }
            
        }
        [HttpGet]
        [Route("GetById/{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {

                var order = await _salesOrderService.GetByIdAsync(id);
                if (order == null)
                {
                    return NotFound(new ApiResponse<object>
                    {
                        IsSuccess = false,
                        Message = "Record not found",
                        ErrorMessage = new List<string>{"No sales orders found."}
                    });
                }
                return Ok(new ApiResponse<SalesOrderResponse>
                {
                    IsSuccess = true,
                    Message = "Sales order retrieved successfully.",
                    Result = order
                });
            }
            catch(Exception ex)
            {
                return BadRequest(new ApiResponse<SalesOrderResponse>
                {
                    IsSuccess = false,
                    ErrorMessage = new List<string> { ex.Message },
                    
                });
            }           
        }
        [HttpPost]
        [Route("Create")]
        public async Task<IActionResult> Create([FromBody] SalesOrderRequest request)
        {
            try
            {
                var order = await _salesOrderService.CreateAsync(request);
                return Ok(new ApiResponse<SalesOrderResponse>
                {
                    IsSuccess = true,
                    Message = "Sales order created successfully.",
                    Result = order
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiResponse<SalesOrderResponse>
                {
                    IsSuccess = false,
                    ErrorMessage = new List<string> { ex.Message },

                });
            }
        }
        [HttpPut]
        [Route("Update/{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] SalesOrderRequest request)
        {
            try
            {
                var order = await _salesOrderService.UpdateAsync(id, request);
                if (order == null)
                {
                    return NotFound(new ApiResponse<object>
                    {
                        IsSuccess = false,
                        Message = "Record not found",
                        ErrorMessage = new List<string> { "No sales orders found." }
                    });
                }
                return Ok(new ApiResponse<SalesOrderResponse>
                {
                    IsSuccess = true,
                    Message = "Sales order updated successfully.",
                    Result = order
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiResponse<SalesOrderResponse>
                {
                    IsSuccess = false,
                    ErrorMessage = new List<string> { ex.Message },

                });
            }
        }
        [HttpDelete]
        [Route("Delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var isDeleted = await _salesOrderService.DeleteAsync(id);
                if (!isDeleted)
                {
                    return NotFound(new ApiResponse<object>
                    {
                        IsSuccess = false,
                        Message = "Record not found",
                        ErrorMessage = new List<string> { "No sales orders found." }
                    });
                }
                return Ok(new ApiResponse<object>
                {
                    IsSuccess = true,
                    Message = "Sales order deleted successfully.",
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiResponse<SalesOrderResponse>
                {
                    IsSuccess = false,
                    ErrorMessage = new List<string> { ex.Message },

                });
            }
        }
    }
}
