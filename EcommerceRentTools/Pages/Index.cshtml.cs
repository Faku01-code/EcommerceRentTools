using EcommerceRentTools.Data;
using EcommerceRentTools.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace EcommerceRentTools.Pages
{
    public class IndexModel : PageModel
    {
        public IReadOnlyList<Tool> Tools { get; private set; } = [];
        public string WhatsAppPhone { get; }

        public IndexModel(ApplicationDbContext context, IOptions<WhatsAppOptions> options)
        {
            _context = context;
            WhatsAppPhone = options.Value.InternationalPhoneNumber;
        }

        private readonly ApplicationDbContext _context;

        public async Task OnGetAsync()
        {
            Tools = await _context.Tools.AsNoTracking().OrderBy(tool => tool.Name).ToListAsync();

        }
    }
}
