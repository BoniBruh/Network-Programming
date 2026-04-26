using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using DatabaseFirst.Models;

namespace DatabaseFirst.Pages.Tasks
{
    public class IndexModel : PageModel
    {
        private readonly DatabaseFirst.Models.TasksContext _context;

        public IndexModel(DatabaseFirst.Models.TasksContext context)
        {
            _context = context;
        }

        public IList<DatabaseFirst.Models.Task> Task { get;set; } = default!;

        public async System.Threading.Tasks.Task OnGetAsync()
        {
            if (_context.Tasks != null)
            {
                Task = await _context.Tasks.ToListAsync();
            }
        }
    }
}
