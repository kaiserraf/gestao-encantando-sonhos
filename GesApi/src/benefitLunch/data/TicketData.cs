using gesApi.src.shared.config;
using gesApi.src.shared.data.modelsEFCore;
using gesApi.src.benefitLunch.dtos.ticket;
using gesApi.src.benefitLunch.data.dataInterface;
using Microsoft.EntityFrameworkCore;
using gesApi.src.shared.utils.exceptions;

namespace gesApi.src.benefitLunch.data {
    public class TicketData : ITicketsData {
        private readonly GesContext _context;
        public TicketData(GesContext context) {
            _context = context;
        }

        public async Task<Ticket> CreateTicket(Ticket ticket) {
            await _context.Tickets.AddAsync(ticket);
            await _context.SaveChangesAsync();
            return ticket;
        }

        public async Task<List<Ticket>> CreateTicketsBatch(List<Ticket> tickets) {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try {
                await _context.Tickets.AddRangeAsync(tickets);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return tickets;
            }
            catch {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<Boolean> DeleteTicketById(long id) {
            Ticket ticketDb = await _context.Tickets.FindAsync(id);
            if(ticketDb is null) throw new KeyNotFoundException("ESSE TICKET NÃO EXISTE");
            _context.Remove(ticketDb);
            _context.SaveChanges();
            return true;
        }

        public async Task<List<Ticket>> ReadAllTickets() {
            return await _context.Tickets
                .AsNoTracking()
                .OrderBy(t => t.Id)
                .ToListAsync();
        }

        public async Task<Ticket> ReadTicketById(long id) {
            return await _context.Tickets
                .AsNoTracking()
                .Where(t => t.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<List<Ticket>> ReadTicketsByFilter(TicketFilters ticket) {
            IQueryable<Ticket> query = _context.Tickets.AsNoTracking();

            if(ticket.Cleared.HasValue) query = query.Where(t => t.Cleared == ticket.Cleared.Value); 
            if(ticket.MealId.HasValue) query = query.Where(t => t.MealId == ticket.MealId.Value); 
            if(ticket.BuyerId.HasValue) query = query.Where(t => t.BuyerId == ticket.BuyerId.Value); 
            if(ticket.BuyDateStart.HasValue) query = query.Where(t => t.BuyDate >= ticket.BuyDateStart.Value); 
            if(ticket.BuyDateEnd.HasValue) query = query.Where(t => t.BuyDate <= ticket.BuyDateEnd.Value); 

            return await query.OrderByDescending(t => t.BuyDate).ToListAsync();
        }

        public async Task<Ticket> ClearedTicketById(long id, bool cleared, DateTime clearedDate) {
            Ticket ticket = await _context.Tickets.FindAsync(id);
            if(ticket is null) throw new KeyNotFoundException();
            if(ticket.Cleared == true) throw new ClearedException("ESSE INGRESSO JÁ FOI DADO BAIXA");

            ticket.Cleared = cleared;
            ticket.ClearedDate = clearedDate;

            await _context.SaveChangesAsync();

            return ticket;
        }

        // essa função foge da convenção de transaçẽos explicitas e ta tudo bem!
        public async Task<List<Ticket>> ClearedTicketsByBuyer(long id, bool cleared, DateTime clearedDate) {
            List<Ticket> tickets = await _context.Tickets
                .Where(t => t.BuyerId == id && t.Cleared == false).ToListAsync();

            foreach(Ticket ticket in tickets) {
                ticket.Cleared = cleared;
                ticket.ClearedDate = clearedDate;
            }

            await _context.SaveChangesAsync();
            
            return tickets;
        }
    }
}