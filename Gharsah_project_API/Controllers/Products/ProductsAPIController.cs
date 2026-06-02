using GharsaBusinessLayer;
using GharsahDataAccess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Gharsah_project_API.Controllers.Products
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsAPIController : ControllerBase
    {

        [HttpGet("All", Name = "GetAllProducts")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<ProductDTO>> GetAllProducts()
        {
            List<ProductDTO> ProductsList = clsProducts.GetAllProducts();
            if (ProductsList.Count == 0)
            {
                return NotFound("No Products Found!");
            }
            return Ok(ProductsList);
        }
        [HttpGet("AllByfarmerID/{farmerid}", Name = "GetAllProductsByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<ProductDTO_fetch>> GetAllProductsByfarmerID(int farmerid)
        {
            List<ProductDTO_fetch> ProductsList = clsProducts.GetProductsByFarmerID(farmerid);
            if (ProductsList.Count == 0)
            {
                return NotFound("No Products Found!");
            }
            return Ok(ProductsList);
        }


        [HttpPost("Add", Name = "AddProduct")]
        //[Authorize(Roles = "farmer")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<int> AddProduct([FromBody] ProductDTO product )
        {
            clsProducts business = new clsProducts(product);
            if (business.Save())
            {
                //return CreatedAtRoute("GetProduct", new { productId = product.ProductID }, product.ProductID);
                return Ok(business.PDTO);
            }
            return BadRequest("Failed to add product.");
        }

        [HttpPut("Update", Name = "UpdateProduct")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult UpdateProduct(ProductDTO product)
        {


            if (product.ProductID < 1 || product == null || string.IsNullOrEmpty(product.Description))
            {
                return BadRequest("Invalid Person data.");
            }

            clsProducts business = new clsProducts(product, clsProducts.enMode.Update);

            if (business == null)
            {
                return NotFound($"Person with ID {product.ProductID} not found.");
            }

            
            if (business.Save())
            {
                return Ok("Product updated successfully.");
            }
            return BadRequest("Failed to update product.");
        }

        [HttpDelete("Delete/{productId}", Name = "DeleteProduct")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult DeleteProduct(int productId)
        {
            if (clsProducts.Delete_Product(productId))
            {
                return Ok("Product deleted successfully.");
            }
            return NotFound("Product not found.");
        }

    }
}
