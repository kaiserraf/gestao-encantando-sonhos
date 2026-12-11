using gesApi.src.shared.dtos.user;
using gesApi.src.benefitLunch.dtos.ticket;

namespace gesApi.src.shared.services.servicesInterface {
    public interface IUserAuthService {
        public Task<UserRes> RegisterService(LoginRegisterReq user);
        public Task<UserRes> LoginService(LoginUserReq user);
        public Task<bool> Logout(string token);
        public Task<UserRes> RefreshToken(string token);
    }
}