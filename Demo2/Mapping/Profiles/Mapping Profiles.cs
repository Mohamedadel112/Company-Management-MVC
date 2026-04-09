using AutoMapper;
using BLL.DepartmentTransferObject.Departments;
using Presentation_Layer.View_Models;

namespace Presentation_Layer.Mapping.Profiles
{
    public class Mapping_Profiles : Profile
    {
        public Mapping_Profiles()
        {
            #region Department Module 

            CreateMap<DepartmentViewModel, DepartmentRequest>();
            //.ForMember(source=>source.Name , config=>config.MapFrom(dest=>dest.DepartmentName)  in case if Name Of Fieslds Different 

            CreateMap<DepartmentDetailsResponse, DepartmentViewModel>()
                .ForMember(S => S.CreationDate, config => config.MapFrom(d => d.CreateOn));

            CreateMap<DepartmentViewModel, DepartmentUpdateRequest>();
            #endregion
        }
    }
}
