
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewaApi.AppHandler.ErrorHandler;
using NewaApi.AppHandler.Genrics.Intrefaces;
using NewaApi.AppHandler.Genrics.WorkGenrics;
using NewsApi.Domaim.Identitiy.Account;
using NewsApi.Infastrucre.AppInfa;
using NewsApi.Infastrucre.IdentityInfa;
using System.Security.Principal;

namespace News_APP
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddDbContext<AppDbContext>(
                 opt => opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
                 );
            builder.Services.AddDbContext<identityDbContext>(
               opt => opt.UseSqlServer(builder.Configuration.GetConnectionString("APPIdentitiyConnection"))
               );
            builder.Services.AddIdentity<Account, IdentityRole>()
                            .AddEntityFrameworkStores<identityDbContext>();
            builder.Services.AddScoped(typeof(IUnitOfWork), typeof(UnitOfWork));

            builder.Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = (actionContext) =>
                {
                    var errors = actionContext.ModelState.Where(p => p.Value.Errors.Count() > 0)
                                                         .SelectMany(p => p.Value.Errors)
                                                         .Select(e => e.ErrorMessage)
                                                         .ToArray();
                    var ValidationErrorResponse = new ApiValidationErrorResponse()
                    {
                        Errors = errors
                    };

                    return new BadRequestObjectResult(ValidationErrorResponse);
                };
            });
            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
