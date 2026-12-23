using gesApi.src.benefitLunch.dtos.buyer;
using gesApi.src.shared.dtos.employee;

namespace gesApi.src.benefitLunch.services.servicesInterface {
    public interface IBuyerService {
        public Task<BuyerReqRes> CreateBuyer(BuyerReqRes buyer);
        public Task<List<BuyerReqRes>> CreateBuyersBatch(List<BuyerReqRes> buyers);
        public Task<List<BuyerReqRes>> ReadAllBuyers();
        public Task<BuyerReqRes> ReadBuyerById(long id);
        public Task<List<BuyerReqRes>> ReadBuyersByFilter(BuyerFilter buyer);
        public Task<BuyerReqRes> UpdateBuyerById(BuyerFilter buyer, long id);
        public Task<Boolean> DeleteBuyerById(long id);
    }
}