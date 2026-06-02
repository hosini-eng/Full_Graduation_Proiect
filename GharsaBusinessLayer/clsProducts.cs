using GharsahDataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace GharsaBusinessLayer
{
    public class clsProducts
    {

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public ProductDTO PDTO { get
            {
                return new ProductDTO(this.ProductID,
                    this.FarmerID, this.Title, this.Description,
                    this.PricePerKg, this.Quantity, this.AvailableFrom
                    , this.AvailableTo, this.Location, this.CreatedAt);
            } }

        public int ProductID { get; set; }
        public int FarmerID { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public decimal? PricePerKg { get; set; }
        public decimal? Quantity { get; set; }
        public DateTime? AvailableFrom { get; set; }
        public DateTime? AvailableTo { get; set; }
        public string? Location { get; set; }
        public DateTime? CreatedAt { get; set; }
        //public string FarmerPhone { get; set; }

        public clsProducts(ProductDTO pDTO,enMode mode=enMode.AddNew)
        {
            this.ProductID = pDTO.ProductID;
            this.FarmerID = pDTO.FarmerID;
            this.Title = pDTO.Title;
            this.Description = pDTO.Description;
            this.PricePerKg = pDTO.PricePerKg;
            this.Quantity = pDTO.Quantity;
            this.AvailableFrom = pDTO.AvailableFrom;
            this.AvailableTo = pDTO.AvailableTo;
            this.Location = pDTO.Location;
            this.CreatedAt = pDTO.CreatedAt;

            Mode= mode;
        }

        private bool AddProduct()
        {
           this.ProductID = ProductData.AddProduct(PDTO);
          // int id = ProductData.AddProduct(PDTO);


            return this.ProductID!= -1;
        }
        public static bool Delete_Product(int ProductID)
        {
            return ProductData.DeleteProduct(ProductID);
        }

        public static clsProducts Find(int productid)
        {
            ProductDTO PDTO = ProductData.GetProductByID(productid);

            if (PDTO != null)
            {
                return new clsProducts(PDTO, enMode.Update);
            }

            return null;
        }
        public bool Save()
        {
            if (Mode == enMode.AddNew)
            {

                
                if (AddProduct())
                {
                    Mode = enMode.Update;
                    return true;
                }
                return false;
            }
            else if (Mode == enMode.Update)
            {
                return ProductData.UpdateProduct(PDTO);
            }
            return false;
        }
        public static List<ProductDTO> GetAllProducts()
        {
            return ProductData.GetAllProducts();
        }
        public static List<ProductDTO_fetch> GetProductsByFarmerID(int farmerid)
        {
            return ProductData.GetAllProductsByFarmerID(farmerid);
        }
    }

}
