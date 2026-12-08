using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Neag_Stefan_Lab2.Data;
using Neag_Stefan_Lab2.Models;

namespace Neag_Stefan_Lab2.Pages.AuthorPages;

public class IndexModel : PageModel
{
    private readonly Neag_Stefan_Lab2Context _context;

    public IndexModel(Neag_Stefan_Lab2Context context)
    {
        _context = context;
    }

    public IList<Author> Author { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Author = await _context.Author
            .OrderBy(a => a.LastName)
            .ToListAsync();
    }
}
