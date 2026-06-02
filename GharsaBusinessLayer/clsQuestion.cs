using GharsahDataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GharsaBusinessLayer
{
    public class clsQuestions
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public QuestionDTO QDTO { get; }

        public clsQuestions(QuestionDTO qDTO, enMode mode = enMode.AddNew)
        {
            QDTO = qDTO;
            Mode = mode;
        }


        private bool AddQuestion()
        {
            QDTO.QuestionID = QuestionData.CreateQuestion(QDTO);
            return QDTO.QuestionID != -1;

        }
        public bool Save()
        {
            if (Mode == enMode.AddNew)
            {
                if(AddQuestion())
                {
                    Mode = enMode.Update;
                    return true;
                }
            }
            else if (Mode == enMode.Update)
            {
                return QuestionData.UpdateQuestion(QDTO);
            }

            return false;
        }
        public static bool DeleteQuestion(int questionid)
        {
            return QuestionData.DeleteQuestion(questionid);
        }
        public static List<QuestionDTO> GetAllQuestions()
        {
            return QuestionData.GetAllQuestions();
        }
    }
}
