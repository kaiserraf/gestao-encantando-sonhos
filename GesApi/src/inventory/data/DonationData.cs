using gesApi.src.shared.config;
using gesApi.src.shared.data.modelsEFCore;
using GesApi.src.inventory.data.dataInterface;
using GesApi.src.shared.data.modelsEFCore;
using Microsoft.EntityFrameworkCore;

namespace GesApi.src.inventory.data {
    public class DonationData : IDonationData {
        private readonly GesContext _context;
        public DonationData(GesContext context) {
            _context = context;
        }
        public async Task<Donation> CreateDonation(Donation donation) {
            // abre uma transação explicita que será descartada no fim do metodo (mesmo com erro)
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try {
                Products product = await _context.Products.FindAsync(donation.ProductId);
                if (product is null) throw new KeyNotFoundException("PRODUTO NÃO ENCONTRADO");

                product.Quantity += donation.QuantityAdded;
                await _context.Donations.AddAsync(donation);
                await _context.SaveChangesAsync();

                // confirma a transação no banco (atualização estoque + donation)
                await transaction.CommitAsync();
                return donation;
            }
            catch {
                // desfaz as operações do try
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<List<Donation>> ReadAllDonations() {
            return await _context.Donations
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Donation> ReadDonationById(long id) {
            return await _context.Donations
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id);
        }
    }
}