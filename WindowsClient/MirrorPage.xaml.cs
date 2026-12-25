using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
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
    public sealed partial class MirrorPage : Page
    {
        public MirrorPage()
        {
            InitializeComponent();

            // Listen to inner frame navigation
            MirrorContentFrame.Navigated += MirrorContentFrame_Navigated;
            MirrorContentFrame.Navigate(typeof(FeedPage));

            // Show Feed by default
            SetSelectedSubTab(FeedTabIndicator);
        }

        public Frame MirrorContent => this.FindName("MirrorContentFrame") as Frame;

        private void MirrorContentFrame_Navigated(object sender, NavigationEventArgs e)
        {
            // Notify MainWindow about inner navigation
            bool canGoBack = MirrorContentFrame.CanGoBack;
            App.MainWindowInstance?.ShowBackButton(canGoBack);
        }

        private void SetSelectedSubTab(Border selectedIndicator)
        {
            // Hide all indicators
            FeedTabIndicator.Visibility = Visibility.Collapsed;
            CategoriesTabIndicator.Visibility = Visibility.Collapsed;
            BookmarksTabIndicator.Visibility = Visibility.Collapsed;

            // Show selected indicator
            selectedIndicator.Visibility = Visibility.Visible;
        }

        private void FeedTab_Click(object sender, RoutedEventArgs e)
        {
            MirrorContentFrame.Navigate(typeof(FeedPage));
            MirrorContentFrame.BackStack.Clear();
            SetSelectedSubTab(FeedTabIndicator);
        }

        private void CategoriesTab_Click(object sender, RoutedEventArgs e)
        {
            MirrorContentFrame.Navigate(typeof(CategoriesPage));
            MirrorContentFrame.BackStack.Clear();
            SetSelectedSubTab(CategoriesTabIndicator);
        }

        private void BookmarksTab_Click(object sender, RoutedEventArgs e)
        {
            MirrorContentFrame.Navigate(typeof(BookmarksPage));
            MirrorContentFrame.BackStack.Clear();
            SetSelectedSubTab(BookmarksTabIndicator);
        }
    }
}