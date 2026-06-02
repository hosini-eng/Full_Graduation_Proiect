using System.Data;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using GharsahDataAccess;

namespace GharsaBusinessLayer
{

    public class clsPeople
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        // تحويل الكائن إلى DTO
        public PeopleDTO PDTO
        {
            get
            {
                return new PeopleDTO(
                    this.PersonID,
                    this.FirstName,
                    this.SecondName,
                    this.ThirdName,
                    this.LastName,
                    this.DateOfBirth,
                    this.Gender,
                    this.PhoneNumber,
                    this.Email,
                    this.Address,
                    this.ImagePath,
                    this.CreatedAt,
                    this.EditAt,
                    this.CityID
                );
            }
        }

        public AddPersonRequest AddPerPDO
        {
            get
            {
                return new AddPersonRequest(
                    this.FirstName,
                    this.SecondName,
                    this.ThirdName,
                    this.LastName,
                    this.DateOfBirth,
                    this.Gender,
                    this.PhoneNumber,
                    this.Email,
                    this.Address,
                    this.ImagePath,
                    this.CityID,
                    this.Role,
                    this.FarmSize,
                    this.CropType,
                    this.BusinessName,
                    this.InvestmentAmount
                );
            }
        }


        // خصائص People
        public int PersonID { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string? ThirdName { get; set; }
        public string? LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public byte Gender { get; set; }
        public string PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? ImagePath { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime EditAt { get; set; }
        public int CityID { get; set; }
        public string Role { get; set; }
        public string? FarmSize { get; set; }
        public string? CropType { get; set; }
        public string? BusinessName { get; set; }
        public decimal? InvestmentAmount { get; set; }

        //private CitiesData CitiesData { get; set; }

        // Constructor
        public clsPeople(PeopleDTO PDTO, enMode cMode = enMode.AddNew)
        {
           // this.PersonID = PDTO.PersonID;
            this.FirstName = PDTO.FirstName;
            this.SecondName = PDTO.SecondName;
            this.ThirdName = PDTO.ThirdName;
            this.LastName = PDTO.LastName;
            this.DateOfBirth = PDTO.DateOfBirth;
            this.Gender = PDTO.Gender;
            this.PhoneNumber = PDTO.PhoneNumber;
            this.Email = PDTO.Email;
            this.Address = PDTO.Address;
            this.ImagePath = PDTO.ImagePath;
            this.CreatedAt = PDTO.CreatedAt;
            this.EditAt = PDTO.EditAt;

            this.Mode = cMode;
        }

        public clsPeople(AddPersonRequest addPersonRequest, enMode cMode = enMode.AddNew)
        {
          //  this.PersonID = addPersonRequest.PersonID;
            this.FirstName = addPersonRequest.FirstName;
            this.SecondName = addPersonRequest.SecondName;
            this.ThirdName = addPersonRequest.ThirdName;
            this.LastName = addPersonRequest.LastName;
            this.DateOfBirth = addPersonRequest.DateOfBirth;
            this.Gender = addPersonRequest.Gender;
            this.PhoneNumber = addPersonRequest.PhoneNumber;
            this.Email = addPersonRequest.Email;
            this.Address = addPersonRequest.Address;
            this.ImagePath = addPersonRequest.ImagePath;
            this.CityID = addPersonRequest.CityID;
            this.Role = addPersonRequest.Role;
            this.FarmSize = addPersonRequest.FarmSize;
            this.CropType = addPersonRequest.CropType;
            this.BusinessName = addPersonRequest.BusinessName;
            this.InvestmentAmount = addPersonRequest.InvestmentAmount;

            this.Mode = cMode;
        }

        // استدعاء بيانات جميع الأشخاص باستخدام الكود الخاص بـ PeopleData
        public static List<PeopleDTO> GetAllPeople()
        {
            return PeopleData.GetAllPeople();
        }

        public static List<CitiesDTO> GetAllCities()
        {
            return CitiesData.GetAllCities();
        }
        public static List<RoleDTO> GetAllRoles()
        {
            return RoleData.GetAllRoles();
        }

        private bool AddPerson()
        {
            // استدعاء الطبقة الخاصة ببيانات الأشخاص
            this.PersonID = PeopleData.AddPersonAndDetails(AddPerPDO);
            return this.PersonID != -1;
        }

        private bool UpdatePerson(int PersonID)
        {
            return PeopleData.UpdatePerson(AddPerPDO,PersonID);
        }

       public static bool Is_PhoneNo_Unique(string phone_no)
        {
            return PeopleData.Is_phoneNo_Unoque(phone_no);
        }

        public static bool DeletePerson(int PersonID,string Role)
        {
            return PeopleData.DeletePerson(PersonID,Role);
        }

        public bool Save(int PersonID=-1)
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if(AddPerson())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return UpdatePerson(PersonID);


            }

            return false;
        
        }

        public static clsPeople Find(int PersonId)
        {
            PeopleDTO peoDTO = PeopleData.GetPersonByID(PersonId);

            if (peoDTO != null)
            {
                return new clsPeople(peoDTO, enMode.Update);
            }
            else
                return null;

        }
       
    }

}
