using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NewsApi.Domaim.Identitiy.Account;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewsApi.Infastrucre.IdentityInfa
{
 public class identityDbContext:IdentityDbContext<Account>
    {
        public identityDbContext(DbContextOptions<identityDbContext>options)
            :base(options) { }
        DbSet<Account> Account { get; set; } 
    }
}
