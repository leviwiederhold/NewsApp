using NewsApp.Models;
using NewsApp.Services;

namespace NewsApp.Pages;

public partial class NewsListPage : ContentPage
{
    private readonly string _categoryName;
    private readonly List<Article> _articleList = new();

    public NewsListPage(string categoryName)
    {
        InitializeComponent();
        _categoryName = categoryName;
        Title = categoryName;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_articleList.Count > 0)
        {
            return;
        }

        var apiService = new ApiService();
        var newsResult = await apiService.GetNews(_categoryName);

        if (newsResult?.Articles == null)
        {
            return;
        }

        _articleList.AddRange(newsResult.Articles);
        CvNews.ItemsSource = _articleList;
    }

    private async void CvNews_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Article selectedArticle)
        {
            return;
        }

        await Navigation.PushAsync(new NewsDetailPage(selectedArticle));
        ((CollectionView)sender).SelectedItem = null;
    }
}
