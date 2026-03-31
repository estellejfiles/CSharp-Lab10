using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using VirtualPetAdoption.Models;

namespace VirtualPetAdoption.Pages
{
    public class ResultsModel : PageModel
    {
        // add the db context
        private readonly PetAdoptionContext _context;

        // add page model with db context so page can be updated
        public ResultsModel(PetAdoptionContext context)
        {
            _context = context;
        }

        // store retrieved data from user in variables with bind properties to persist form data
        [BindProperty(SupportsGet = true)]
        public int PetId {get; set;}
        [BindProperty(SupportsGet = true)]
        public string UserName {get; set;}
        public Pet Pet {get; set;}

        // add OnGet method
        public async Task<IActionResult> OnGetAsync()
        {
            // if PetId is 0 or less, redirect to index page
            if (PetId <= 0)
            {
                return RedirectToPage("./Index");
            }

            Pet = await _context.Pets.FindAsync(PetId);

            // if PetId is null, redirect to index page
            if (Pet == null)
            {
                return RedirectToPage("./Index");
            }

            // if positive number and not null, return page
            return Page();
        }

    }
}