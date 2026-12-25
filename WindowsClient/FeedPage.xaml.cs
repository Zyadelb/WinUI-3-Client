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

namespace WindowsClient
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class FeedPage : Page
    {
        public FeedPage()
        {
            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            LoadPosts();
        }

        private void LoadPosts()
        {
            // TODO: Load posts from subscribed categories via backend
            // Example SQL query (to be done server-side):
            // 
            // SELECT p.*, u.username, c.name as category_name, sc.name as subcategory_name
            // FROM posts p
            // JOIN users u ON p.user_id = u.id
            // JOIN categories c ON p.category_id = c.id
            // LEFT JOIN categories sc ON p.subcategory_id = sc.id
            // JOIN user_subscriptions us ON (c.id = us.category_id OR c.parent_id = us.category_id)
            // WHERE us.user_id = @currentUserId
            // ORDER BY p.created_at DESC
            // LIMIT 50;
            //
            // Usage:
            // var posts = await PostService.GetFeedPostsAsync(currentUserId);
            // PopulateFeed(posts);

            Debug.WriteLine("Loading posts from subscribed categories...");

            // Mock data is currently hardcoded in XAML
            // In production, clear PostsContainer and dynamically create post cards from data
        }

        private void Post_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var postId = button?.Tag as string;
            Frame.Navigate(typeof(PostDetailPage), postId);
        }
    }
}
