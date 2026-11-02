using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using gesApi.src.Data.ModelsEFCore;
using GesApi.src.DTOs.Buyer;
using GesApi.src.DTOs.Employee;

namespace GesApi.src.Data.DataInterface {
    public interface IBuyerData {
        public Task<Buyer> CreateBuyer(Buyer buyer);
        public Task<List<Buyer>> ReadAllBuyers();
        public Task<Buyer> ReadBuyerById(long id);
        public Task<List<Buyer>> ReadBuyersByFilter(BuyerFilter buyer);
        public Task<Buyer> UpdateBuyerById(BuyerFilter buyer, long id);
        public Task<bool> DeleteBuyerById(long id);
    }
}