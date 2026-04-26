using System.Threading.Tasks;
using FDMC.Cat;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FDMC.Pages.Cat
{
    public class CreateModel : PageModel
    {
        private readonly CatContext _context;

        [BindProperty]
        public FDMC.Cat.Cat Cat { get; set; } = new FDMC.Cat.Cat();

        public CreateModel(CatContext context)
        {
            _context = context;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Cats.Add(Cat);
            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}
