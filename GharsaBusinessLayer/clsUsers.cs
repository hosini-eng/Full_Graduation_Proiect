using GharsahDataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace GharsaBusinessLayer
{
    public class clsUser
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public UserDTO UDTO { get { return new UserDTO(this.UserID,this.PersonID,this.UserName,this.Password,this.IsActive,this.Role); } }

        public int UserID { get; set; }
        public int PersonID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }
        public string Role { get; set; }

        public clsUser(UserDTO dto, enMode mode = enMode.AddNew)
        {
            this.UserID = dto.UserID;
            this.PersonID = dto.PersonID;
            this.UserName = dto.UserName;
            this.Password = dto.Password;
            this.IsActive = dto.IsActive;
            this.Role = dto.Role;
            this.Mode = mode;
        }

        private bool AddUser()
        {
            this.UserID = UserData.AddUser(UDTO);
            return this.UserID != -1;
        }

        public static bool Is_Username_Exists(string username)
        {
            return UserData.Is_username_Unoque(username);
        }
        private bool UpdateUser(UserDTO udto)
        {
            return UserData.UpdateUser(UDTO);
        }
        public static clsUser Find(int UserID)
        {
            UserDTO user = UserData.GetUserByID(UserID);
            if (user != null)
            {
                return new clsUser(user,enMode.Update);
            }
            return null;
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (AddUser())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return UpdateUser(UDTO);


            }
            return false;
        }
        //public bool Save()
        //{
        //    if (Mode == enMode.AddNew)
        //    {
        //        UserID = UserData.AddUser(UDTO);
        //        return UserID != -1;
        //    }
        //    else
        //    {
        //        return UserData.UpdateUser(UDTO);
        //    }
        //}

        public static bool DeleteUser(int userID)
        {
            return UserData.DeleteUser(userID);
        }

        public static List<UserDTO> GetAllUsers()
        {
            return UserData.GetAllUsers();
        }
    }

}
