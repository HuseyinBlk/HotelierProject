using HotelierProject.Entity.Common;

namespace HotelierProject.Entity.Concrete;

public class About : BaseEntity
{
    public string Title1 { get; set; }
    public string Title2 { get; set; }
    public string Description { get; set; }
    public int RoomCount { get; set; }
    public int StaffCount { get; set; }
    public int ClientCount { get; set; }
}