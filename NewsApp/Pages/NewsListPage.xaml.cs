using NewsApp.Models;
using NewsApp.Services;

namespace NewsApp.Pages;

public partial class NewsListPage
: ContentPage
{
    public List<NewsArticle>
    Articles
    { get; set; }

    public NewsListPage(
    string category)
    {
        InitializeComponent();

        Title =
        category;

        LoadNews(
        category);
    }

    async void LoadNews(string category)
    {
        try
        {
            var service = new GNewsService();

            Articles = await service.GetNews(category);

            CvNews.ItemsSource = Articles;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }




    async void NewsSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection == null || e.CurrentSelection.Count == 0)
            return;

        NewsArticle article = e.CurrentSelection[0] as NewsArticle;

        if (article == null)
            return;

        ((CollectionView)sender).SelectedItem = null;

        await Navigation.PushAsync(new NewsDetailPage(article));
    }
}


    
