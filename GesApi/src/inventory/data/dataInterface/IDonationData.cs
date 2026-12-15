using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GesApi.src.shared.data.modelsEFCore;

namespace GesApi.src.inventory.data.dataInterface {
    public interface IDonationData {
        public Task<Donation> CreateDonation(Donation donation);
        public Task<List<Donation>> ReadAllDonations();
        public Task<Donation> ReadDonationById(long id);
    }
}