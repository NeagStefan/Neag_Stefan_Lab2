using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Neag_Stefan_Lab2.Data;
using Neag_Stefan_Lab2.Models;

namespace Neag_Stefan_Lab2.Pages.PublisherPages;

public class DeleteModel : PageModel
{
    private readonly Neag_Stefan_Lab2Context _context;

    public DeleteModel(Neag_Stefan_Lab2Context context)
    {
        _context = context;
    }

    [BindProperty]
    public Publisher Publisher { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var publisher = await _context.Publisher.FirstOrDefaultAsync(m => m.ID == id);
        if (publisher is null)
        {
            return NotFound();
        }
        Publisher = publisher;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        // incarcam si cartile, ca EF sa seteze PublisherID = null la cartile editurii sterse
        var publisher = await _context.Publisher
            .Include(p => p.Books)
            .FirstOrDefaultAsync(p => p.ID == id);
        if (publisher != null)
        {
            _context.Publisher.Remove(publisher);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
