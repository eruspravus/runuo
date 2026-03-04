using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ServerData;
using System;
using System.Collections.Generic;
using System.Diagnostics;

public class ServerContext : DbContext
{
	public DbSet<Item> Items { get; set; }
    public DbSet<ItemType> ItemTypes { get; set; }
	public DbSet<Mobile> Mobiles { get; set; }
	public DbSet<MobileType> MobileTypes { get; set; }
	public DbSet<Guild> Guilds { get; set; }

	public string DbPath { get; }

	public ServerContext(string filePath)
	{
		DbPath = filePath;
	}

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite($"Data Source={DbPath}").EnableSensitiveDataLogging(true);
		

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<Item>().HasKey(e => e.Serial);
		modelBuilder.Entity<Item>().Property(e => e.Serial).IsRequired();
		modelBuilder.Entity<Item>().Property(e => e.TypeRef).IsRequired();
		modelBuilder.Entity<ItemType>().HasKey(e => e.Id);
		modelBuilder.Entity<ItemType>().Property(e => e.IndexRef).IsRequired();

		modelBuilder.Entity<Mobile>().HasKey(e => e.Serial);
		modelBuilder.Entity<Mobile>().Property(e => e.Serial).IsRequired();
		modelBuilder.Entity<Mobile>().Property(e => e.TypeRef).IsRequired();
		modelBuilder.Entity<MobileType>().HasKey(e => e.Id);
		modelBuilder.Entity<MobileType>().Property(e => e.IndexRef).IsRequired();
		
		modelBuilder.Entity<Guild>().HasKey(e => e.Id);
		//modelBuilder.Entity<LogData>().HasKey(e => e.Id);
		//modelBuilder.Entity<LogData>().Property(e => e.From).IsRequired();

		base.OnModelCreating(modelBuilder);
	}
}