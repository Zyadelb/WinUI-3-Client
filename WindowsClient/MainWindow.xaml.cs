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
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Graphics;
using Windows.Networking.NetworkOperators;
using Windows.UI.ApplicationSettings;
using WinRT.Interop;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace WindowsClient
{
    public sealed partial class MainWindow : Window
    {
        private SolidColorBrush _unselectedBackgroundBrush;
        private SolidColorBrush _unselectedTextBrush;
        private CornerRadius _unselectedCorner;
        private SolidColorBrush _selectedBackgroundBrush;
        private SolidColorBrush _selectedTextBrush;
        private CornerRadius _selectedCorner;

        private const int MinWidth = 800;
        private const int MinHeight = 600;

        // ---- Win32 Subclassing ----

        private const uint WM_GETMINMAXINFO = 0x0024;
        private const uint SUBCLASS_ID = 1;

        private SubclassProc _subclassProc;

        [DllImport("comctl32.dll", SetLastError = true)]
        private static extern bool SetWindowSubclass(
            IntPtr hWnd,
            SubclassProc pfnSubclass,
            uint uIdSubclass,
            IntPtr dwRefData);

        [DllImport("comctl32.dll")]
        private static extern IntPtr DefSubclassProc(
        IntPtr hWnd,
        uint msg,
        IntPtr wParam,
        IntPtr lParam);

        private delegate IntPtr SubclassProc(
            IntPtr hWnd,
            uint msg,
            IntPtr wParam,
            IntPtr lParam,
            IntPtr uIdSubclass,
            IntPtr dwRefData);

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int x;
            public int y;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MINMAXINFO
        {
            public POINT ptReserved;
            public POINT ptMaxSize;
            public POINT ptMaxPosition;
            public POINT ptMinTrackSize;
            public POINT ptMaxTrackSize;
        }

        public MainWindow()
        {
            InitializeComponent();

            // Cache brushes once
            _unselectedBackgroundBrush = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
            _unselectedTextBrush = (SolidColorBrush)App.Current.Resources["NavigationTextColor"];
            _unselectedCorner = new CornerRadius(8);
            _selectedBackgroundBrush = (SolidColorBrush)App.Current.Resources["BoringBackgroundColor"];
            _selectedTextBrush = (SolidColorBrush)App.Current.Resources["AppTextColor"];
            _selectedCorner = new CornerRadius(0, 0, 8, 8);

            var hwnd = WindowNative.GetWindowHandle(this);

            _subclassProc = WindowSubclassProc;
            SetWindowSubclass(hwnd, _subclassProc, SUBCLASS_ID, IntPtr.Zero);

            // Listen to frame navigation to manage back button
            ContentFrame.Navigated += ContentFrame_Navigated;

            // Show Video section by default
            ContentFrame.Navigate(typeof(ProfileBrowsePage));
            SetSelectedTab(VideoTab);

        }

        private void ContentFrame_Navigated(object sender, NavigationEventArgs e)
        {
            // Show back button only if we can go back AND not on main pages
            bool isMainPage = e.SourcePageType == typeof(ProfileBrowsePage) ||
                              e.SourcePageType == typeof(MirrorPage) ||
                              e.SourcePageType == typeof(ChatPage) ||
                              e.SourcePageType == typeof(ProfilePage) ||
                              e.SourcePageType == typeof(SettingsPage);

            ShowBackButton(ContentFrame.CanGoBack && !isMainPage);
        }

        // Show/hide back button based on navigation
        public void ShowBackButton(bool show)
        {
            BackButton.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            // Check if current page is MirrorPage with its own frame
            if (ContentFrame.Content is MirrorPage mirrorPage)
            {
                var innerFrame = mirrorPage.MirrorContent;
                if (innerFrame != null && innerFrame.CanGoBack)
                {
                    innerFrame.GoBack();
                    return;
                }
            }
        }

        private void SetSelectedTab(Button selectedButton)
        {
            // Reset all tabs to transparent
            VideoTab.Background = _unselectedBackgroundBrush;
            VideoTab.Foreground = _unselectedTextBrush;
            VideoTab.CornerRadius = _unselectedCorner;
            MirrorTab.Background = _unselectedBackgroundBrush;
            MirrorTab.Foreground = _unselectedTextBrush;
            MirrorTab.CornerRadius = _unselectedCorner;
            ChatTab.Background = _unselectedBackgroundBrush;
            ChatTab.Foreground = _unselectedTextBrush;
            ChatTab.CornerRadius = _unselectedCorner;
            NotificationsButton.Background = _unselectedBackgroundBrush;
            NotificationsButton.Foreground = _unselectedTextBrush;
            ProfileButton.Background = _unselectedBackgroundBrush;
            ProfileButton.Foreground = _unselectedTextBrush;
            SettingsButton.Background = _unselectedBackgroundBrush;
            SettingsButton.Foreground = _unselectedTextBrush;

            if (selectedButton == NotificationsButton ||
                selectedButton == ProfileButton ||
                selectedButton == SettingsButton)
            {
                // Top bar buttons have no corner radius change
                selectedButton.Background = _selectedBackgroundBrush;
                selectedButton.Foreground = _selectedTextBrush;
            } else {
                // Highlight selected tab
                selectedButton.Background = _selectedBackgroundBrush;
                selectedButton.Foreground = _selectedTextBrush;
                selectedButton.CornerRadius = _selectedCorner;
            }
        }

        // ---- Subclass Procedure ----

        private IntPtr WindowSubclassProc(
            IntPtr hWnd,
            uint msg,
            IntPtr wParam,
            IntPtr lParam,
            IntPtr uIdSubclass,
            IntPtr dwRefData)
        {
            if (msg == WM_GETMINMAXINFO)
            {
                var mmi = Marshal.PtrToStructure<MINMAXINFO>(lParam);

                mmi.ptMinTrackSize.x = MinWidth;
                mmi.ptMinTrackSize.y = MinHeight;

                Marshal.StructureToPtr(mmi, lParam, false);
            }

            return DefSubclassProc(hWnd, msg, wParam, lParam);
        }

        // Bottom navigation handlers
        private void VideoTab_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(typeof(ProfileBrowsePage));
            SetSelectedTab(VideoTab);
        }

        private void MirrorTab_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(typeof(MirrorPage));
            SetSelectedTab(MirrorTab);
        }

        private void ChatTab_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(typeof(ChatPage));
            SetSelectedTab(ChatTab);
        }

        // Top bar handlers
        private void Profile_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(typeof(ProfilePage));
            SetSelectedTab(ProfileButton);
        }

        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(typeof(SettingsPage));
            SetSelectedTab(SettingsButton);
        }

        private void Notifications_Click(object sender, RoutedEventArgs e)
        {
            SetSelectedTab(NotificationsButton);
            // TODO: Show notifications
        }
    }
}
