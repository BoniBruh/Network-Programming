using System.Threading.Tasks;
using FDMC.Cat;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FDMC.Pages.Cat
{
    public class DeleteModel : PageModel
    {
        private readonly CatContext _context;

        public DeleteModel(CatContext context)
        {
            _context = context;
        }

        [BindProperty]
        public FDMC.Cat.Cat Cat { get; set; } = new FDMC.Cat.Cat();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Cat = await _context.Cats.FindAsync(id);
            if (Cat == null)
            {
                return RedirectToPage("Index");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var cat = await _context.Cats.FindAsync(Cat.Id);
            if (cat != null)
            {
                _context.Cats.Remove(cat);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("Index");
        }
    }
}
