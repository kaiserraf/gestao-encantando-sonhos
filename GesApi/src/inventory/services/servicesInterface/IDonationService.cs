using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GesApi.src.inventory.dtos.donation;

namespace GesApi.src.inventory.services.servicesInterface {
    public interface IDonationService {
        public Task<DonationRes> CreateDonation(DonationReq donation);
        public Task<List<DonationRes>> ReadAllDonations();
        public Task<DonationRes> ReadDonationById(long id);
    }
}