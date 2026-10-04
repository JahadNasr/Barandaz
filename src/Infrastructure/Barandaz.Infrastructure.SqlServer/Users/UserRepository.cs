using Barandaz.Domian.Common;
using Barandaz.Domian.Framework;
using Barandaz.Domian.IRepositories;
using Barandaz.Domian.User;
using Barandaz.Infrastructure.SqlServer.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barandaz.Infrastructure.SqlServer.Users
{
    public class UserRepository : IUserRepository
    {
        private readonly BarandazDbContext _context;
        public UserRepository(BarandazDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(User entity, CancellationToken ct = default)
        {
            if (entity == null)
                throw new NullReferenceException();
            await _context.AddAsync(entity, ct);
            await _context.SaveChangesAsync();
        }

        public async Task<User?> GetByIdAsync(UserId id, CancellationToken ct = default)
        {
            if (id == null)
                throw new NullReferenceException();

            return await _context.Users.SingleOrDefaultAsync(x => x.Id == id);
        }

        public async Task<User?> GetByPhoneNumberAsync(Phone phone, CancellationToken ct = default)
        {
            if (phone == null)
                throw new NullReferenceException();

            return await _context.Users.SingleOrDefaultAsync(x => x.PhoneNumber == phone);
        }

        public async void Remove(User entity)
        {
            if (entity == null)
                throw new NullReferenceException();

            _context.Users.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async void Update(User entity)
        {
            if (entity == null)
                throw new NullReferenceException();

            _context.Users.Update(entity);
            await _context.SaveChangesAsync();
        }
    }
}
