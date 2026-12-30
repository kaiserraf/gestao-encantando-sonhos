using gesApi.src.shared.dtos.user;
using gesApi.src.benefitLunch.dtos.ticket;

namespace gesApi.src.benefitLunch.services.servicesInterface {
    public interface ITicketService {
        public Task<TicketRes> CreateTicket(TicketReq ticket);
        public Task<List<TicketRes>> CreateTicketsBatch(List<TicketReq> tickets);
        public Task<List<TicketRes>> ReadAllTickets();
        public Task<TicketRes> ReadTicketById(long id);
        public Task<List<TicketRes>> ReadTicketsByFilter(TicketFilters ticket);
        public Task<TicketRes> ClearedTicketById(long id);
        public Task<Boolean> DeleteTicket(long id);
        public Task<List<TicketRes>> ClearedTicketsByBuyer(long id);
    }
}