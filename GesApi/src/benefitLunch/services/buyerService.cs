using System.Security.Cryptography.Xml;
using gesApi.src.shared.data.modelsEFCore;
using gesApi.src.shared.data.dataInterface;
using gesApi.src.benefitLunch.data.dataInterface;
using gesApi.src.benefitLunch.dtos.buyer;
using gesApi.src.shared.dtos.employee;
using gesApi.src.shared.services.servicesInterface;
using gesApi.src.benefitLunch.services.servicesInterface;

namespace gesApi.src.benefitLunch.services {
    public class BuyerService : IBuyerService {
        private readonly IBuyerData _buyerData;
        public BuyerService(IBuyerData buyerData) {
            _buyerData = buyerData;
        }

        public async Task<BuyerReqRes> CreateBuyer(BuyerReqRes buyer) {
            Buyer b = new Buyer(
                name: buyer.Name,
                phone: buyer.Phone,
                employeeId: buyer.EmployeeId,
                leadBuyerId: buyer.LeadBuyerId
            ); 
            Buyer data = await _buyerData.CreateBuyer(b);
            return TransformToResponse(data);
        }

        public async Task<Boolean> DeleteBuyerById(long id) {
            return await _buyerData.DeleteBuyerById(id);
        }

        public async Task<List<BuyerReqRes>> ReadAllBuyers() {
            List<Buyer> data = await _buyerData.ReadAllBuyers();
            return data.Select(TransformToResponse).ToList();
        }

        public async Task<BuyerReqRes> ReadBuyerById(long id) {
            Buyer data = await _buyerData.ReadBuyerById(id);
            return TransformToResponse(data);
        }

        public async Task<List<BuyerReqRes>> ReadBuyersByFilter(BuyerFilter buyer) {
            List<Buyer> data = await _buyerData.ReadBuyersByFilter(buyer);
            return data.Select(TransformToResponse).ToList();
        }

        public async Task<BuyerReqRes> UpdateBuyerById(BuyerFilter buyer, long id) {
            Buyer data = await _buyerData.UpdateBuyerById(buyer, id);
            return TransformToResponse(data);
        }


        public static BuyerReqRes TransformToResponse(Buyer buyer) {
            return new BuyerReqRes(
                name: buyer.Name,
                phone: buyer.Phone,
                employeeId: buyer.EmployeeId,
                leadBuyerId: buyer.LeadBuyerId,
                id: buyer.Id
            );
        }

        public async Task<List<BuyerReqRes>> CreateBuyersBatch(List<BuyerReqRes> buyers) {
            List<Buyer> buyersList = buyers.Select(buyer => new Buyer(
                name: buyer.Name,
                phone: buyer.Phone,
                employeeId: buyer.EmployeeId,
                leadBuyerId: buyer.LeadBuyerId
            )).ToList();

            List<Buyer> data = await _buyerData.CreateBuyerBatch(buyersList);
            return data.Select(TransformToResponse).ToList();
        }
    }
}