using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Text.Json.Serialization;
using ToursApp.API.Services;
using ToursApp.BuildingBlocks.Core.Emails;
using ToursApp.BuildingBlocks.Infrastructure.Emails;
using ToursApp.Shopping.Application.Features.Cart.AddTourToCart;
using ToursApp.Shopping.Application.Features.Cart.GetCart;
using ToursApp.Shopping.Application.Features.Cart.RemoveFromCart;
using ToursApp.Shopping.Application.Features.Purchase.ConfirmPurchase;
using ToursApp.Shopping.Application.Features.Purchase.GetMyPurchasedTours;
using ToursApp.Shopping.Application.Interfaces;
using ToursApp.Shopping.Infrastructure.BackgroundServices;
using ToursApp.Shopping.Infrastructure.Data;
using ToursApp.Shopping.Infrastructure.Repositories;
using ToursApp.Shopping.Infrastructure.Services;
using ToursApp.Tours.Application.Features.ReportTourProblems;
using ToursApp.Tours.Application.Features.Tours.AddKeyPoint;
using ToursApp.Tours.Application.Features.Tours.CancelReplacementTours;
using ToursApp.Tours.Application.Features.Tours.CreateTour;
using ToursApp.Tours.Application.Features.Tours.CreateTourRating;
using ToursApp.Tours.Application.Features.Tours.GetGuideTourProblems;
using ToursApp.Tours.Application.Features.Tours.GetProblemsInReview;
using ToursApp.Tours.Application.Features.Tours.GetPublishedTourDetails;
using ToursApp.Tours.Application.Features.Tours.GetPublishedTours;
using ToursApp.Tours.Application.Features.Tours.GetReplacementRequests;
using ToursApp.Tours.Application.Features.Tours.GetTourProblemStatusHistory;
using ToursApp.Tours.Application.Features.Tours.GetTouristProblems;
using ToursApp.Tours.Application.Features.Tours.PublishTour;
using ToursApp.Tours.Application.Features.Tours.RejectProblem;
using ToursApp.Tours.Application.Features.Tours.RequestReplacement;
using ToursApp.Tours.Application.Features.Tours.ResolveTourProblems;
using ToursApp.Tours.Application.Features.Tours.ReturnProblemToGuide;
using ToursApp.Tours.Application.Features.Tours.SendTourProblemToReview;
using ToursApp.Tours.Application.Features.Tours.TakeReplacement;
using ToursApp.Tours.Application.Interfaces;
using ToursApp.Tours.Application.Tours.Repositories;
using ToursApp.Tours.Infrastructure.BackgroundServices;
using ToursApp.Tours.Infrastructure.Data;
using ToursApp.Tours.Infrastructure.Repositories;
using ToursApp.Tours.Infrastructure.Services;
using ToursApp.Users.Application.Features.Administration.GetBlockedUsers;
using ToursApp.Users.Application.Features.Administration.UnblockUser;
using ToursApp.Users.Application.Features.Authentication.Login;
using ToursApp.Users.Application.Features.Authentication.Register;
using ToursApp.Users.Application.Interfaces;
using ToursApp.Users.Infrastructure.Data;
using ToursApp.Users.Infrastructure.Repositories;
using ToursApp.Users.Infrastructure.Security;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ToursApp API",
        Version = "v1"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Unesi JWT token ovako: Bearer {token}"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});
builder.Services.Configure<SmtpSettings>(
    builder.Configuration.GetSection("SmtpSettings"));


builder.Services.AddDbContext<UsersDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDbContext<ToursDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDbContext<ShoppingDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<RegisterTouristHandler>();
builder.Services.AddScoped<LoginHandler>();
builder.Services.AddScoped<CreateTourHandler>();
builder.Services.AddScoped<AddKeyPointHandler>();
builder.Services.AddScoped<PublishTourHandler>();
builder.Services.AddScoped<GetPublishedToursHandler>();
builder.Services.AddScoped<GetPublishedTourDetailsHandler>();
builder.Services.AddScoped<AddTourToCartHandler>();
builder.Services.AddScoped<GetCartHandler>();
builder.Services.AddScoped<RemoveFromCartHandler>();
builder.Services.AddScoped<ConfirmPurchaseHandler>();
builder.Services.AddScoped<GetMyPurchasedToursHandler>();
builder.Services.AddScoped<RequestReplacementHandler>();
builder.Services.AddScoped<GetReplacementRequestsHandler>();
builder.Services.AddScoped<TakeReplacementHandler>();
builder.Services.AddScoped<CancelReplacementToursHandler>();
builder.Services.AddScoped<CreateTourRatingHandler>();
builder.Services.AddScoped<CreateTourProblemHandler>();
builder.Services.AddScoped<ResolveTourProblemHandler>();
builder.Services.AddScoped<SendTourProblemToReviewHandler>();
builder.Services.AddScoped<GetGuideTourProblemsHandler>();
builder.Services.AddScoped<GetTourProblemStatusHistoryHandler>();
builder.Services.AddScoped<GetProblemsInReviewHandler>();
builder.Services.AddScoped<ReturnProblemToGuideHandler>();
builder.Services.AddScoped<RejectProblemHandler>();
builder.Services.AddScoped<GetTouristProblemsHandler>();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITourRepository, TourRepository>();
builder.Services.AddScoped<ITourRatingRepository, TourRatingRepository>();
builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<IPurchaseRepository, PurchaseRepository>();
builder.Services.AddScoped<ITourProblemRepository, TourProblemRepository>();

builder.Services.AddScoped<ITourCatalog, TourCatalog>();
builder.Services.AddScoped<IUserCatalog, UserCatalog>();
builder.Services.AddScoped<IPurchaseChecker, PurchaseChecker>();

builder.Services.AddScoped<IUserBonusPointsService, UserBonusPointsService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<ITourRecommendationService, TourRecommendationService>();

builder.Services.AddHostedService<TourReminderBackgroundService>();
builder.Services.AddHostedService<TourCancellationBackgroundService>();


builder.Services.AddScoped<IPasswordHasher, BCryptPasswordHasher>();
builder.Services.AddScoped<IJwtGenerator, JwtGenerator>();


var jwtKey = builder.Configuration["Jwt:Key"]
             ?? throw new InvalidOperationException("JWT key is not configured.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddScoped<RegisterTouristHandler>();
builder.Services.AddScoped<LoginHandler>();
builder.Services.AddScoped<GetBlockedUsersHandler>();
builder.Services.AddScoped<UnblockUserHandler>();


builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("FrontendPolicy");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();