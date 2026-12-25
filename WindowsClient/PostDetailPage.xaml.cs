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
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using System.Xml.Linq;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace WindowsClient
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    /// 
    public class Reframe
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Username { get; set; }
        public string Timestamp { get; set; }
        public string Content { get; set; }

        // Up to 3 references
        public Reframe Reference1 { get; set; }
        public Reframe Reference2 { get; set; }
        public Reframe Reference3 { get; set; }

        public bool HasReferences => Reference1 != null || Reference2 != null || Reference3 != null;

        public string FullName => $"{FirstName} {LastName}";
    }

    public class NullToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            return value != null ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }

    public sealed partial class PostDetailPage : Page
    {
        private string _postId;
        private string _postAuthorId;
        private string _categoryId;
        private string _subcategoryId;
        private string _discussionId;
        private string _InterpretationAuthorId;
        private string _CorrectionAuthorId;
        private bool _isInterpretationExpanded = true;
        private bool _isCorrectionExpanded = false;
        private bool _isInterpretationTextExpanded = false;
        private bool _isCorrectionTextExpanded = false;

        private Reframe _pinnedRef1 = null;
        private Reframe _pinnedRef2 = null;
        private Reframe _pinnedRef3 = null;

        // Track expanded state for reference texts
        private readonly Dictionary<string, bool> _refTextExpanded = new();
        private readonly Dictionary<string, bool> _ReframeTextExpanded = new();

        public ObservableCollection<Reframe> Reframes { get; set; } = new();

        public PostDetailPage()
        {
            InitializeComponent();
        }

        private void ScrollView_Tapped(object sender, TappedRoutedEventArgs e)
        {
            this.Focus(FocusState.Programmatic);
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            _postId = e.Parameter as string;

            if (!string.IsNullOrEmpty(_postId))
            {
                LoadPost(_postId);
            }
        }

        private void LoadPost(string postId)
        {
            _discussionId = "discussion123";

            // TODO: Load from backend
            // Mock data
            _postAuthorId = "user_alice";
            _categoryId = "tech";
            _subcategoryId = "tech-ai";
            _InterpretationAuthorId = "user_bob";
            _CorrectionAuthorId = "user_alice";

            Debug.WriteLine($"Loaded post: {postId}");

            LoadReframes(postId);
        }

        // Note expand/collapse handlers
        private void InterpretationHeader_Click(object sender, RoutedEventArgs e)
        {
            _isInterpretationExpanded = !_isInterpretationExpanded;

            if (InterpretationChevron.RenderTransform is RotateTransform rotate1)
            {
                AnimateChevron(rotate1, _isInterpretationExpanded);
            }

            if (_isInterpretationExpanded)
            {
                Expand(InterpretationContent);
            }
            else
            {
                Collapse(InterpretationContent);
            }
        }

        private void CorrectionHeader_Click(object sender, RoutedEventArgs e)
        {
            _isCorrectionExpanded = !_isCorrectionExpanded;

            if (CorrectionChevron.RenderTransform is RotateTransform rotate2)
            {
                AnimateChevron(rotate2, _isCorrectionExpanded);
            }

            if (_isCorrectionExpanded)
            {
                Expand(CorrectionContent);
            }
            else
            {
                Collapse(CorrectionContent);
            }
        }

        // "See More..." handlers for Note text
        private void InterpretationText_Loaded(object sender, RoutedEventArgs e)
        {
            CheckTextTruncation(InterpretationText, InterpretationSeeMore);
        }

        private void CorrectionText_Loaded(object sender, RoutedEventArgs e)
        {
            CheckTextTruncation(CorrectionText, CorrectionSeeMore);
        }

        private void InterpretationSeeMore_Click(object sender, RoutedEventArgs e)
        {
            _isInterpretationTextExpanded = !_isInterpretationTextExpanded;

            if (_isInterpretationTextExpanded)
            {
                InterpretationText.MaxLines = 0;
                InterpretationText.TextTrimming = TextTrimming.None;
                InterpretationSeeMore.Content = "Collapse";
            }
            else
            {
                InterpretationText.MaxLines = 4;
                InterpretationText.TextTrimming = TextTrimming.CharacterEllipsis;
                InterpretationSeeMore.Content = "Show Full Interpretation";
            }
        }

        private void CorrectionSeeMore_Click(object sender, RoutedEventArgs e)
        {
            _isCorrectionTextExpanded = !_isCorrectionTextExpanded;

            if (_isCorrectionTextExpanded)
            {
                CorrectionText.MaxLines = 0;
                CorrectionText.TextTrimming = TextTrimming.None;
                CorrectionSeeMore.Content = "Collapse";
            }
            else
            {
                CorrectionText.MaxLines = 4;
                CorrectionText.TextTrimming = TextTrimming.CharacterEllipsis;
                CorrectionSeeMore.Content = "Show Full Correction";
            }
        }

        // Check if TextBlock is truncated
        private async void CheckTextTruncation(TextBlock textBlock, Button seeMoreButton)
        {
            // Wait a frame for layout to complete
            await System.Threading.Tasks.Task.Delay(1);

            if (textBlock.ActualWidth == 0)
            {
                // Not laid out yet, try again
                await System.Threading.Tasks.Task.Delay(50);
            }

            var width = textBlock.ActualWidth;
            if (width == 0) return; // Still not ready, give up

            // Measure the text without MaxLines constraint
            var originalMaxLines = textBlock.MaxLines;
            var originalTrimming = textBlock.TextTrimming;

            textBlock.MaxLines = 0;
            textBlock.TextTrimming = TextTrimming.None;
            textBlock.Measure(new Size(width, double.PositiveInfinity));
            var fullHeight = textBlock.DesiredSize.Height;

            // Restore original constraints and measure again
            textBlock.MaxLines = originalMaxLines;
            textBlock.TextTrimming = originalTrimming;
            textBlock.Measure(new Size(width, double.PositiveInfinity));
            var constrainedHeight = textBlock.DesiredSize.Height;

            // Show "See More" if text is truncated (with tolerance for rounding)
            seeMoreButton.Visibility = (fullHeight > constrainedHeight + 2)
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        // Reference "See More..." handlers
        private void RefText_Loaded(object sender, RoutedEventArgs e)
        {
            var textBlock = sender as TextBlock;
            if (textBlock == null) return;

            var refTag = textBlock.Tag as string; // "Ref1", "Ref2", "Ref3"
            if (string.IsNullOrEmpty(refTag)) return;

            // Find corresponding "See More" button
            var parent = VisualTreeHelper.GetParent(textBlock);
            while (parent != null && !(parent is StackPanel stackPanel && stackPanel.Name == $"{refTag}Content"))
            {
                parent = VisualTreeHelper.GetParent(parent);
            }

            if (parent is StackPanel content)
            {
                var seeMoreButton = FindChildByName(content, $"{refTag}SeeMore") as Button;
                if (seeMoreButton != null)
                {
                    CheckTextTruncation(textBlock, seeMoreButton);
                }
            }
        }

        private void RefSeeMore_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var textBlockName = button?.Tag as string; // "Ref1Text", "Ref2Text", "Ref3Text"

            if (string.IsNullOrEmpty(textBlockName)) return;

            // Find the TextBlock
            var parent = VisualTreeHelper.GetParent(button);
            while (parent != null && !(parent is StackPanel))
            {
                parent = VisualTreeHelper.GetParent(parent);
            }

            if (parent is StackPanel content)
            {
                var textBlock = FindChildByName(content, textBlockName) as TextBlock;
                if (textBlock != null)
                {
                    var key = textBlockName;
                    var isExpanded = _refTextExpanded.ContainsKey(key) && _refTextExpanded[key];

                    if (isExpanded)
                    {
                        textBlock.MaxLines = 3;
                        textBlock.TextTrimming = TextTrimming.CharacterEllipsis;
                        button.Content = "Show Full Referance";
                        _refTextExpanded[key] = false;
                    }
                    else
                    {
                        textBlock.MaxLines = 0;
                        textBlock.TextTrimming = TextTrimming.None;
                        button.Content = "Collapse";
                        _refTextExpanded[key] = true;
                    }
                }
            }
        }

        private void ViewDiscussion_Click(object sender, RoutedEventArgs e)
        {
            Debug.WriteLine($"Navigate to discussion: {_discussionId}");
            // TODO: Navigate to discussion page
        }

        // Navigation handlers
        private void PostAuthor_Click(object sender, RoutedEventArgs e)
        {
            Debug.WriteLine($"Navigate to profile: {_postAuthorId}");
            // TODO: Navigate to profile page
            // Frame.Navigate(typeof(ProfilePage), _postAuthorId);
        }

        private void InterpretationAuthor_Click(object sender, RoutedEventArgs e)
        {
            Debug.WriteLine($"Navigate to profile: {_InterpretationAuthorId}");
            // TODO: Navigate to profile page
            // Frame.Navigate(typeof(ProfilePage), _InterpretationAuthorId);
        }

        private void CorrectionAuthor_Click(object sender, RoutedEventArgs e)
        {
            Debug.WriteLine($"Navigate to profile: {_CorrectionAuthorId}");
            // TODO: Navigate to profile page
            // Frame.Navigate(typeof(ProfilePage), _CorrectionAuthorId);
        }

        private void Category_Click(object sender, RoutedEventArgs e)
        {
            var categoryId = _subcategoryId ?? _categoryId;
            Debug.WriteLine($"Navigate to category: {categoryId}");
            // TODO: Navigate to category page
            // Frame.Navigate(typeof(CategoryFeedPage), categoryId);
        }

        private void ReframeAuthor_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var userId = button?.Tag as string;

            if (!string.IsNullOrEmpty(userId))
            {
                Debug.WriteLine($"Navigate to profile: {userId}");
                // TODO: Navigate to profile page
                // Frame.Navigate(typeof(ProfilePage), userId);
            }
        }

        private void ReferenceAuthor_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var userId = button?.Tag as string;

            if (!string.IsNullOrEmpty(userId))
            {
                Debug.WriteLine($"Navigate to profile: {userId}");
                // TODO: Navigate to profile page
                // Frame.Navigate(typeof(ProfilePage), userId);
            }
        }

        // Reframe management
        private void LoadReframes(string postId)
        {
            Reframes.Add(new Reframe
            {
                Id = "c1",
                UserId = "user_charlie",
                FirstName = "Charlie",
                LastName = "Davis",
                Username = "@charlie",
                Timestamp = "1 hour ago",
                Content = "Great points! I've been thinking about this a lot lately."
            });

            Reframes.Add(new Reframe
            {
                Id = "c2",
                UserId = "user_diana",
                FirstName = "Diana",
                LastName = "Martinez",
                Username = "@diana",
                Timestamp = "45 minutes ago",
                Content = "I agree, but I think we also need to consider the economic implications."
            });

            Reframes.Add(new Reframe
            {
                Id = "c3",
                UserId = "user_eve",
                FirstName = "Eve",
                LastName = "Johnson",
                Username = "@eve",
                Timestamp = "20 minutes ago",
                Content = "This is exactly what I was looking for, thanks for sharing!"
            });

            ReframeCount.Text = $"{Reframes.Count} Reframes";
        }

        private void ReframeText_Loaded(object sender, RoutedEventArgs e)
        {
            var textBlock = sender as TextBlock;
            if (textBlock == null) return;

            var ReframeId = textBlock.Tag as string;
            if (string.IsNullOrEmpty(ReframeId)) return;

            // Find the See More button - it's the next sibling in the StackPanel
            var parent = VisualTreeHelper.GetParent(textBlock);
            if (parent is StackPanel stackPanel)
            {
                var seeMoreButton = FindChildByName(stackPanel, "ReframeSeeMore") as Button;
                if (seeMoreButton != null && seeMoreButton.Tag as string == ReframeId)
                {
                    CheckTextTruncation(textBlock, seeMoreButton);
                }
            }
        }

        private void ReframeSeeMore_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var ReframeId = button?.Tag as string;

            if (string.IsNullOrEmpty(ReframeId)) return;

            // Find the TextBlock - it's the previous sibling
            var parent = VisualTreeHelper.GetParent(button);
            if (parent is StackPanel stackPanel)
            {
                var textBlock = FindChildByName(stackPanel, "ReframeText") as TextBlock;
                if (textBlock != null && textBlock.Tag as string == ReframeId)
                {
                    var isExpanded = _ReframeTextExpanded.ContainsKey(ReframeId) && _ReframeTextExpanded[ReframeId];

                    if (isExpanded)
                    {
                        textBlock.MaxLines = 4;
                        textBlock.TextTrimming = TextTrimming.CharacterEllipsis;
                        button.Content = "See More...";
                        _ReframeTextExpanded[ReframeId] = false;
                    }
                    else
                    {
                        textBlock.MaxLines = 0;
                        textBlock.TextTrimming = TextTrimming.None;
                        button.Content = "See Less";
                        _ReframeTextExpanded[ReframeId] = true;
                    }
                }
            }
        }

        private void ReframeInput_TextChanged(object sender, TextChangedEventArgs e)
        {
            PostReframeButton.IsEnabled = !string.IsNullOrWhiteSpace(ReframeInput.Text);
        }

        private void PinReframeAsReference_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var ReframeId = button?.Tag as string;

            var Reframe = Reframes.FirstOrDefault(c => c.Id == ReframeId);
            if (Reframe == null) return;

            if (_pinnedRef1 == null)
            {
                _pinnedRef1 = Reframe;
                PinnedRef1.Visibility = Visibility.Visible;
                PinnedRef1Username.Text = Reframe.Username;
                PinnedRef1Content.Text = Reframe.Content;
            }
            else if (_pinnedRef2 == null)
            {
                _pinnedRef2 = Reframe;
                PinnedRef2.Visibility = Visibility.Visible;
                PinnedRef2Username.Text = Reframe.Username;
                PinnedRef2Content.Text = Reframe.Content;
            }
            else if (_pinnedRef3 == null)
            {
                _pinnedRef3 = Reframe;
                PinnedRef3.Visibility = Visibility.Visible;
                PinnedRef3Username.Text = Reframe.Username;
                PinnedRef3Content.Text = Reframe.Content;
            }
            else
            {
                Debug.WriteLine("All reference slots are full (max 3)");
                return;
            }

            PinnedReferencesContainer.Visibility = Visibility.Visible;
            ReframeInput.Focus(FocusState.Programmatic);

            Debug.WriteLine($"Pinned Reframe {ReframeId} as reference");
        }

        private void RemoveReference1_Click(object sender, RoutedEventArgs e)
        {
            _pinnedRef1 = null;
            PinnedRef1.Visibility = Visibility.Collapsed;
            UpdateReferencesVisibility();
        }

        private void RemoveReference2_Click(object sender, RoutedEventArgs e)
        {
            _pinnedRef2 = null;
            PinnedRef2.Visibility = Visibility.Collapsed;
            UpdateReferencesVisibility();
        }

        private void RemoveReference3_Click(object sender, RoutedEventArgs e)
        {
            _pinnedRef3 = null;
            PinnedRef3.Visibility = Visibility.Collapsed;
            UpdateReferencesVisibility();
        }

        private void UpdateReferencesVisibility()
        {
            if (_pinnedRef1 == null && _pinnedRef2 == null && _pinnedRef3 == null)
            {
                PinnedReferencesContainer.Visibility = Visibility.Collapsed;
            }
        }

        private void PostReframe_Click(object sender, RoutedEventArgs e)
        {
            var content = ReframeInput.Text.Trim();
            if (string.IsNullOrEmpty(content)) return;

            var newReframe = new Reframe
            {
                Id = Guid.NewGuid().ToString(),
                Username = "@you",
                Timestamp = "Just now",
                Content = content,
                Reference1 = _pinnedRef1,
                Reference2 = _pinnedRef2,
                Reference3 = _pinnedRef3
            };

            Debug.WriteLine($"Posting Reframe with references: {_pinnedRef1?.Id}, {_pinnedRef2?.Id}, {_pinnedRef3?.Id}");

            var tempReframes = Reframes.ToList();
            tempReframes.Insert(0, newReframe);
            Reframes.Clear();
            foreach (var c in tempReframes)
            {
                Reframes.Add(c);
            }

            ReframeInput.Text = string.Empty;
            _pinnedRef1 = null;
            _pinnedRef2 = null;
            _pinnedRef3 = null;
            PinnedRef1.Visibility = Visibility.Collapsed;
            PinnedRef2.Visibility = Visibility.Collapsed;
            PinnedRef3.Visibility = Visibility.Collapsed;
            PinnedReferencesContainer.Visibility = Visibility.Collapsed;

            ReframeCount.Text = $"{Reframes.Count} Reframes";
        }

        // Reference collapse/expand handlers
        private void ToggleReference1_Click(object sender, RoutedEventArgs e)
        {
            ToggleReferenceAnimated(sender, "Ref1Content", "Ref1Chevron");
        }

        private void ToggleReference2_Click(object sender, RoutedEventArgs e)
        {
            ToggleReferenceAnimated(sender, "Ref2Content", "Ref2Chevron");
        }

        private void ToggleReference3_Click(object sender, RoutedEventArgs e)
        {
            ToggleReferenceAnimated(sender, "Ref3Content", "Ref3Chevron");
        }

        private void ToggleReferenceAnimated(object sender, string contentName, string chevronName)
        {
            var button = sender as Button;
            if (button == null) return;

            var parent = VisualTreeHelper.GetParent(button) as FrameworkElement;
            while (parent != null && !(parent is Border))
            {
                parent = VisualTreeHelper.GetParent(parent) as FrameworkElement;
            }

            if (parent is Border border)
            {
                var content = FindChildByName(border, contentName) as StackPanel;
                var chevron = FindChildByName(border, chevronName) as FontIcon;

                if (content != null && chevron != null)
                {
                    bool isExpanded = content.Visibility == Visibility.Visible;

                    if (chevron.RenderTransform is RotateTransform rotate)
                    {
                        AnimateChevron(rotate, !isExpanded);
                    }

                    if (isExpanded)
                    {
                        Collapse(content);
                    }
                    else
                    {
                        Expand(content);
                    }
                }
            }
        }

        // Animation methods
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
            element.Visibility = Visibility.Visible;
            element.MaxHeight = 0;
            element.Opacity = 0;

            // Calculate approximate height based on content
            // For StackPanels with text, estimate conservatively
            double targetHeight = 300; // Reasonable max for expanded notes/references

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
                To = targetHeight,
                Duration = ExpandDuration,
                EasingFunction = ExpandEase,
                EnableDependentAnimation = true
            };

            storyboard.Completed += (_, _) =>
            {
                // After animation, allow it to be its natural size
                element.MaxHeight = double.PositiveInfinity;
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
                From = 1,
                To = 0,
                Duration = CollapseDuration
            };

            var height = new DoubleAnimation
            {
                From = element.ActualHeight,
                To = 0,
                Duration = CollapseDuration,
                EasingFunction = CollapseEase,
                EnableDependentAnimation = true
            };

            storyboard.Completed += (_, _) =>
            {
                element.Visibility = Visibility.Collapsed;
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

        // Helper method to find child elements by name
        private FrameworkElement FindChildByName(DependencyObject parent, string name)
        {
            int childCount = VisualTreeHelper.GetChildrenCount(parent);

            for (int i = 0; i < childCount; i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);

                if (child is FrameworkElement fe && fe.Name == name)
                {
                    return fe;
                }

                var result = FindChildByName(child, name);
                if (result != null)
                {
                    return result;
                }
            }

            return null;
        }
    }

}