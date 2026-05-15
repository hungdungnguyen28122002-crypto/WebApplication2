using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Cấu hình Database (Kết nối đến SQL Server)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Thêm dịch vụ cho Controller và View
builder.Services.AddControllersWithViews();

// 3. CẤU HÌNH SESSION (Để ghi nhớ trạng thái đăng nhập)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Tự động đăng xuất sau 30 phút không hoạt động
    options.Cookie.HttpOnly = true;                 // Bảo mật Cookie
    options.Cookie.IsEssential = true;
});

// 4. Cho phép truy cập Session từ các file View (.cshtml)
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// Cấu hình HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// 5. KÍCH HOẠT SESSION (Quan trọng: Phải đặt trước UseAuthorization)
app.UseSession();

app.UseAuthorization();

// 6. Đặt trang Login làm trang khởi động mặc định
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();