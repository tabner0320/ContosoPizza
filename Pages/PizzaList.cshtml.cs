using ContosoPizza.Models;
using ContosoPizza.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ContosoPizza.Pages;

public class PizzaListModel : PageModel
{
    public IList<Pizza> PizzaList { get; set; } = default!;

    [BindProperty]
    public Pizza NewPizza { get; set; } = default!;

    public void OnGet()
    {
        PizzaList = PizzaService.GetPizzas();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid || NewPizza == null)
        {
            PizzaList = PizzaService.GetPizzas();
            return Page();
        }

        PizzaService.Add(NewPizza);

        return RedirectToPage();
    }

    public IActionResult OnPostDelete(int id)
    {
        PizzaService.Delete(id);

        return RedirectToPage();
    }
}