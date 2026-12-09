using GesApi.src.DTOs.Buyer;
using GesApi.src.DTOs.Employee;

namespace GesApi.src.Services.ServicesInterface {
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