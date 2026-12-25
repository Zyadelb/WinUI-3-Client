using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace WindowsClient
{
    public partial class Category : INotifyPropertyChanged
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string IconGlyph { get; set; }
        public List<Category> Subcategories { get; set; } = [];

        private bool _isExpanded = false;
        public bool IsExpanded
        {
            get => _isExpanded;
            set
            {
                if (_isExpanded != value)
                {
                    _isExpanded = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _isRemoveVisible = false;
        public bool IsRemoveVisible
        {
            get => _isRemoveVisible;
            set
            {
                if (_isRemoveVisible != value)
                {
                    _isRemoveVisible = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public partial class BoolToAngleConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is bool isExpanded)
            {
                // false → 0°, true → 90°
                return isExpanded ? 90.0 : 0.0;
            }

            return 0.0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            // Usually not needed for UI-only transforms
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    /// 
    public sealed partial class CategoriesPage : Page
    {
        // Observable collections for data binding
        public ObservableCollection<Category> YourCategories { get; set; } = [];
        public ObservableCollection<Category> AllCategories { get; set; } = [];

        private bool _isEditMode = false;
        public bool IsEditMode
        {
            get => _isEditMode;
            set
            {
                _isEditMode = value;
            }
        }

        public CategoriesPage()
        {
            InitializeComponent();
            LoadCategories();
        }

        private void LoadCategories()
        {
            // TODO: Replace with actual database call
            // var yourCats = await DatabaseService.GetSubscribedCategoriesAsync();
            // var allCats = await DatabaseService.GetAllCategoriesAsync();

            // For now, mock data:
            YourCategories.Add(new Category
            {
                Id = "tech",
                Name = "Technology",
                IconGlyph = "\uE7F8"  // Unicode format instead of &#x
            });

            YourCategories.Add(new Category
            {
                Id = "gaming",
                Name = "Gaming",
                IconGlyph = "\uE7FC"
            });

            YourCategories.Add(new Category
            {
                Id = "art",
                Name = "Art & Design",
                IconGlyph = "\uE8B9"
            });

            // All Categories with subcategories
            var techCategory = new Category
            {
                Id = "tech",
                Name = "Technology",
                IconGlyph = "\uE7F8"
            };
            techCategory.Subcategories.Add(new Category { Id = "tech-ai", Name = "AI & Machine Learning" });
            techCategory.Subcategories.Add(new Category { Id = "tech-web", Name = "Web Development" });
            techCategory.Subcategories.Add(new Category { Id = "tech-security", Name = "Cybersecurity" });

            AllCategories.Add(techCategory);

            var gamingCategory = new Category
            {
                Id = "gaming",
                Name = "Gaming",
                IconGlyph = "\uE7FC"
            };
            gamingCategory.Subcategories.Add(new Category { Id = "gaming-fps", Name = "FPS" });
            gamingCategory.Subcategories.Add(new Category { Id = "gaming-rpg", Name = "RPG" });
            gamingCategory.Subcategories.Add(new Category { Id = "gaming-strategy", Name = "Strategy" });

            AllCategories.Add(gamingCategory);
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            _isEditMode = !_isEditMode;
            EditButton.Content = _isEditMode ? "Done" : "Edit";

            // Toggle visibility on all categories
            foreach (var category in YourCategories)
            {
                category.IsRemoveVisible = IsEditMode;
            }
        }

        private void CategoryCard_Click(object sender, RoutedEventArgs e)
        {
            if (_isEditMode) return;

            var button = sender as Button;
            var categoryId = button?.Tag as string;
            Debug.WriteLine($"Navigate to category: {categoryId}");

            // TODO: Navigate to category page
            // Frame.Navigate(typeof(CategoryFeedPage), categoryId);
        }

        private void RemoveCategory_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var categoryId = button?.Tag as string;

            // Find and remove from collection
            var categoryToRemove = YourCategories.FirstOrDefault(c => c.Id == categoryId);
            if (categoryToRemove != null)
            {
                YourCategories.Remove(categoryToRemove);
                // TODO: Call backend to unsubscribe
                // await DatabaseService.UnsubscribeAsync(categoryId);
            }
        }

        private void ExpandCategory_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var categoryId = button?.Tag as string;

            // Find the category
            var category = AllCategories.FirstOrDefault(c => c.Id == categoryId);
            if (category == null) return;

            // Toggle expanded state
            category.IsExpanded = !category.IsExpanded;

            // Find the chevron in the visual tree
            var icon = button?.Content as FontIcon;
            if (icon?.RenderTransform is RotateTransform rotate)
            {
                AnimateChevron(rotate, category.IsExpanded);
            }

            // Find subcategories container
            var container = button?.FindName("SubcategoriesContainer") as FrameworkElement;

            Debug.Assert(container != null);

            if (container != null)
            {
                if (category.IsExpanded)
                    Expand(container);
                else 
                    Collapse(container);
            }

            Debug.WriteLine($"Toggle expand for: {categoryId}");
        }

        private void NavigateToCategory_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var categoryId = button?.Tag as string;
            Debug.WriteLine($"Navigate to category: {categoryId}");

            // Navigate to category page
            Frame.Navigate(typeof(CategoryFeedPage), categoryId);
        }

        private static void AnimateChevron(RotateTransform transform, bool isExpanded)
        {
            var animation = new DoubleAnimation
            {
                To = isExpanded ? 90 : 0,
                Duration = new Duration(TimeSpan.FromMilliseconds(150)),
                EnableDependentAnimation = true
            };

            var storyboard = new Storyboard();
            storyboard.Children.Add(animation);

            Storyboard.SetTarget(animation, transform);
            Storyboard.SetTargetProperty(animation, "Angle");

            storyboard.Begin();
        }
        private static void Expand(FrameworkElement element)
        {
            // Measure the actual content size first
            element.Visibility = Visibility.Visible;
            element.MaxHeight = double.PositiveInfinity;
            element.UpdateLayout(); // Force layout pass

            var actualHeight = element.ActualHeight;
            if (actualHeight == 0)
            {
                // Fallback if measurement fails
                actualHeight = 150;
            }

            // Now animate from 0 to actualHeight
            var storyboard = new Storyboard();

            var opacity = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = ExpandDuration
            };

            var height = new DoubleAnimation
            {
                From = 0,
                To = actualHeight,
                Duration = ExpandDuration,
                EasingFunction = ExpandEase,
                EnableDependentAnimation = true  // ← ADD THIS!
            };

            Storyboard.SetTarget(opacity, element);
            Storyboard.SetTargetProperty(opacity, "Opacity");

            Storyboard.SetTarget(height, element);
            Storyboard.SetTargetProperty(height, "MaxHeight");

            storyboard.Children.Add(opacity);
            storyboard.Children.Add(height);
            storyboard.Begin();
        }

        private static void Collapse(FrameworkElement element)
        {
            var storyboard = new Storyboard();

            var opacity = new DoubleAnimation
            {
                To = 0,
                Duration = CollapseDuration
            };

            var height = new DoubleAnimation
            {
                To = 0,
                Duration = CollapseDuration,
                EasingFunction = CollapseEase,
                EnableDependentAnimation = true  // ← ADD THIS!
            };

            storyboard.Completed += (_, _) =>
            {
                element.Visibility = Visibility.Collapsed;
                element.MaxHeight = double.PositiveInfinity; // Reset for next expand
            };

            Storyboard.SetTarget(opacity, element);
            Storyboard.SetTargetProperty(opacity, "Opacity");

            Storyboard.SetTarget(height, element);
            Storyboard.SetTargetProperty(height, "MaxHeight");

            storyboard.Children.Add(opacity);
            storyboard.Children.Add(height);
            storyboard.Begin();
        }

        private static readonly TimeSpan ExpandDuration = TimeSpan.FromMilliseconds(220);
        private static readonly TimeSpan CollapseDuration = TimeSpan.FromMilliseconds(160);

        private static readonly EasingFunctionBase ExpandEase =
            new ExponentialEase { EasingMode = EasingMode.EaseOut };

        private static readonly EasingFunctionBase CollapseEase =
            new ExponentialEase { EasingMode = EasingMode.EaseIn };
    }
}
