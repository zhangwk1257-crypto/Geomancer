namespace Geomancer.Web.Data;

public static class SampleContent
{
    public static IReadOnlyList<Article> Articles { get; } =
    [
        new() { Id = 1, Title = "什么是周易？揭开中华智慧的源头", Summary = "探索周易文化的源头之一，蕴含着古人对宇宙、自然与人生的深刻理解。", CategoryName = "周易文化", PublishedOn = new DateOnly(2024, 5, 20), ReadCount = 1286, ImageKind = "taiji" },
        new() { Id = 2, Title = "八字命理基础：如何排自己的八字", Summary = "学会排八字是了解命理的第一步，本文详细介绍八字的排法与基本要点。", CategoryName = "命理解析", PublishedOn = new DateOnly(2024, 5, 18), ReadCount = 956, ImageKind = "scroll" },
        new() { Id = 3, Title = "家居风水布局的七大关键要点", Summary = "好的家居风水布局可以提升家庭运势，带来健康与财富：门、客厅、卧室……", CategoryName = "风水堪舆", PublishedOn = new DateOnly(2024, 5, 15), ReadCount = 1345, ImageKind = "garden" },
        new() { Id = 4, Title = "2024年黄道吉日查询与使用指南", Summary = "如何选择适合的吉日？适用于结婚、开业、搬家、动土等重要事项。", CategoryName = "择日吉日", PublishedOn = new DateOnly(2024, 5, 12), ReadCount = 872, ImageKind = "calendar" }
    ];

    public static IReadOnlyList<ArticleCategory> Categories { get; } =
    [
        new() { Id = 1, Name = "周易文化", ArticleCount = 12 },
        new() { Id = 2, Name = "命理解析", ArticleCount = 18 },
        new() { Id = 3, Name = "风水堪舆", ArticleCount = 15 },
        new() { Id = 4, Name = "择日吉日", ArticleCount = 10 },
        new() { Id = 5, Name = "随笔杂谈", ArticleCount = 8 }
    ];
}
