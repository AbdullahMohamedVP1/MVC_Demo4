using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using MVC_Demo_S04.Repositories.Interfaces;
using MVC_Demo_S04.Services.Interfaces;
using MVC_Demo_S04.Contexts;
using MVC_Demo_S04.Entites;
using System.Linq.Expressions;

namespace MVC_Demo_S04.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> AddAsync(Member entity, CancellationToken ct = default)
        {
            _dbContext.Members.Add(entity);
            return await SaveAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
      => await _dbContext.Members.AsNoTracking().AnyAsync(predicate, ct);

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default) => await _dbContext.Members.AsNoTracking().ToListAsync(ct);

        public async Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int id, DateTime now, CancellationToken ct)
        {
            return await _dbContext.Members.AsNoTracking()
            .Include(m => m.MemberSubscriptions
            .Where(ms => ms.EndDate > now))
            .OrderBy(ms => ms.StartDate)
            .Take(1)
            .ThenInclude(ms => ms.Plan)
            .FirstOrDefaultAsync(m => m.Id == id, ct);
        }
        private async Task<int> SaveAsync(CancellationToken ct)
        {
            try
            {
                return await _dbContext.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"{ex}");
                return 0;
            }
        }
    }
}
