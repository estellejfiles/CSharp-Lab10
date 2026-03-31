namespace VirtualPetAdoption.Models
{
    // create Pet class
    public class Pet
    {
        // define attributes for Pet class
        public int Id { get; set; }
        public string Name { get; set; }
        public string Species { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public int EnergyLevel { get; set; } // 1-5 scale
    }
}