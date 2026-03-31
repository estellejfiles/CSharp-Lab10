using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
// using VirtualPetAdoption.Data;
using VirtualPetAdoption.Models;

namespace VirtualPetAdoption.Pages
{
    public class QuizModel: PageModel
    {
        // add the db context
        private readonly PetAdoptionContext _context;
        
        // add the page model with the database context - so the page can be updated
        public QuizModel(PetAdoptionContext context)
        {
            _context = context;
        }

        // bind properties persist the form data after the user add name & energy
        [BindProperty]
        public string Name { get; set; }
        [BindProperty]
        public int EnergyPreference { get; set; }

        // add OnGet method
        public void OnGet()
        {

        }

        // add OnPost method for when submit is clicked
        public async Task<IActionResult> OnPostAsync()
        {
            // get list of pets from db using db context
            var pets = await _context.Pets.ToListAsync();

            // declare variable for pet that is best match and smallest difference calculated
            Pet bestMatch = null;
            int smallestDifference = int.MaxValue;

            // loop through pets in Pet class
            foreach (var pet in pets)
            {
                // calculate and store difference by subtracting energy level from preference
                int difference = Math.Abs(pet.EnergyLevel - EnergyPreference);
                // determine if that pet's smallest difference is less than current value in smallestDofference
                if (difference < smallestDifference)
                {
                    // if smaller, repopulate smallestDifference and bestMatch
                    smallestDifference = difference;
                    bestMatch = pet;
                }
            }
            // redirect to results page
            return RedirectToPage("./Results", new { petId = bestMatch.Id, userName = Name});
        }
    }
}