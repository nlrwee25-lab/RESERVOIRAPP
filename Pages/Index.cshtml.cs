using TwistedLayeredReservoirApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;

public class IndexModel : PageModel
{
    [BindProperty]
    public double Radius { get; set; }

    [BindProperty]
    public double Height { get; set; }

    [BindProperty]
    public double Twist { get; set; }

    public static List<Layer> Layers = new List<Layer>();

    public double TotalVolume { get; set; }

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        Layers.Add(new Layer
        {
            Radius = Radius,
            Height = Height,
            Twist = Twist
        });

        return RedirectToPage();
    }

    public IActionResult OnPostCalculate()
    {
        double total = 0;

        foreach (var layer in Layers)
        {
            double baseVolume = Math.PI * layer.Radius * layer.Radius * layer.Height;
            double adjusted = baseVolume * (1 + layer.Twist);

            total += adjusted;
        }

        TotalVolume = total;

        return Page();
    }
}