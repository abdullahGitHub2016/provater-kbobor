using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewsPortal.Data;

namespace NewsPortal.Controllers;

public class NewsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Article(string slug)
    {
        var article = await db.Articles.FirstOrDefaultAsync(a => a.Slug == slug);
        if (article == null) return NotFound();
        article.ViewCount++;
        await db.SaveChangesAsync();
        ViewBag.Related = await db.Articles
            .Where(a => a.Category == article.Category && a.Id != article.Id)
            .OrderByDescending(a => a.PublishedAt).Take(4).ToListAsync();
        return View(article);
    }

    public async Task<IActionResult> Category(string name, int page = 1)
    {
        const int pageSize = 9;
        var q = db.Articles.Where(a => a.Category == name);
        ViewBag.Category = name;
        ViewBag.Total    = await q.CountAsync();
        ViewBag.Page     = page;
        ViewBag.PageSize = pageSize;
        var articles = await q.OrderByDescending(a => a.PublishedAt)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return View(articles);
    }

    public async Task<IActionResult> Search(string q, int page = 1)
    {
        const int pageSize = 9;
        var query = db.Articles.Where(a => a.Title.Contains(q) || a.Excerpt.Contains(q) || a.Body.Contains(q));
        ViewBag.Query    = q;
        ViewBag.Total    = await query.CountAsync();
        ViewBag.Page     = page;
        ViewBag.PageSize = pageSize;
        var articles = await query.OrderByDescending(a => a.PublishedAt)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return View(articles);
    }
}
