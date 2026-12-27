using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RetroGameStore.Services;

namespace RetroGameStore.Pages;

public class CartModel : PageModel
{
    private readonly ICartService _cartService;

    public CartModel(ICartService cartService)
    {
        _cartService = cartService;
    }

    public IActionResult OnPostRemove(int id)
    {
        _cartService.Remove(id);
        return RedirectToPage("/Cart");
    }

    public async Task<IActionResult> OnPostReplaceSaveBatteryAsync(int id, bool replaceSaveBattery)
    {
        if (!await _cartService.SetBatteryReplacementAsync(id, replaceSaveBattery))
        {
            return NotFound();
        }

        return RedirectToPage("/Cart");
    }
}