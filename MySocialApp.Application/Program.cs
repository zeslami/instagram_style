using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using MySocialApp.DataLayer;
using MySocialApp.DataLayer.Model;

var builder = WebApplication.CreateBuilder(args);

// ------------------ ثبت سرویس‌ها ------------------

// DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repository ها
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IPostRepository, PostRepository>();
builder.Services.AddScoped<ICommentRepository, CommentRepository>();
builder.Services.AddScoped<ILikeRepository, LikeRepository>();
builder.Services.AddScoped<IFollowRequestRepository, FollowRequestRepository>();
builder.Services.AddScoped<IPostMediaRepository, PostMediaRepository>();
builder.Services.AddScoped<ITagRepository, TagRepository>();

// UnitOfWork
builder.Services.AddScoped<UnitOfWork>();

// HttpContextAccessor
builder.Services.AddHttpContextAccessor();

// MVC Controllers + Views
builder.Services.AddControllersWithViews();

// Authentication با کوکی‌ها
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";        // وقتی لاگین نشده
        options.LogoutPath = "/Account/Logout";      // دکمه خروج
        options.AccessDeniedPath = "/Account/Login"; // وقتی دسترسی نداره
        options.ExpireTimeSpan = TimeSpan.FromDays(7); // مدت اعتبار کوکی
    });

// ------------------ ساخت اپلیکیشن ------------------
var app = builder.Build();
