using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Threading.Tasks;
using gesApi.src.shared.utils.exceptions;
using GesApi.src.inventory.data.dataInterface;
using GesApi.src.inventory.dtos.donation;
using GesApi.src.inventory.services.servicesInterface;
using GesApi.src.shared.data.modelsEFCore;

namespace GesApi.src.inventory.services {
    public class DonationService : IDonationService {
        private readonly IDonationData _donationData;
        public DonationService(IDonationData donationData) {
            _donationData = donationData;
        }

        public async Task<DonationRes> CreateDonation(DonationReq donation) {
            if (donation.QuantityAdded <= 0) {
                throw new ValueOutOfRangeException("VALOR NÃO PODE SER MENOR OU IGUAL A ZERO");
            }
            // buyValue pode ser zero 
            // ou você ganha o produto ou compra, se ganha o valor de compra é zero
            if (donation.BuyValue < 0) {
                throw new ValueOutOfRangeException("VALOR NÃO PODE SER MENOR QUE ZERO");
            }
            Donation d = new Donation(
                productId: donation.ProductId,
                donationDate: DateTime.UtcNow,
                buyValue: donation.BuyValue,
                origin: donation.Origin,
                quantityAdded: donation.QuantityAdded
            );
            await _donationData.CreateDonation(d);
            return TransformToResponse(d);
        }

        public async Task<List<DonationRes>> ReadAllDonations() {
            List<Donation> data = await _donationData.ReadAllDonations();
            return data.Select(TransformToResponse).ToList();
        }

        public async Task<DonationRes> ReadDonationById(long id) {
            Donation data = await _donationData.ReadDonationById(id);
            if (data is null) throw new KeyNotFoundException("DOAÇÃO NÃO ENCONTRADA");
            return TransformToResponse(data);
        }

        public static DonationRes TransformToResponse(Donation donation) {
            return new DonationRes(
                id: donation.Id,
                productId: donation.ProductId,
                quantityAdded: donation.QuantityAdded,
                buyValue: donation.BuyValue,
                origin: donation.Origin
            );
        }
    }
}