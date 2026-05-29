using ApiSeriesAWSCRUD.Repositories;
using ApiSeriesAWSProxy.Data;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

namespace ApiSeriesAWSProxy;

public class Startup
{
    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public IConfiguration Configuration { get; }

    // This method gets called by the runtime. Use this method to add services to the container
    public void ConfigureServices(IServiceCollection services)
    {
        string connectionString = this.Configuration.GetConnectionString("MysqlSeries");
        services.AddTransient<RepositorySeries>();
        services.AddDbContext<SeriesContext>(options => options.UseMySQL(connectionString));

        //ESTE TIPO DE APIS UTILIZAN UN PROXY, POR LO QUE DEBEMOS HABILITAR CORS
        services.AddCors(options =>
        {
            options.AddPolicy("Allow", x => x.AllowAnyOrigin());
        });
        services.AddOpenApi();
        services.AddControllers();


    }

    // This method gets called by the runtime. Use this method to configure the HTTP request pipeline
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseCors(x => x.AllowAnyOrigin());

        app.UseHttpsRedirection();

        app.UseRouting();

        app.UseAuthorization();



        app.UseEndpoints(endpoints =>
        {
            endpoints.MapOpenApi();
            endpoints.MapScalarApiReference();
            endpoints.MapControllers();
            endpoints.MapGet("/", context =>
            {
                context.Response.Redirect("/Prod/scalar");
                return Task.CompletedTask;
            });
        });
    }
}