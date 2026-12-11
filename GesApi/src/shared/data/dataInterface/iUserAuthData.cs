using gesApi.src.shared.dtos.user;
using gesApi.src.benefitLunch.dtos.ticket;
using gesApi.src.shared.data.modelsEFCore;

namespace gesApi.src.shared.data.dataInterface {
    public interface IUserAuthData {
        public Task<Employee> Register(Employee user);
        public Task<Employee> Login(string cpf);
        public Task<RefreshTokens> FindRefreshTokenAndEmployee(string token);
        public Task<bool> DeleteRefreshToken(string token);
        public Task<bool> CreateRefreshToken(RefreshTokens refreshTokens);
        public Task<bool> VerifyCpf(string cpf);
    }
}