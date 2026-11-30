using HotelierProject.DTO.Concrete.AppUserDtos;
using HotelierProject.Entity.Concrete;

namespace HotelierProject.Business.Abstract;

public interface ITokenService
{
    Task<TokenResponseDto> CreateTokenAsync(AppUser user);
}