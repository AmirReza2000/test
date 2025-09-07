using testi.Core.Resources.Utility;
using testi.Endpoints.API.Extentions.DependencyInjection.Swaggers.Extentions;
using testi.Infra.Data.Sql.Commands.Common;
using testi.Infra.Data.Sql.Queries.Common;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using Swashbuckle.AspNetCore.SwaggerUI;
using System.Text;
using Zamin.EndPoints.Web.Extensions.ModelBinding;
using Zamin.Extensions.DependencyInjection;
using Zamin.Infra.Data.Sql.Commands.Interceptors;

namespace testi.Endpoints.API.Extentions
{
    public static class HostingExtensions
    {
        public static WebApplication ConfigureServices(this WebApplicationBuilder builder)
        {
            IConfiguration configuration = builder.Configuration;

            var applicationSettings =
    builder.Configuration.GetSection
    ("ApplicationSetting")
    .Get<ApplicationSetting>();

            builder.Services.AddAuthentication(o =>
            {
                o.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                o.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(o =>
            {
                o.RequireHttpsMetadata = false;
                o.SaveToken = true;
                o.Audience = applicationSettings!.Auth.Audience;
                o.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidAudience = applicationSettings.Auth.Audience,
                    ValidIssuer = applicationSettings.Auth.Issuer,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.ASCII.GetBytes(applicationSettings!.Auth.SecretKey)),
                    ValidateLifetime = true
                };
            });
            //zamin
            builder.Services.AddZaminApiCore("Zamin", "testi");
            //microsoft
            builder.Services.AddEndpointsApiExplorer();

            //zamin
            builder.Services.AddZaminWebUserInfoService(configuration, "WebUserInfo");

            //zamin
            builder.Services.AddZaminParrotTranslator(configuration, "ParrotTranslator");

            //zamin
            //builder.Services.AddSoftwarePartDetector(configuration, "SoftwarePart");

            //zamin
            builder.Services.AddNonValidatingValidator();

            //zamin
            builder.Services.AddZaminMicrosoftSerializer();

            //zamin
            builder.Services.AddZaminAutoMapperProfiles(configuration, "AutoMapper");

            //zamin
            builder.Services.AddZaminInMemoryCaching();
            //builder.Services.AddZaminSqlDistributedCache(configuration, "SqlDistributedCache");

            //CommandDbContext
            builder.Services.AddDbContext<CommandDbContext>(c => c.UseSqlServer(configuration.GetConnectionString("CommandDb_ConnectionString"))
                .AddInterceptors(new SetPersianYeKeInterceptor(), new AddAuditDataInterceptor()));

            //QueryDbContext
            builder.Services.AddDbContext<QueryDbContext>(c => c.UseSqlServer(configuration.GetConnectionString("QueryDb_ConnectionString")));

            //PollingPublisher
            builder.Services.AddZaminPollingPublisherDalSql(configuration, "PollingPublisherSqlStore");
            //builder.Services.AddZaminPollingPublisher(configuration, "PollingPublisher");

            //MessageInbox
            builder.Services.AddZaminMessageInboxDalSql(configuration, "MessageInboxSqlStore");
            //builder.Services.AddZaminMessageInbox(configuration, "MessageInbox");

            //builder.Services.AddZaminRabbitMqMessageBus(configuration, "RabbitMq");

            //builder.Services.AddZaminTraceJeager(configuration, "OpenTeletmetry");

            builder.Services.AddSwaggerGen(options =>
            {
                options.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, new OpenApiSecurityScheme()
                {
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = JwtBearerDefaults.AuthenticationScheme
                });

                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                  {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = JwtBearerDefaults.AuthenticationScheme
                            }
                        },
                        Array.Empty<string>()
                    }
                 }
                );
            });

            builder.Services.AddAuthorization();

            builder.Services.Configure<ApplicationSetting>(builder.Configuration.GetSection("ApplicationSetting"))
      .AddSingleton
          (implementationFactory: serviceType =>
          {
              var result =
              serviceType.GetRequiredService
              <Microsoft.Extensions.Options.IOptions
              <ApplicationSetting>>().Value;
              return result;
          });

            return builder.Build();
        }

        public static WebApplication ConfigurePipeline(this WebApplication app)
        {
            //zamin
            app.UseZaminApiExceptionHandler();

            app.UseSwagger();
            app.UseSwaggerUI(s =>
            {
                s.DocExpansion(DocExpansion.None);
            });            //Serilog
            app.UseSerilogRequestLogging();


            app.UseStatusCodePages();

            app.UseCors(delegate (CorsPolicyBuilder builder)
            {
                builder.AllowAnyOrigin();
                builder.AllowAnyHeader();
                builder.AllowAnyMethod();
            });

            app.UseHttpsRedirection();

            //app.Services.ReceiveEventFromRabbitMqMessageBus(new KeyValuePair<string, string>("MiniAggregateName", "AggregateNameCreated"));

            //var useIdentityServer = app.UseIdentityServer("OAuth");

            app.UseAuthentication();
            app.UseAuthorization();

            var controllerBuilder = app.MapControllers();

            //if (useIdentityServer)
            //    controllerBuilder.RequireAuthorization();

            //app.Services.GetService<SoftwarePartDetectorService>()?.Run();

            return app;
        }
    }
}