using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewsPortal.Data;
using NewsPortal.Models;

namespace NewsPortal.Controllers;

public class HomeController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.Featured   = await db.Articles.Where(a => a.IsFeatured).OrderByDescending(a => a.PublishedAt).Take(3).ToListAsync();
        ViewBag.Breaking   = await db.Articles.Where(a => a.IsBreaking).OrderByDescending(a => a.PublishedAt).Take(5).ToListAsync();
        ViewBag.Latest     = await db.Articles.OrderByDescending(a => a.PublishedAt).Take(8).ToListAsync();
        ViewBag.MostRead   = await db.Articles.OrderByDescending(a => a.ViewCount).Take(5).ToListAsync();
        ViewBag.Sports     = await db.Articles.Where(a => a.Category == "খেলাধুলা").OrderByDescending(a => a.PublishedAt).Take(4).ToListAsync();
        return View();
    }
}
