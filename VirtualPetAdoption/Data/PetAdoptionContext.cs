using Microsoft.EntityFrameworkCore;
using VirtualPetAdoption.Models;

namespace VirtualPetAdoption.Models
{
    // create database context class
    public class PetAdoptionContext : DbContext
    {
        // constructor for the database context
        public PetAdoptionContext(DbContextOptions<PetAdoptionContext> options) : base(options)
        {

        }

        // attributes for the class - set of pet objext to populate
        public DbSet<Pet> Pets { get; set; }

        // methods for the class
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // create a data model with a group of pets
            modelBuilder.Entity<Pet>().HasData(
                new Pet
                {
                    Id = 1,
                    Name = "Fluffy",
                    Species = "Cat",
                    Description = "A calm and relaxed cat who enjoys naps.",
                    ImageUrl= "/images/cat.png",
                    EnergyLevel = 2
                },
                new Pet
                {
                    Id = 2,
                    Name = "Rex",
                    Species = "Dog",
                    Description = "A high-energy dog who loves to play fetch.",
                    ImageUrl= "/images/dog.png",
                    EnergyLevel = 5
                },
                new Pet
                {
                    Id = 3,
                    Name = "Nibbles",
                    Species = "Rabbit",
                    Description = "A friendly rabbit with moderate energy.",
                    ImageUrl= "/images/rabbit.png",
                    EnergyLevel = 3
                }
            ); // end model builder
        } // end method
    } // end class
} // end namespace