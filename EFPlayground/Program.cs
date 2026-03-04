using EFPlayground;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

var services = new ServiceCollection();

services.AddDbContext<ApplicationDbContext>(options =>
    options
        .UseSqlServer("Server=localhost;Database=sa-sql-db-prod;User Id=sa;Password=MyStrongPassword123!;TrustServerCertificate=true;")
        .LogTo(Console.WriteLine, LogLevel.Information));


var serviceProvider = services.BuildServiceProvider();
var dbContext = serviceProvider.GetRequiredService<ApplicationDbContext>();

// Note that service here is null
var delegatedContacts = dbContext.DelegatedContacts
    .AsNoTracking()
    .ToList();

// Note that service here is now also returned
var delegatedContactsWithService = dbContext.DelegatedContacts
    .AsNoTracking()
    .Include(dc =>dc.Service)
    .ToList();

// Note delegated contacts are not loaded
var tasksWithService = dbContext.Tasks
    .AsNoTracking()
    .Include(t => t.Service)
    .ToList();

// Note delegated contacts are not loaded
var tasksWithServiceAndDelegatedContact = dbContext.Tasks
    .AsNoTracking()
    .Include(t => t.Service)
    .ThenInclude(s => s!.DelegatedContacts)
    .ToList();

// Have a look at the console output for each of these called and you should see the
// SQL being generated, play around, see how it changes.