using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PetAdopt.Models;
using System.Reflection.Emit;

namespace PetAdopt.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }
        public DbSet<Pet> Pets { get; set; }
        public DbSet<Category> Category { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<AdoptionApplication> AdoptionApplications { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Category>()
                .HasMany(c => c.Pets)
                .WithOne(p => p.Category)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Contact>(entity =>
            {
                entity.HasKey(e => e.ContactId);

                entity.Property(e => e.FullName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(100);
                entity.Property(e => e.PhoneNumber)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(e => e.Message)
                    .IsRequired()
                    .HasMaxLength(500);
            });

            builder.Entity<AdoptionApplication>(entity =>
            {
                entity.HasKey(e => e.AdoptionApplicationId);
                entity.Property(e => e.FullName).IsRequired().HasMaxLength(100); ;
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.PhoneNumber).IsRequired().HasMaxLength(20);
                entity.Property(e => e.FullAddress).IsRequired().HasMaxLength(200);
                entity.Property(e => e.ReasonToAdopt).IsRequired().HasMaxLength(500);
                entity.Property(e => e.HouseholdInfo).IsRequired().HasMaxLength(500);

            });

            builder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Cat" },
                new Category { CategoryId = 2, CategoryName = "Dog" },
                new Category { CategoryId = 3, CategoryName = "Bird" },
                new Category { CategoryId = 4, CategoryName = "Rabbit" }
            );

            builder.Entity<Pet>().HasData(
                new Pet 
                {   PetId = 1, 
                    Name = "Tutu", 
                    Age = "2 months old", 
                    Gender = "Male", 
                    Weight = "2.02 pounds", 
                    Personality = "Playful", 
                    CategoryName = "Cat", 
                    Description = "A friendly and curious cat who loves to explore and cuddle.",
                    CategoryId = 1
                }
            );

            builder.Entity<Pet>().HasData(
                new Pet {
                    PetId = 2,
                    Name = "Nala",
                    Age = "7 months old",
                    Gender = "Female",
                    Weight = "16 pounds",
                    Personality = "Playful",
                    CategoryName = "Dog",
                    Description = "loving Sdog that enjoys being near people.",
                    CategoryId = 2
                }
            );

            builder.Entity<Pet>().HasData(
                new Pet
                {
                    PetId = 3,
                    Name = "Tweety",
                    Age = "1 year old",
                    Gender = "Female",
                    Weight = "40 grams",
                    Personality = "Musical",
                    CategoryName = "Bird",
                    Description = "A bird known for beautiful morning songs.",
                    CategoryId = 3
                }
            );

            builder.Entity<Pet>().HasData(
                new Pet
                {
                    PetId = 4,
                    Name = "Snow",
                    Age = "10 months old",
                    Gender = "Female",
                    Weight = "3 kg",
                    Personality = "Affectionate",
                    CategoryName = "Rabbit",
                    Description = "A fluffy Lionhead rabbit that enjoys cuddles.",
                    CategoryId = 4
                }
            );

        }
    }
}
