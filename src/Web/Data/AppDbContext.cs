using System;
using Microsoft.EntityFrameworkCore;

namespace Web.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{

}
