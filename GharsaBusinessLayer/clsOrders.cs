using GharsahDataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GharsaBusinessLayer
{
    public class clsOrders
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public OrderDTO ODTO { get; }

        public clsOrders(OrderDTO oDTO, enMode mode = enMode.AddNew)
        {
            ODTO = oDTO;
            Mode = mode;
        }
        
        public static List<OrderDTO> GetAllOrders()
        {
            return OrderData.GetAllOrders();
        }

        private bool AddOreder()
        {
            ODTO.OrderID = OrderData.CreateOrder(ODTO);
            return ODTO.OrderID != 0;
        }

        public static clsOrders Find(int orderid)
        {
            OrderDTO orDTO= OrderData.GetOrderByID(orderid);

            if(orDTO != null)
            {
                return new clsOrders(orDTO,enMode.Update);
            }

            return null;
        }

        public bool Save()
        {
            if (Mode == enMode.AddNew)
            {
                if (AddOreder()) 
                {
                    Mode = enMode.Update;
                    return true;
                }
                
            }
            else if (Mode == enMode.Update)
            {
                return OrderData.UpdateOrder(ODTO);
            }

            return false;
        }

        public static bool DeleteOrder(int orderID)
        {
            return OrderData.DeleteOrder(orderID);
        }
    }
}

