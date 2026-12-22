using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RetroGameStore.Services;

namespace RetroGameStore.Pages;

public class DetailsModel : PageModel
{
    private readonly ICartService _cartService;

    public DetailsModel(ICartService cartService)
    {
        _cartService = cartService;
    }

    public async Task<IActionResult> OnPostAddToCartAsync(int id)
    {
        await _cartService.AddAsync(id);
        return RedirectToPage("/Cart");
    }
}
