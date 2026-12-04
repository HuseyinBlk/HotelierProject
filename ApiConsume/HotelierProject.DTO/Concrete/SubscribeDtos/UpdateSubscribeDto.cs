using HotelierProject.DTO.Abstract;

namespace HotelierProject.DTO.Concrete.SubscribeDtos;

public class UpdateSubscribeDto : IBaseDto
{
    public string MailAddress { get; set; }
}
