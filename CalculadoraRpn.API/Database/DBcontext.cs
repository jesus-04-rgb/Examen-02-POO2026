using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace CalculadoraRpn.API.Database
{
    public class DBcontext
    {
        private DbContextOptions<CalculadoraDbContext> options;

        public DBcontext(DbContextOptions<CalculadoraDbContext> options)
        {
            this.options = options;
        }
    }
}