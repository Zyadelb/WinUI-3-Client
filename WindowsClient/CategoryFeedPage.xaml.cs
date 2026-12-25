using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace WindowsClient;

/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class CategoryFeedPage : Page
{
    private string _categoryId;
    private bool _isSubscribed = false;
    public CategoryFeedPage()
    {
        InitializeComponent();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        // Show back button
        App.MainWindowInstance?.ShowBackButton(true);

        // Get category ID from navigation parameter
        _categoryId = e.Parameter as string;

        if (!string.IsNullOrEmpty(_categoryId))
        {
            LoadCategoryData(_categoryId);
        }
    }

    private void LoadCategoryData(string categoryId)
    {
        // TODO: Load from database
        // var category = await CategoryService.GetCategoryAsync(categoryId);

        // Mock data for now
        switch (categoryId)
        {
            case "tech":
                CategoryName.Text = "Very very very very long category name5";
                CategoryIcon.Glyph = "\uE7F8";
                SubcategoriesText.Text = "AI · Web Dev · Security";
                PostCount.Text = "1,234 posts";
                _isSubscribed = true; // Assume subscribed from "Your Categories"
                UpdateSubscribeButton();

                // Show subcategories, hide parent
                SubcategoriesContainer.Visibility = Visibility.Visible;
                ParentCategoryButton.Visibility = Visibility.Collapsed;
                break;

            case "tech-ai":
                CategoryName.Text = "AI & Machine Learning";
                CategoryIcon.Glyph = "\uE7F8";
                ParentCategoryText.Text = "Technology";
                PostCount.Text = "834 posts";
                _isSubscribed = false;
                UpdateSubscribeButton();

                // Hide subcategories, show parent
                SubcategoriesContainer.Visibility = Visibility.Collapsed;
                ParentCategoryButton.Visibility = Visibility.Visible;
                break;

            case "gaming":
                CategoryName.Text = "Gaming";
                CategoryIcon.Glyph = "\uE7FC";
                SubcategoriesText.Text = "FPS · RPG · Strategy";
                PostCount.Text = "892 posts";
                _isSubscribed = true;
                UpdateSubscribeButton();

                SubcategoriesContainer.Visibility = Visibility.Visible;
                ParentCategoryButton.Visibility = Visibility.Collapsed;
                break;

            default:
                CategoryName.Text = "Unknown Category";
                CategoryIcon.Glyph = "\uE8B9";
                PostCount.Text = "0 posts";
                break;
        }

        // TODO: Load posts for this category
        // var posts = await PostService.GetPostsByCategoryAsync(categoryId);
    }

    private void UpdateSubscribeButton()
    {
        if (_isSubscribed)
        {
            SubscribeButton.Content = "Unsubscribe";
        }
        else
        {
            SubscribeButton.Content = "Subscribe";
        }
    }

    private void Subscribe_Click(object sender, RoutedEventArgs e)
    {
        _isSubscribed = !_isSubscribed;
        UpdateSubscribeButton();

        if (_isSubscribed)
        {
            // TODO: Call backend to subscribe
            // await CategoryService.SubscribeAsync(_categoryId);
            Debug.WriteLine($"Subscribed to {_categoryId}");
        }
        else
        {
            // TODO: Call backend to unsubscribe
            // await CategoryService.UnsubscribeAsync(_categoryId);
            Debug.WriteLine($"Unsubscribed from {_categoryId}");
        }
    }

    private void ParentCategory_Click(object sender, RoutedEventArgs e)
    {
        // Navigate to parent category
        // For now, hardcoded to "tech"
        Frame.Navigate(typeof(CategoryFeedPage), "tech");
    }

    private void Comment_Click(object sender, RoutedEventArgs e)
    {
        // TODO: Navigate to post detail page with comments
        Debug.WriteLine("Comment clicked");
    }
}