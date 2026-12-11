using gesApi.src.shared.data.modelsEFCore;
using gesApi.src.benefitLunch.dtos.buyer;

namespace gesApi.src.benefitLunch.data.dataInterface {
    public interface IBuyerData {
        public Task<Buyer> CreateBuyer(Buyer buyer);
        public Task<List<Buyer>> CreateBuyerBatch(List<Buyer> buyers);
        public Task<List<Buyer>> ReadAllBuyers();
        public Task<Buyer> ReadBuyerById(long id);
        public Task<List<Buyer>> ReadBuyersByFilter(BuyerFilter buyer);
        public Task<Buyer> UpdateBuyerById(BuyerFilter buyer, long id);
        public Task<bool> DeleteBuyerById(long id);
    }
}