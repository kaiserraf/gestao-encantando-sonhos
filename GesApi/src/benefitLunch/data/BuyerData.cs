using gesApi.src.shared.config;
using gesApi.src.shared.data.modelsEFCore;
using gesApi.src.shared.data.dataInterface;
using gesApi.src.benefitLunch.data.dataInterface;
using gesApi.src.benefitLunch.dtos.buyer;
using gesApi.src.shared.dtos.employee;
using Microsoft.EntityFrameworkCore;

namespace gesApi.src.benefitLunch.data {
    public class BuyerData : IBuyerData {
        private readonly GesContext _context;
        public BuyerData(GesContext context) {
            _context = context;
        }

        public async Task<Buyer> CreateBuyer(Buyer buyer) {
            await _context.Buyers.AddAsync(buyer);
            await _context.SaveChangesAsync();
            return buyer;
        }

        public async Task<bool> DeleteBuyerById(long id) {
            Buyer buyer = await _context.Buyers.FindAsync(id);
            if(buyer is null) throw new KeyNotFoundException();
            _context.Remove(buyer);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Buyer>> ReadAllBuyers() {
            return await _context.Buyers
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<Buyer>> ReadBuyersByFilter(BuyerFilter buyer) {
            IQueryable<Buyer> query = _context.Buyers.AsNoTracking();

            if(buyer.EmployeeId.HasValue) query = query.Where(b => b.EmployeeId == buyer.EmployeeId.Value);
            if(buyer.Name is not null) query = query.Where(b => b.Name == buyer.Name);
            if(buyer.LeadBuyerId.HasValue) query = query.Where(b => b.LeadBuyerId == buyer.LeadBuyerId.Value);
            if(buyer.Phone is not null) query = query.Where(b => b.Phone == buyer.Phone);

            return await query.ToListAsync();
        }

        public async Task<Buyer> ReadBuyerById(long id) {
            return await _context.Buyers
                .AsNoTracking()
                .Where(b => b.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<Buyer> UpdateBuyerById(BuyerFilter buyer, long id) {
            Buyer dataBuyer = await _context.Buyers.FindAsync(id);

            if(dataBuyer is null) throw new KeyNotFoundException();
            
            if(buyer.Name is not null) dataBuyer.Name = buyer.Name;
            if(buyer.EmployeeId.HasValue) dataBuyer.EmployeeId = buyer.EmployeeId.Value;
            if(buyer.LeadBuyerId.HasValue) dataBuyer.LeadBuyerId = buyer.LeadBuyerId.Value;
            if(buyer.Phone is not null) dataBuyer.Phone = buyer.Phone;

            await _context.SaveChangesAsync();

            return dataBuyer;            
        }

        public async Task<List<Buyer>> CreateBuyerBatch(List<Buyer> buyers) {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try {
                await _context.Buyers.AddRangeAsync(buyers);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return buyers;
            }
            catch {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}