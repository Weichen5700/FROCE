using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RoceTool.Web.Pages.Philosophy;

public sealed class IndexModel : PageModel
{
    public IReadOnlyList<InvestmentDomainTemplate> Domains => InvestmentFrameworkCatalog.Domains;
    public InvestmentDomainTemplate SelectedDomain { get; private set; } = InvestmentFrameworkCatalog.Resolve(null);

    public void OnGet(string? domain)
    {
        SelectedDomain = InvestmentFrameworkCatalog.Resolve(domain);
    }
}
