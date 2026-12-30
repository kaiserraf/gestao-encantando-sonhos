using gesApi.src.shared.config;
using gesApi.src.shared.data.dataInterface;
using gesApi.src.shared.dtos.user;
using gesApi.src.benefitLunch.dtos.ticket;
using gesApi.src.shared.data.modelsEFCore;
using Microsoft.EntityFrameworkCore;

namespace gesApi.src.shared.data {
    public class UserAuthData : IUserAuthData {

        private readonly GesContext _context;
        public UserAuthData(GesContext context) {
            _context = context;
        }

        public async Task<Employee> Register(Employee user) {
            await _context.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<Employee> Login(string cpf) {
            return await _context.Employees
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Cpf == cpf);
        }

        public async Task<RefreshTokens> FindRefreshTokenAndEmployee(string token) {
            return await _context.RefreshTokens
                .AsNoTracking()
                .Include(y => y.Employee)
                .FirstOrDefaultAsync(x => x.Token == token);
        }

        public async Task<bool> CreateRefreshToken(RefreshTokens refreshTokens) {
            await _context.RefreshTokens.AddAsync(refreshTokens);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> VerifyCpf(string cpf) {
            return await _context.Employees.AnyAsync(e => e.Cpf == cpf);
        }

        public async Task<bool> DeleteRefreshToken(string token) {
            RefreshTokens refreshToken = await _context.RefreshTokens
                    .FirstOrDefaultAsync(t => t.Token == token);
            if(refreshToken is null) return false;
            _context.Remove(refreshToken);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}