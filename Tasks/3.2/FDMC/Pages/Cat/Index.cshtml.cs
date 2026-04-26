using System.Collections.Generic;
using System.Threading.Tasks;
using FDMC.Cat;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FDMC.Pages.Cat
{
    public class IndexModel : PageModel
    {
        private readonly CatContext _context;

        public IndexModel(CatContext context)
        {
            _context = context;
        }

        public IList<FDMC.Cat.Cat> Cats { get; set; } = new List<FDMC.Cat.Cat>();

        public async Task OnGetAsync()
        {
            Cats = await _context.Cats.ToListAsync();
        }
    }
}
