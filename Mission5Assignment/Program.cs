// =============================================================================
// Application entry point and request pipeline configuration
// =============================================================================

var builder = WebApplication.CreateBuilder(args);

// Register MVC (controllers + views) so the app can serve the Cosmere and Calculator pages.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// -----------------------------------------------------------------------------
// HTTP request pipeline: order matters (each middleware runs in sequence)
// -----------------------------------------------------------------------------

// In production, send errors to the Error action and enable HSTS for security.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Redirect HTTP to HTTPS when applicable.
app.UseHttpsRedirection();

// Enable routing so URLs map to controllers and actions.
app.UseRouting();

// Enable authorization (no specific policies required for this app).
app.UseAuthorization();

// Serve static files (CSS, JS, images, etc.) from wwwroot.
app.MapStaticAssets();

// Default route: / goes to Home/Index, /Home/Calculator goes to the calculator, etc.
app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
