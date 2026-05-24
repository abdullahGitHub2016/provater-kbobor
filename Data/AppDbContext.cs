using Microsoft.EntityFrameworkCore;
using NewsPortal.Models;

namespace NewsPortal.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Article> Articles => Set<Article>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Article>().HasData(
            new Article { Id=1, Title="জাতীয় নির্বাচনের আগে নতুন রাজনৈতিক জোট গঠনের আলোচনা শুরু", Slug="national-election-coalition", Excerpt="দেশের প্রধান রাজনৈতিক দলগুলো নির্বাচনের প্রস্তুতিতে নতুন জোট গঠনের বিষয়ে আলোচনা শুরু করেছে।", Body="দেশের প্রধান রাজনৈতিক দলগুলো আসন্ন জাতীয় নির্বাচনের আগে জোট গঠন নিয়ে নিবিড় আলোচনায় বসেছে। সূত্র জানায়, আগামী সপ্তাহের মধ্যে একটি আনুষ্ঠানিক ঘোষণা আসতে পারে।", Category="রাজনীতি", Author="স্টাফ রিপোর্টার", IsBreaking=true, IsFeatured=true, ViewCount=15200, PublishedAt=DateTime.UtcNow.AddHours(-2) },
            new Article { Id=2, Title="অর্থনীতির প্রবৃদ্ধি ৬.৮ শতাংশে উন্নীত হয়েছে", Slug="gdp-growth-6-8", Excerpt="চলতি অর্থবছরে বাংলাদেশের জিডিপি প্রবৃদ্ধি ৬.৮ শতাংশে দাঁড়িয়েছে বলে অর্থ মন্ত্রণালয় জানিয়েছে।", Body="বাংলাদেশ পরিসংখ্যান ব্যুরোর তথ্য অনুযায়ী, চলতি অর্থবছরে দেশের জিডিপি প্রবৃদ্ধি ৬.৮ শতাংশে উন্নীত হয়েছে। রপ্তানি আয় বৃদ্ধি এবং রেমিট্যান্স প্রবাহ বাড়ার কারণে এই অর্জন সম্ভব হয়েছে।", Category="অর্থনীতি", Author="অর্থনৈতিক প্রতিবেদক", IsBreaking=false, IsFeatured=true, ViewCount=9800, PublishedAt=DateTime.UtcNow.AddHours(-4) },
            new Article { Id=3, Title="বঙ্গোপসাগরে ঘূর্ণিঝড়ের আশঙ্কা, উপকূলে সতর্কতা জারি", Slug="cyclone-warning-bay", Excerpt="আবহাওয়া অধিদপ্তর বঙ্গোপসাগরে একটি লঘুচাপ সৃষ্টির আভাস দিয়েছে যা ঘূর্ণিঝড়ে পরিণত হতে পারে।", Body="বাংলাদেশ আবহাওয়া অধিদপ্তর জানিয়েছে, বঙ্গোপসাগরে একটি লঘুচাপ সৃষ্টি হয়েছে এবং এটি আগামী ৪৮ ঘণ্টার মধ্যে গভীর নিম্নচাপে পরিণত হতে পারে। উপকূলীয় জেলাগুলোতে ৩ নম্বর সতর্কতা সংকেত দেখাতে বলা হয়েছে।", Category="বাংলাদেশ", Author="নিজস্ব প্রতিনিধি", IsBreaking=true, IsFeatured=false, ViewCount=7500, PublishedAt=DateTime.UtcNow.AddHours(-5) },
            new Article { Id=4, Title="বাংলাদেশ বনাম ভারত টেস্ট সিরিজ: দল ঘোষণা", Slug="bd-vs-india-test-squad", Excerpt="আসন্ন টেস্ট সিরিজের জন্য বাংলাদেশ ক্রিকেট বোর্ড ১৫ সদস্যের দল ঘোষণা করেছে।", Body="বাংলাদেশ ক্রিকেট বোর্ড আসন্ন ভারত সিরিজের জন্য ১৫ সদস্যের টেস্ট দল ঘোষণা করেছে। সাকিব আল হাসান অধিনায়কের দায়িত্বে থাকবেন। তামিম ইকবাল বিশ্রামে থাকায় দলে নতুন মুখ রাখা হয়েছে।", Category="খেলাধুলা", Author="ক্রীড়া প্রতিবেদক", IsBreaking=false, IsFeatured=false, ViewCount=12300, PublishedAt=DateTime.UtcNow.AddHours(-1) },
            new Article { Id=5, Title="সুন্দরবনে বাঘ গণনায় নতুন রেকর্ড", Slug="sundarbans-tiger-count", Excerpt="সর্বশেষ জরিপে সুন্দরবনে বাঘের সংখ্যা উল্লেখযোগ্যভাবে বেড়েছে বলে বন বিভাগ জানিয়েছে।", Body="বন বিভাগের সর্বশেষ ক্যামেরা ট্র্যাপ জরিপে সুন্দরবনে ১১৪টি বাঘের অস্তিত্ব নিশ্চিত করা হয়েছে, যা গত জরিপের তুলনায় ১৬টি বেশি। পরিবেশ মন্ত্রণালয় এই সাফল্যকে সংরক্ষণ প্রচেষ্টার ফল বলে অভিহিত করেছে।", Category="বাংলাদেশ", Author="নিজস্ব প্রতিনিধি", IsBreaking=false, IsFeatured=false, ViewCount=6200, PublishedAt=DateTime.UtcNow.AddHours(-8) },
            new Article { Id=6, Title="ঢাকায় বাস ধর্মঘট: যাত্রীদের ভোগান্তি চরমে", Slug="dhaka-bus-strike", Excerpt="ভাড়া বৃদ্ধির দাবিতে ঢাকায় বেসরকারি বাস মালিকরা অনির্দিষ্টকালের ধর্মঘট ডেকেছেন।", Body="জ্বালানি তেলের মূল্যবৃদ্ধির প্রেক্ষাপটে ঢাকার বেসরকারি বাস মালিক সমিতি ভাড়া বৃদ্ধির দাবিতে অনির্দিষ্টকালের ধর্মঘট শুরু করেছে। ফলে রাজধানীর লাখো যাত্রী দুর্ভোগে পড়েছেন।", Category="ঢাকা", Author="নগর প্রতিবেদক", IsBreaking=true, IsFeatured=false, ViewCount=18400, PublishedAt=DateTime.UtcNow.AddMinutes(-45) }
        );
    }
}
