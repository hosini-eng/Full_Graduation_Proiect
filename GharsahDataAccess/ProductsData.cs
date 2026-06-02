using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace GharsahDataAccess
{
    public class ProductDTO
    {
        public int ProductID { get; set; }
        public int FarmerID { get; set; }
        public string?  Title { get; set; }
        public string? Description { get; set; }
        public decimal? PricePerKg { get; set; }
        public decimal? Quantity { get; set; }
        public DateTime? AvailableFrom { get; set; }
        public DateTime? AvailableTo { get; set; }
        public string? Location { get; set; }
        public DateTime? CreatedAt { get; set; }
        //public string? FarmerPhone {  get; set; }


        //public ProductDTO(){}
        //public ProductDTO(
        //    int productID, int farmerID, string? title, string? description,
        //    decimal? pricePerKg, decimal? quantity, DateTime? availableFrom,
        //    DateTime? availableTo, string? location, DateTime? createdAt, string? farmerPhone)
        //{
        //    ProductID = productID;
        //    FarmerID = farmerID;
        //    Title = title;
        //    Description = description;
        //    PricePerKg = pricePerKg;
        //    Quantity = quantity;
        //    AvailableFrom = availableFrom;
        //    AvailableTo = availableTo;
        //    Location = location;
        //    CreatedAt = createdAt;
        //    FarmerPhone = farmerPhone;
        //}
        ////[JsonConstructor]
        //public ProductDTO(
        //  int productID, int farmerID, string? title, string? description,
        //  decimal? pricePerKg, decimal? quantity, DateTime? availableFrom,
        //  DateTime? availableTo, string? location, DateTime? createdAt)
        //{
        //    ProductID = productID;
        //    FarmerID = farmerID;
        //    Title = title;
        //    Description = description;
        //    PricePerKg = pricePerKg;
        //    Quantity = quantity;
        //    AvailableFrom = availableFrom;
        //    AvailableTo = availableTo;
        //    Location = location;
        //    CreatedAt = createdAt;
        //}

        [JsonConstructor]
        public ProductDTO(
    int productID, int farmerID, string? title, string? description,
    decimal? pricePerKg, decimal? quantity, DateTime? availableFrom,
    DateTime? availableTo, string? location, DateTime? createdAt)
        {
            ProductID = productID;
            FarmerID = farmerID;
            Title = title;
            Description = description;
            PricePerKg = pricePerKg;
            Quantity = quantity;
            AvailableFrom = availableFrom;
            AvailableTo = availableTo;
            Location = location;
            CreatedAt = createdAt;
            //FarmerPhone = farmerPhone;
        }

    }
    public class ProductDTO_fetch
    {


        public int ProductID { get; set; }

        public string Title { get; set; }
        public string? Description { get; set; }
        public decimal? PricePerKg { get; set; }
        public decimal? Quantity { get; set; }
        public DateTime? AvailableFrom { get; set; }
        public DateTime? AvailableTo { get; set; }
        public string? Location { get; set; }
        //public DateTime CreatedAt { get; set; }
        public string? ImagePath { get; set; }
        public ProductDTO_fetch(int proid,string title, string? desc, decimal? price, decimal? quant, DateTime? avafo, DateTime? avato, string? location, string? imgpath)
        {
            this.ProductID = proid;
            this.Title = title;
            this.Description = desc;
            this.PricePerKg = price;
            this.Quantity = quant;
            this.AvailableFrom = avafo;
            this.AvailableTo = avato;
            this.Location = location;
            this.ImagePath = imgpath;


        }

      
    }

    public class ProductData
    {
        //static string _connectionString = "Server=.;Database=Zaray;User Id=sa;Password=sa123456;Encrypt=False;TrustServerCertificate=True;Connection Timeout=30;";

        private static readonly string _connectionString;

        static ProductData()
        {
            _connectionString = utili.Get_conn_string();

        }
        public static ProductDTO GetProductByID(int productid)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("[ProductsSchema].[SP_GetProductById]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ProductID", productid);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new ProductDTO
                            (
                                reader.GetInt32(reader.GetOrdinal("ProductID")),
                                reader.GetInt32(reader.GetOrdinal("FarmerID")),
                                reader.IsDBNull(reader.GetOrdinal("Title")) ? null : reader.GetString(reader.GetOrdinal("Title")),
                                reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                                reader.IsDBNull(reader.GetOrdinal("PricePerKg")) ? null : reader.GetDecimal(reader.GetOrdinal("PricePerKg")),
                                reader.IsDBNull(reader.GetOrdinal("Quantity")) ? null : reader.GetDecimal(reader.GetOrdinal("Quantity")),
                                reader.IsDBNull(reader.GetOrdinal("AvailableFrom")) ? null : reader.GetDateTime(reader.GetOrdinal("AvailableFrom")),
                                reader.IsDBNull(reader.GetOrdinal("AvailableTo")) ? null : reader.GetDateTime(reader.GetOrdinal("AvailableTo")),
                                reader.IsDBNull(reader.GetOrdinal("Location")) ? null : reader.GetString(reader.GetOrdinal("Location")),
                                reader.IsDBNull(reader.GetOrdinal("CreatedAt")) ? null : reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
                                 //,reader.IsDBNull(reader.GetOrdinal("FarmerPhone")) ? null : reader.GetString(reader.GetOrdinal("FarmerPhone"))
                            );
                        }
                    }
                }
            }

            return null;
        }
        public static List<ProductDTO> GetAllProducts()
        {
            var ProductsList = new List<ProductDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("[ProductsSchema].[SP_GetAllProducts]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ProductsList.Add(new ProductDTO
                            (
                                reader.GetInt32(reader.GetOrdinal("ProductID")),
                                reader.GetInt32(reader.GetOrdinal("FarmerID")),
                                reader.IsDBNull(reader.GetOrdinal("Title")) ? null : reader.GetString(reader.GetOrdinal("Title")),
                                reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                                reader.IsDBNull(reader.GetOrdinal("PricePerKg")) ? null : reader.GetDecimal(reader.GetOrdinal("PricePerKg")),
                                reader.IsDBNull(reader.GetOrdinal("Quantity")) ? null : reader.GetDecimal(reader.GetOrdinal("Quantity")),
                                reader.IsDBNull(reader.GetOrdinal("AvailableFrom")) ? null : reader.GetDateTime(reader.GetOrdinal("AvailableFrom")),
                                reader.IsDBNull(reader.GetOrdinal("AvailableTo")) ? null : reader.GetDateTime(reader.GetOrdinal("AvailableTo")),
                                reader.IsDBNull(reader.GetOrdinal("Location")) ? null : reader.GetString(reader.GetOrdinal("Location")),
                                reader.IsDBNull(reader.GetOrdinal("CreatedAt")) ? null : reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
                                //,reader.IsDBNull(reader.GetOrdinal("FarmerPhone")) ? null : reader.GetString(reader.GetOrdinal("FarmerPhone"))
                            ));
                        }
                    }
                }
            }

            return ProductsList;
        }


        public static int AddProduct(ProductDTO product)
        {
            int NewProduct = 0;
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("[ProductsSchema].[SP_CreateProduct]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@FarmerID", product.FarmerID);
                    cmd.Parameters.AddWithValue("@Title", string.IsNullOrEmpty(product.Title) ? DBNull.Value : product.Title);
                    cmd.Parameters.AddWithValue("@Description", string.IsNullOrEmpty(product.Description) ? DBNull.Value : product.Description);
                    cmd.Parameters.AddWithValue("@PricePerKg", product.PricePerKg.HasValue ? product.PricePerKg : DBNull.Value);
                    cmd.Parameters.AddWithValue("@Quantity", product.Quantity.HasValue ? product.Quantity : DBNull.Value);
                    cmd.Parameters.AddWithValue("@AvailableFrom", product.AvailableFrom.HasValue ? product.AvailableFrom : DBNull.Value);
                    cmd.Parameters.AddWithValue("@AvailableTo", product.AvailableTo.HasValue ? product.AvailableTo : DBNull.Value);
                    cmd.Parameters.AddWithValue("@Location", string.IsNullOrEmpty(product.Location) ? DBNull.Value : product.Location);

                    var outputParam = new SqlParameter("@NewProductID", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output

                    };
                    cmd.Parameters.Add(outputParam);
                    conn.Open();

                    cmd.ExecuteNonQuery();

                    // قراءة متغير الإخراج
                    
                    NewProduct= Convert.ToInt32(outputParam.Value);
                }
            }
            return NewProduct;
        }

        public static bool UpdateProduct(ProductDTO product)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("[ProductsSchema].[SP_UpdateProduct]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@ProductId", product.ProductID);
                    cmd.Parameters.AddWithValue("@Title", product.Title);
                    cmd.Parameters.AddWithValue("@Description", product.Description);
                    cmd.Parameters.AddWithValue("@PricePerKg", product.PricePerKg);
                    cmd.Parameters.AddWithValue("@Quantity", product.Quantity);
                    cmd.Parameters.AddWithValue("@AvailableFrom", product.AvailableFrom);
                    cmd.Parameters.AddWithValue("@AvailableTo", product.AvailableTo);
                    cmd.Parameters.AddWithValue("@Location", product.Location);

                    conn.Open();
                    int exec = cmd.ExecuteNonQuery();

                    if (exec > 0)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public static bool DeleteProduct(int productId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("[ProductsSchema].[SP_DeleteProduct]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@ProductId", productId);

                    conn.Open();
                    int rowsAffected = (int)cmd.ExecuteScalar();
                    return (rowsAffected == 1);

                }
            }
        }
        public static List<ProductDTO_fetch> GetAllProductsByFarmerID(int farmerid)
        {
            var ProductsList = new List<ProductDTO_fetch>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("ProductsSchema.SP_GetProductsByFarmerID", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@FarmerID", farmerid);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ProductsList.Add(new ProductDTO_fetch
                            (
                                reader.GetInt32(reader.GetOrdinal("ProductID")),
                                reader.GetString(reader.GetOrdinal("Title")),
                                reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                                reader.IsDBNull(reader.GetOrdinal("PricePerKg")) ? null : reader.GetDecimal(reader.GetOrdinal("PricePerKg")),
                                reader.IsDBNull(reader.GetOrdinal("Quantity")) ? null : reader.GetDecimal(reader.GetOrdinal("Quantity")),
                                reader.IsDBNull(reader.GetOrdinal("AvailableFrom")) ? null : reader.GetDateTime(reader.GetOrdinal("AvailableFrom")),
                                reader.IsDBNull(reader.GetOrdinal("AvailableTo")) ? null : reader.GetDateTime(reader.GetOrdinal("AvailableTo")),
                                reader.IsDBNull(reader.GetOrdinal("Location")) ? null : reader.GetString(reader.GetOrdinal("Location")),
                                reader.IsDBNull(reader.GetOrdinal("ImagePath")) ? null : reader.GetString(reader.GetOrdinal("ImagePath"))
                            ));
                        }
                    }
                }
            }

            return ProductsList;
        }

    }

}
