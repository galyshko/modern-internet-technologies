using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebApplication1.WebApplicationData.Data;
using WebApplicationData.Interfaces;

namespace WebApplicationData.Repositories
{
    public class WebRepository : BaseSqlServerRepository<WebApplicationDbContext>, IWebRepository
    {
        public WebRepository(WebApplicationDbContext db) : base(db)
        {
        }

        public async Task<WebApplicationUser?> GetUserByEmailAsync(string email)
        {
            return await FirstOrDefaultAsync<WebApplicationUser>(u => u.Email == email);
        }
    }
}
