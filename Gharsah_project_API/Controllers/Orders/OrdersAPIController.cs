using GharsaBusinessLayer;
using GharsahDataAccess;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Gharsah_project_API.Controllers.Orders
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersAPIController : ControllerBase
    {


        [HttpGet("All", Name = "GetAllOrders")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<OrderDTO>> GetAllOrders()
        {
            var ordersList = clsOrders.GetAllOrders();
            if (ordersList.Count == 0)
            {
                return NotFound("No Orders Found!");
            }
            return Ok(ordersList);
        }


        [HttpPost("Add", Name = "AddOrder")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<int> AddOrder(OrderDTO order)
        {
            var business = new clsOrders(order);
            if (business.Save())
            {
                return Ok(business.ODTO.OrderID);
            }
            return BadRequest("Failed to add order.");
        }


        [HttpPut("Update", Name = "UpdateOrder")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult UpdateOrder(OrderDTO order)
        {

            if (order.OrderID < 1 || order == null || string.IsNullOrEmpty(order.BuyerName))
            {
                return BadRequest("Invalid Person data.");
            }
            clsOrders clsorder = clsOrders.Find(order.OrderID);

            if (clsorder == null) 
            {
                return NotFound($"Person with ID {order.OrderID} not found.");
            }

            var business = new clsOrders(order, clsOrders.enMode.Update);
            if (business.Save())
            {
                return Ok("Order updated successfully.");
            }
            return BadRequest("Failed to update order.");
        }



        [HttpDelete("Delete/{orderID}", Name = "DeleteOrder")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult DeleteOrder(int orderID)
        {
            if (clsOrders.DeleteOrder(orderID))
            {
                return Ok("Order deleted successfully.");
            }
            return NotFound("Order not found.");
        }


    }
}
