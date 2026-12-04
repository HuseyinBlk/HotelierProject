using HotelierProject.DataAccess.Abstract;
using HotelierProject.DataAccess.Concrete;
using HotelierProject.Entity.Concrete;

namespace HotelierProject.DataAccess.EntityFramework;

public class EfServiceDal : GenericDal<Service>, IServiceDal
{
    public EfServiceDal(AppDbContext context) : base(context)
    {
    }
}
