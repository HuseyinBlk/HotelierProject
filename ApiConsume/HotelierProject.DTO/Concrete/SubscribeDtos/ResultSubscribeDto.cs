using HotelierProject.DTO.Abstract;

namespace HotelierProject.DTO.Concrete.SubscribeDtos;

public class ResultSubscribeDto : IBaseDto
{
    public string MailAddress { get; set; }
}
