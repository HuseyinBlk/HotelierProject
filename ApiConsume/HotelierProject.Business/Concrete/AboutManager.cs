using HotelierProject.DataAccess.Abstract;
using HotelierProject.DataAccess.UnitOfWork;
using HotelierProject.DTO.Concrete.AboutDtos;
using HotelierProject.Entity.Concrete;

namespace HotelierProject.Business.Concrete;

public class AboutManager(IAboutDal aboutDal, IUnitOfWork unitOfWork) : GenericManager<About,ResultAboutDto,CreateAboutDto,UpdateAboutDto>(aboutDal, unitOfWork)
{
    
}