using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebApplicationData.Data;
using WebApplicationData.Interfaces;

namespace WebApplicationData.Repositories
{
    public interface IWebRepository : IRepository
    {
        Task<WebApplicationUser?> GetUserByEmailAsync(string email);
    }
}