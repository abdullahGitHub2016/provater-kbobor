# প্রথম আলো — News Portal (Alpha)

ASP.NET Core 8 MVC news portal with Bengali UI, SQLite database, and sample seed data.

## Quick Start

### Requirements
- [.NET 8 SDK](https://dotnet.microsoft.com/download)

### Run
```bash
cd NewsPortal
dotnet run
```

Then open: http://localhost:5000

## Project Structure
```
NewsPortal/
├── Controllers/
│   ├── HomeController.cs      # Homepage (featured, latest, most-read)
│   └── NewsController.cs      # Article, Category, Search
├── Data/
│   └── AppDbContext.cs        # EF Core + SQLite + seed data
├── Models/
│   └── Article.cs             # Article model
├── Views/
│   ├── Home/Index.cshtml      # Homepage
│   ├── News/Article.cshtml    # Article detail
│   ├── News/Category.cshtml   # Category listing
│   ├── News/Search.cshtml     # Search results
│   └── Shared/_Layout.cshtml # Shared layout + nav
├── wwwroot/css/site.css       # Styles (Bengali fonts, red theme)
└── Program.cs                 # App entry point
```

## Features (Alpha)
- Homepage with hero story, featured articles, breaking news ticker
- Article detail with related articles + view counter
- Category pages with pagination
- Search (title, excerpt, body)
- Most-read sidebar
- Bengali typography (Noto Serif/Sans Bengali)
- Responsive layout

## Next Steps
- Add image upload (IFormFile + wwwroot/images)
- Add admin panel for article management
- Replace SQLite with SQL Server for production
- Add user authentication (ASP.NET Core Identity)
- Add comments, newsletters, e-paper PDF viewer
"# provater-kbobor" 
# provater-kbobor
# provater-kbobor
