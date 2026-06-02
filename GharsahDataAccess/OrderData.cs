using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GharsahDataAccess
{
    public class OrderDTO
    {
        public int OrderID { get; set; }
        public int BuyerID { get; set; }
        public int ProductID { get; set; }
        public decimal? Quantity { get; set; }
        public string? Status { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string ProductTitle { get; set; }
        public string BuyerName { get; set; }

        public OrderDTO(int orderID, int buyerID, int productID, decimal? quantity, string? status, DateTime? createdAt, string? productTitle, string? buyerName)
        {
            OrderID = orderID;
            BuyerID = buyerID;
            ProductID = productID;
            Quantity = quantity;
            Status = status;
            CreatedAt = createdAt;
            ProductTitle = productTitle;
            BuyerName = buyerName;
        }
    }

    public static class OrderData
    {
        static string _connectionString = "Server=.;Database=Zaray;User Id=sa;Password=sa123456;Encrypt=False;TrustServerCertificate=True;Connection Timeout=30;";

        public static OrderDTO GetOrderByID(int orderID)
        {

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("[OrdersSchema].[SP_GetOrderById]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@OrderID",orderID);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new OrderDTO(
                                reader.GetInt32(reader.GetOrdinal("OrderID")),
                                reader.GetInt32(reader.GetOrdinal("BuyerID")),
                                reader.GetInt32(reader.GetOrdinal("ProductId")),
                                reader.IsDBNull(reader.GetOrdinal("Quantity")) ? null : reader.GetDecimal(reader.GetOrdinal("Quantity")),
                                reader.IsDBNull(reader.GetOrdinal("Status")) ? null : reader.GetString(reader.GetOrdinal("Status")),
                                reader.IsDBNull(reader.GetOrdinal("CreatedAt")) ? null : reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                                reader.IsDBNull(reader.GetOrdinal("ProductTitle")) ? null : reader.GetString(reader.GetOrdinal("ProductTitle")),
                                reader.IsDBNull(reader.GetOrdinal("BuyerName")) ? null : reader.GetString(reader.GetOrdinal("BuyerName"))
                            );
                        }
                    }
                }
            }
            return null;
        }
        public static List<OrderDTO> GetAllOrders()
        {
            var OrdersList = new List<OrderDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("[OrdersSchema].[SP_GetAllOrders]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            OrdersList.Add(new OrderDTO(
                                reader.GetInt32(reader.GetOrdinal("OrderID")),
                                reader.GetInt32(reader.GetOrdinal("BuyerID")),
                                reader.GetInt32(reader.GetOrdinal("ProductId")),
                                reader.IsDBNull(reader.GetOrdinal("Quantity")) ? null : reader.GetDecimal(reader.GetOrdinal("Quantity")),
                                reader.IsDBNull(reader.GetOrdinal("Status")) ? null : reader.GetString(reader.GetOrdinal("Status")),
                                reader.IsDBNull(reader.GetOrdinal("CreatedAt")) ? null : reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                                reader.IsDBNull(reader.GetOrdinal("ProductTitle")) ? null : reader.GetString(reader.GetOrdinal("ProductTitle")),
                                reader.IsDBNull(reader.GetOrdinal("BuyerName")) ? null : reader.GetString(reader.GetOrdinal("BuyerName"))
                            ));
                        }
                    }
                }
            }

            return OrdersList;
        }

        public static int CreateOrder(OrderDTO order)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("[OrdersSchema].[SP_CreateOrder]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@BuyerID", order.BuyerID);
                    cmd.Parameters.AddWithValue("@ProductId", order.ProductID);
                    cmd.Parameters.AddWithValue("@Quantity",order.Quantity.HasValue ? order.Quantity: DBNull.Value);
                    cmd.Parameters.AddWithValue("@Status", string.IsNullOrEmpty(order.Status) ? DBNull.Value : order.Status);

                    var outputParam = new SqlParameter("@NewOrderID", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(outputParam);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    return Convert.ToInt32(outputParam.Value);
                }
            }
        }

        public static bool UpdateOrder(OrderDTO order)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("[OrdersSchema].[SP_UpdateOrder]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@OrderID", order.OrderID);
                    cmd.Parameters.AddWithValue("@Quantity", order.Quantity.HasValue ? order.Quantity : DBNull.Value);
                    cmd.Parameters.AddWithValue("@Status", string.IsNullOrEmpty(order.Status) ? DBNull.Value : order.Status);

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

        public static bool DeleteOrder(int orderID)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("[OrdersSchema].[SP_DeleteOrder]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@OrderID", orderID);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}

