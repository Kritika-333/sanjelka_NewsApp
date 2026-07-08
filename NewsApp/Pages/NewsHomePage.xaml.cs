using NewsApp.Models;
using NewsApp.Services;

namespace NewsApp.Pages;

public partial class NewsHomePage : ContentPage
{
    public List<Article> ArticleList = new();

    public List<Category> CategoryList = new()
    {
        new Category(){Name="World",ImageUrl="world.png"},
        new Category(){Name="Nation",ImageUrl="nation.png"},
        new Category(){Name="Business",ImageUrl="business.png"},
        new Category(){Name="Technology",ImageUrl="technology.png"},
        new Category(){Name="Entertainment",ImageUrl="entertainment.png"},
        new Category(){Name="Sports",ImageUrl="sports.png"},
        new Category(){Name="Science",ImageUrl="science.png"},
        new Category(){Name="Health",ImageUrl="health.png"}
    };

    public NewsHomePage()
    {
        InitializeComponent();

        CvCategories.ItemsSource = CategoryList;

        _ = GetBreakingNews();
    }

    private async Task GetBreakingNews()
    {
        var api = new ApiService();

        var news = await api.GetNews("Sports");

        if (news == null)
            return;

        ArticleList.Clear();

        foreach (var article in news.Articles)
            ArticleList.Add(article);

        CvNews.ItemsSource = ArticleList;
    }

    async void CategorySelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.Count == 0)
            return;

        var category = e.CurrentSelection[0] as Category;

        if (category == null)
            return;

        await Navigation.PushAsync(new NewsListPage(category.Name));

        ((CollectionView)sender).SelectedItem = null;
    }


    async void NewsSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.Count == 0)
            return;

        var article = e.CurrentSelection[0] as Article;

        if (article == null)
            return;

        var news = new NewsArticle
        {
            Title = article.Title,
            Description = article.Description,
            Content = article.Content,
            Image = article.Image,
            Url = article.Url
        };

        await Navigation.PushAsync(new NewsDetailPage(news));

        ((CollectionView)sender).SelectedItem = null;
    }
}