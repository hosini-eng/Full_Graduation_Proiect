using GharsahDataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GharsaBusinessLayer
{
    public class clsProjects
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public ProjectDTO PDTO { get; }

        public clsProjects(ProjectDTO pDTO, enMode mode = enMode.AddNew)
        {
            PDTO = pDTO;
            Mode = mode;
        }

        public bool Save()
        {
            if (Mode == enMode.AddNew)
            {
                PDTO.ProjectID = ProjectData.CreateProject(PDTO);
                Mode = enMode.Update;
                return PDTO.ProjectID > 0;
            }
            else if (Mode == enMode.Update)
            {
                return ProjectData.UpdateProject(PDTO);
            }

            return false;
        }

        public static List<ProjectDTO> GetAllProjects()
        {
            return ProjectData.GetAllProjects();
        }
        public static List<ProjectDTO> GetAllAcceptableProjects()
        {
            return ProjectData.GetAllAcceptableProjects();
        }
        public static List<ProjectDTO> GetAllNotAcceptableProjects()
        {
            return ProjectData.GetAllNotAcceptableProjects();
        }

        //public static List<FundingRequestDto> GetFundingsByfarmerid(int farmerid)
        //{
        //    return ProjectData.GetFundingRequestsByfarmerid(farmerid);
        //}
        public static List<ProjectDTO> GetProjectsByID(int farmerid)
        {
            return ProjectData.GetProjectsByFarmerID(farmerid);
        }
        public static ProjectDTO GetProjectsByProID(int projectid)
        {
            return ProjectData.GetProjectByID(projectid);
        }
        public static ProjectDTO GetFirstProjectsByfarmerID(int farmerid)
        {
            return ProjectData.GetFirstProjectByfarmerID(farmerid);
        }
        public static bool DeleteProject(int projectID)
        {
            return ProjectData.DeleteProject(projectID);
        }
        public static decimal CoveragePercentageByProject(int projectID)
        {
            return ProjectData.GetCoveragePercentage(projectID);
        }
        public static bool UpdateImagePath(int proID, string imagepath)
        {
            return ProjectData.UpdateImagePathProject(proID, imagepath);
        }
        public static bool UpdateAccept(int proID, bool is_accept)
        {
            return ProjectData.UpdateAcceptProject(proID, is_accept);
        }
        public static bool UpdateAssignSupervisorToProject(int projectid,int superid)
        {
            return ProjectData.AssignSupervisorToProject(projectid, superid);
        }
        public static bool UpdateProjectStatus(int projectid,string status)
        {
            return ProjectData.UpdateProjectStatus(projectid, status);
        }
        public static bool AddProjectDocument(int proID , string documenttype,string filepath)
        {
            return ProjectData.AddDocumentPathProject(proID, documenttype,filepath) !=0;
        }
        public static bool? CheckAcceptablePro(int proid)
        {
            return ProjectData.CheckAcceptablePro(proid);
        }
        public static List<string> get_document_projectbybId(int projectid)
        {
            
            return ProjectData.GetDocumentProjectByID(projectid);
           
        }
    }
}
