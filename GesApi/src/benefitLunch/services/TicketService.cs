using gesApi.src.shared.data.modelsEFCore;
using gesApi.src.shared.dtos.user;
using gesApi.src.benefitLunch.dtos.ticket;
using gesApi.src.shared.data.dataInterface;
using gesApi.src.benefitLunch.data.dataInterface;
using gesApi.src.shared.services.servicesInterface;
using gesApi.src.benefitLunch.services.servicesInterface;

namespace gesApi.src.benefitLunch.services {
    public class TicketService : ITicketService {
        private readonly ITicketsData _ticketData;
        public TicketService(ITicketsData ticketData) {
            _ticketData = ticketData;
        }

        public async Task<TicketRes> ClearedTicketById(long id) {
            DateTime clearedDate = DateTime.UtcNow;
            Ticket data = await _ticketData.ClearedTicketById(id, true, clearedDate);
            return TransformToResponse(data);
        }

        public async Task<TicketRes> CreateTicket(TicketReq ticket) {
            Ticket t = new Ticket(
                buyDate: DateTime.UtcNow,
                cleared: ticket.Cleared,
                mealId: ticket.MealId,
                buyerId: ticket.BuyerId
            );
            
            Ticket data = await _ticketData.CreateTicket(t);
            return TransformToResponse(data);
        }

        public async Task<List<TicketRes>> CreateTicketsBatch(List<TicketReq> tickets) {
            DateTime buyDate = DateTime.UtcNow;
            List<Ticket> entities = tickets.Select(ticket => new Ticket(
                buyDate: buyDate,
                cleared: ticket.Cleared,
                mealId: ticket.MealId,
                buyerId: ticket.BuyerId
            )).ToList();

            List<Ticket> created = await _ticketData.CreateTicketsBatch(entities);
            return created.Select(TransformToResponse).ToList();
        }

        public async Task<Boolean> DeleteTicket(long id) {
            return await _ticketData.DeleteTicketById(id);
        }

        public async Task<List<TicketRes>> ReadAllTickets() {
            List<Ticket> data = await _ticketData.ReadAllTickets();
            return data.Select(TransformToResponse).ToList();
        }

        public async Task<TicketRes> ReadTicketById(long id) {
            Ticket data = await _ticketData.ReadTicketById(id);
            return TransformToResponse(data);
        }

        public async Task<List<TicketRes>> ReadTicketsByFilter(TicketFilters ticket) {
            if(ticket.BuyDateStart.HasValue) { 
                ticket.BuyDateStart = DateTime.SpecifyKind(ticket.BuyDateStart.Value, DateTimeKind.Utc);
            }
            if(ticket.BuyDateEnd.HasValue) { 
                ticket.BuyDateEnd = DateTime.SpecifyKind(ticket.BuyDateEnd.Value, DateTimeKind.Utc);
            }

            List<Ticket> data = await _ticketData.ReadTicketsByFilter(ticket);
            return data.Select(TransformToResponse).ToList();
        }

        public async Task<List<TicketRes>> ClearedTicketsByBuyer(long id) {
            DateTime clearedDate = DateTime.UtcNow;
            List<Ticket> data = await _ticketData.ClearedTicketsByBuyer(id, true, clearedDate);
            return data.Select(TransformToResponse).ToList();
        }

        public static TicketRes TransformToResponse(Ticket ticket) {
            return new TicketRes(
                ticket.Id,
                ticket.BuyDate,
                ticket.Cleared,
                ticket.ClearedDate,
                ticket.MealId,
                ticket.BuyerId
            );
        }
    }
}