using HotelierProject.DataAccess.Abstract;
using HotelierProject.DataAccess.Concrete;
using HotelierProject.Entity.Concrete;

namespace HotelierProject.DataAccess.EntityFramework;

public class EfAboutDal(AppDbContext context) : GenericDal<About>(context), IAboutDal
{
    
}