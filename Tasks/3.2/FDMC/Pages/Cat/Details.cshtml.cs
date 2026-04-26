using System.Threading.Tasks;
using FDMC.Cat;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FDMC.Pages.Cat
{
    public class DetailsModel : PageModel
    {
        private readonly CatContext _context;

        public DetailsModel(CatContext context)
        {
            _context = context;
        }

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
    }
}
