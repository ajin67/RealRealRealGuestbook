using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RealRealRealGuestbook.Models;

namespace RealRealRealGuestbook.Data
{
    public class RealRealRealGuestbookContext : DbContext
    {
        public RealRealRealGuestbookContext (DbContextOptions<RealRealRealGuestbookContext> options)
            : base(options)
        {
        }

        public DbSet<RealRealRealGuestbook.Models.GuestEntry> GuestEntry { get; set; } = default!;
    }
}
