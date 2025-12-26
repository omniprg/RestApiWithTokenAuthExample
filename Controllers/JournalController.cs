using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestApplication1.EFModel;
using RestApplication1.Model;
using System.Security.Claims;

namespace RestApplication1.Controllers
{
    [Authorize]
    [ApiController]
    public class JournalController : Controller
    {
        private readonly TreeDbContext _context;
        private readonly IConfiguration _configuration;
        public JournalController(TreeDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("api.user.journal.getRange")]
        public async Task<ActionResult<MRange_MJournalInfo>> GetJournalRange([FromQuery] int skip,[FromQuery] int take,[FromBody] VJournalFilter? filter,CancellationToken ct)
        {
            var query = _context.JournalEntry.AsQueryable();

            // Применяем фильтры
            if (filter != null)
            {
                if (filter.From.HasValue)
                    query = query.Where(j => j.CreatedAt >= filter.From.Value);

                if (filter.To.HasValue)
                    query = query.Where(j => j.CreatedAt <= filter.To.Value);

                if (!string.IsNullOrWhiteSpace(filter.Search))
                    query = query.Where(j => j.Text.Contains(filter.Search));
            }

            query = query.OrderByDescending(j => j.CreatedAt);

            var totalCount = await query.CountAsync(ct);

            var items = await query.Skip(skip).Take(take)
                .Select(j => new MJournalInfo
                {
                    Id = j.Id,
                    EventId = j.EventId,
                    CreatedAt = j.CreatedAt
                })
                .ToListAsync(ct);

            return Ok(new MRange_MJournalInfo
            {
                Skip = skip,
                Count = totalCount,
                Items = items
            });
        }

        [HttpPost("api.user.journal.getSingle")]
        public async Task<ActionResult<MJournal>> GetJournalSingle([FromQuery] long id,CancellationToken ct)
        {
            var partnerIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var partnerName = User.Identity?.Name;
            var partnerCode = User.FindFirst("PartnerCode")?.Value;

            var entry = await _context.JournalEntry.AsNoTracking().Where(x => x.Id == id)
                .Select(x => new MJournal
                {
                    Id = x.Id,
                    EventId = x.EventId,
                    Text = x.Text,
                    CreatedAt = x.CreatedAt
                })
                .FirstOrDefaultAsync(ct);

            if (entry == null)
            {
                throw new SecureException($"Journal entry with ID {id} not found.");
            }

            return Ok(entry);
        }




    }
}
