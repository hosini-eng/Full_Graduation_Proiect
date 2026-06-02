using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GharsahDataAccess;


namespace GharsaBusinessLayer
{
    public class clsAnswers
    {
        public enum enMode { AddNew, Update };
        public enMode Mode = enMode.AddNew;

        public AnswerDTO ADTO
        {
            get => new AnswerDTO(AnswerID, QuestionID, FarmerID, Content, CreatedAt, QuestionContent, FarmSize, CropType);
        }

        public int AnswerID { get; set; }
        public int QuestionID { get; set; }
        public int FarmerID { get; set; }
        public string? Content { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? QuestionContent { get; set; }
        public string? FarmSize { get; set; }
        public string? CropType { get; set; }

        public clsAnswers(AnswerDTO adto, enMode mode = enMode.AddNew)
        {
            AnswerID = adto.AnswerID;
            QuestionID = adto.QuestionID;
            FarmerID = adto.FarmerID;
            Content = adto.Content;
            CreatedAt = adto.CreatedAt;
            QuestionContent = adto.QuestionContent;
            FarmSize = adto.FarmSize;
            CropType = adto.CropType;
            Mode = mode;
        }

        public static List<AnswerDTO> GetAllAnswers() => AnswerData.GetAllAnswers();

        // Answers Business Logic
        public static bool Delete_Answer(int answerID)
        {
            return AnswerData.DeleteAnswer(answerID);
        }

        private bool AddAnswer()
        {
            AnswerID = AnswerData.CreateAnswer(ADTO);
            return AnswerID != -1;
        }
        public bool Save()
        {
            if (Mode == enMode.AddNew)
            {
                if (AddAnswer())
                {
                    Mode = enMode.Update;
                    return true;
                }
                return false;
            }
            else if (Mode == enMode.Update)
            {
                return AnswerData.UpdateAnswer(AnswerID, Content ?? string.Empty);
            }
            return false;
        }
    }
}
