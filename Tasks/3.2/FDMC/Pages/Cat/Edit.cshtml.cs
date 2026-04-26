using System.Threading.Tasks;
using FDMC.Cat;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FDMC.Pages.Cat
{
    public class EditModel : PageModel
    {
        private readonly CatContext _context;

        public EditModel(CatContext context)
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
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Cat).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}
