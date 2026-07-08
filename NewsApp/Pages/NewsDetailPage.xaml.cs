using NewsApp.Models;

namespace NewsApp.Pages;

public partial class NewsDetailPage : ContentPage
{
    public NewsDetailPage(NewsArticle article)
    {
        InitializeComponent();

        if (!string.IsNullOrEmpty(article.Content))
        {
            int index = article.Content.IndexOf('[');

            if (index > 0)
            {
                article.Content = article.Content.Substring(0, index).Trim();
            }
        }

        BindingContext = article;
    }
}