using DeathInsuranceProjector.Data;
using DeathInsuranceProjector.Models;
using DeathInsuranceProjector.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
public class HomeController : Controller
{
    private readonly PremiumService _premiumService;
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _premiumService = new PremiumService();
        _context = context;
    }

    [HttpGet]
    public IActionResult Index()
    {
        LoadOccupations();

        return View(new MemberModel());
    }

    [HttpPost]
    public IActionResult Index(MemberModel model)
    {
        LoadOccupations();

        if (ModelState.IsValid)
        {
            try
            {
                model.MonthlyPremium =
                    _premiumService.CalculatePremium(model);

                _context.Members.Add(model);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }
        }

        return View(model);
    }

    private void LoadOccupations()
    {
        var occupations = _premiumService.GetOccupations();

        ViewBag.Occupations = occupations
            .Select(x => new SelectListItem
            {
                Text = x.Occupation,
                Value = x.Occupation
            }).ToList();
    }
}
}