using gesApi.src.shared.data.modelsEFCore;
using gesApi.src.shared.dtos.user;
using gesApi.src.benefitLunch.dtos.ticket;

namespace gesApi.src.benefitLunch.data.dataInterface {
    public interface ITicketsData {
        public Task<Ticket> CreateTicket(Ticket ticket);
        public Task<List<Ticket>> CreateTicketsBatch(List<Ticket> tickets);
        public Task<List<Ticket>> ReadAllTickets();
        public Task<Ticket> ReadTicketById(long id);
        public Task<List<Ticket>> ReadTicketsByFilter(TicketFilters ticket);
        public Task<Ticket> ClearedTicketById(long id, bool cleared, DateTime clearedDate);
        public Task<Boolean> DeleteTicketById(long id);
        public Task<List<Ticket>> ClearedTicketsByBuyer(long id, bool cleared, DateTime clearedDate);
    }
}