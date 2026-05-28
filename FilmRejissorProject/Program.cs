using FilmRejissorProject.Data;
using FilmRejissorProject.Mappers;
using FilmRejissorProject.Mappers.Interfaces;
using FilmRejissorProject.Repostories;
using FilmRejissorProject.Repostories.Interfaces;
using FilmRejissorProject.Services;
using FilmRejissorProject.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FilmRejissorProject
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
            builder.Services.AddDbContext<AppDbContent>(options =>
     options.UseSqlServer(connectionString));

            // Register Repositories
            builder.Services.AddScoped<IFilmRepostory, FilmRepostory>();
            builder.Services.AddScoped<IDirectorRepostory, DirectorRepostory>();
            builder.Services.AddScoped<IActorRepostory, ActorRepostory>();
            builder.Services.AddScoped<IReviewRepostory, ReviewRepostory>();

            // Register Mappers
            builder.Services.AddScoped<IFilmMapper, FilmMapper>();
            builder.Services.AddScoped<IDirectorMapper, DirectorMapper>();
            builder.Services.AddScoped<IActorMapper, ActorMapper>();
            builder.Services.AddScoped<IReviewMapper, ReviewMapper>();

            // Register Services
            builder.Services.AddScoped<IFilmService, FilmService>();
            builder.Services.AddScoped<IDirectorService, DirectorService>();
            builder.Services.AddScoped<IActorService, ActorService>();
            builder.Services.AddScoped<IReviewService, ReviewService>();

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
