using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using System;
using System.Numerics;
using System.Threading.Tasks;
using Encritical.Crypto;

namespace Encritical
{
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            this.InitializeComponent();

            try { this.Activate(); } catch { }

            try
            {
                this.AppWindow.Title = "Encritical";
            }
            catch { }

            if (NavView?.MenuItems?.Count > 0)
                NavView.SelectedItem = NavView.MenuItems[0];
        }

        private void NavView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
        {
            var container = args.SelectedItemContainer;
            string tag = container?.Tag?.ToString() ?? "dashboard";
            ShowPage(tag);
        }

        private void ShowPage(string tag)
        {
            Page_Dashboard.Visibility = Visibility.Collapsed;
            Page_Playfair.Visibility = Visibility.Collapsed;
            Page_RSA.Visibility = Visibility.Collapsed;
            Page_About.Visibility = Visibility.Collapsed;
            Page_Vigenere.Visibility = Visibility.Collapsed;
            Page_Caesar.Visibility = Visibility.Collapsed;

            Grid shown = null;
            switch (tag)
            {
                case "dashboard": Page_Dashboard.Visibility = Visibility.Visible; shown = Page_Dashboard; break;
                case "playfair": Page_Playfair.Visibility = Visibility.Visible; shown = Page_Playfair; break;
                case "rsa": Page_RSA.Visibility = Visibility.Visible; shown = Page_RSA; break;
                case "vigenere": Page_Vigenere.Visibility = Visibility.Visible; shown = Page_Vigenere; break;
                case "caesar": Page_Caesar.Visibility = Visibility.Visible; shown = Page_Caesar; break;
                case "about": Page_About.Visibility = Visibility.Visible; shown = Page_About; break;
                default: Page_Dashboard.Visibility = Visibility.Visible; shown = Page_Dashboard; break;
            }

            if (shown != null)
            {
                if (shown.RenderTransform == null || !(shown.RenderTransform is TranslateTransform))
                    shown.RenderTransform = new TranslateTransform() { Y = 8 };

                PlayFadeIn(shown);
            }
        }

        private void PlayFadeIn(UIElement target)
        {
            if (target == null) return;

            var sb = new Storyboard();

            var animOpacity = new DoubleAnimation
            {
                From = 0d,
                To = 1d,
                Duration = new Duration(TimeSpan.FromMilliseconds(260)),
                EnableDependentAnimation = true
            };
            Storyboard.SetTarget(animOpacity, target);
            Storyboard.SetTargetProperty(animOpacity, "Opacity");

            var animTranslate = new DoubleAnimation
            {
                From = 12d,
                To = 0d,
                Duration = new Duration(TimeSpan.FromMilliseconds(260)),
                EnableDependentAnimation = true
            };
            Storyboard.SetTarget(animTranslate, target);
            Storyboard.SetTargetProperty(animTranslate, "(UIElement.RenderTransform).(TranslateTransform.Y)");

            sb.Children.Add(animOpacity);
            sb.Children.Add(animTranslate);

            sb.Begin();
        }

        private void OpenPlayfair_Click(object sender, RoutedEventArgs e) => NavView.SelectedItem = NV_Playfair;
        private void OpenRSA_Click(object sender, RoutedEventArgs e) => NavView.SelectedItem = NV_RSA;
        private void OpenVigenere_Click(object sender, RoutedEventArgs e) => NavView.SelectedItem = NV_Vigenere;
        private void OpenCaesar_Click(object sender, RoutedEventArgs e) => NavView.SelectedItem = NV_Caesar;

        private void PF_Encrypt_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var key = PF_Key.Text ?? "";
                var input = PF_Input.Text ?? "";
                var cipher = Playfair.Encrypt(input, key);
                PF_Output.Text = cipher;
                PopulatePlayfairTableAndSteps(key, input, cipher);
            }
            catch (Exception ex)
            {
                PF_Output.Text = "Lỗi: " + ex.Message;
            }
        }

        private void PF_Decrypt_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var key = PF_Key.Text ?? "";
                var input = PF_Input.Text ?? "";
                var plain = Playfair.Decrypt(input, key);
                PF_Output.Text = plain;
                PopulatePlayfairTableAndSteps(key, plain, input);
            }
            catch (Exception ex)
            {
                PF_Output.Text = "Lỗi: " + ex.Message;
            }
        }

        private void PF_Clear_Click(object sender, RoutedEventArgs e)
        {
            PF_Key.Text = "";
            PF_Input.Text = "";
            PF_Output.Text = "";
            PF_Table.Children.Clear();
            PF_Steps.Children.Clear();
        }

        private Border[,] _pfCellBorders = new Border[5, 5];
        private void PF_Table_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            double totalW = PF_Table.ActualWidth;
            if (totalW <= 0) return;
            double cell = Math.Floor(totalW / 5.0);

            if (PF_Table.RowDefinitions.Count != 5)
            {
                PF_Table.RowDefinitions.Clear();
                for (int i = 0; i < 5; i++)
                    PF_Table.RowDefinitions.Add(new Microsoft.UI.Xaml.Controls.RowDefinition { Height = new GridLength(cell) });
            }
            else
            {
                for (int i = 0; i < 5; i++)
                    PF_Table.RowDefinitions[i].Height = new GridLength(cell);
            }

            PF_Table.Height = cell * 5;
        }

        private void PopulatePlayfairTableAndSteps(string key, string plaintext, string ciphertext)
        {
            try
            {
                PF_Table.Children.Clear();
                PF_Steps.Children.Clear();

                if (PF_Table.ColumnDefinitions.Count < 5)
                {
                    PF_Table.ColumnDefinitions.Clear();
                    for (int i = 0; i < 5; i++)
                        PF_Table.ColumnDefinitions.Add(new Microsoft.UI.Xaml.Controls.ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                }

                if (PF_Table.RowDefinitions.Count < 5)
                {
                    PF_Table.RowDefinitions.Clear();
                    for (int i = 0; i < 5; i++)
                        PF_Table.RowDefinitions.Add(new Microsoft.UI.Xaml.Controls.RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
                }

                _pfCellBorders = new Border[5, 5];

                var matrix = Playfair.BuildMatrix(key ?? "");
                if (matrix != null)
                {
                    for (int r = 0; r < 5; r++)
                    {
                        for (int c = 0; c < 5; c++)
                        {
                            var tb = new TextBlock
                            {
                                Text = matrix[r, c].ToString(),
                                FontWeight = Microsoft.UI.Text.FontWeights.SemiBold,
                                TextAlignment = TextAlignment.Center,
                                HorizontalAlignment = HorizontalAlignment.Center,
                                VerticalAlignment = VerticalAlignment.Center
                            };
                            var view = new Viewbox
                            {
                                Stretch = Stretch.Uniform,
                                Child = tb,
                                Margin = new Thickness(2)
                            };

                            var border = new Border
                            {
                                BorderThickness = new Thickness(1.2),
                                BorderBrush = new SolidColorBrush(Microsoft.UI.Colors.DarkGray) { Opacity = 0.25f },
                                CornerRadius = new CornerRadius(8),
                                Child = view,
                                Padding = new Thickness(6, 2, 6, 2),
                                Margin = new Thickness(6),
                                Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent),
                                HorizontalAlignment = HorizontalAlignment.Stretch,
                                VerticalAlignment = VerticalAlignment.Stretch
                            };

                            Grid.SetRow(border, r);
                            Grid.SetColumn(border, c);
                            PF_Table.Children.Add(border);
                            _pfCellBorders[r, c] = border;
                        }
                    }
                }

                var pairs = Playfair.SplitToDigraphs(plaintext ?? "");
                if (pairs != null && pairs.Count > 0)
                {
                    foreach (var p in pairs)
                    {
                        var t = new TextBlock { Text = p, FontSize = 14, Opacity = 0.95 };
                        PF_Steps.Children.Add(t);
                    }
                }
                else
                {
                    PF_Steps.Children.Add(new TextBlock { Text = $"Cipher length: {ciphertext?.Length ?? 0}" });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("PopulatePlayfair error: " + ex.Message);
            }
        }

        private void HighlightCells((int r, int c) a, (int r, int c) b)
        {
            for (int r = 0; r < 5; r++)
                for (int c = 0; c < 5; c++)
                    _pfCellBorders[r, c].Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent);

            if (_pfCellBorders[a.r, a.c] != null)
                _pfCellBorders[a.r, a.c].Background = new SolidColorBrush(Microsoft.UI.Colors.LightGoldenrodYellow) { Opacity = 0.30f };
            if (_pfCellBorders[b.r, b.c] != null)
                _pfCellBorders[b.r, b.c].Background = new SolidColorBrush(Microsoft.UI.Colors.LightGoldenrodYellow) { Opacity = 0.30f };
        }

        private async void RSA_Generate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                RSA_Generate.IsEnabled = false;
                RSA_Progress.Visibility = Visibility.Visible;
                RSA_Progress.IsActive = true;

                int bits = 512;
                if (RSA_Bits.SelectedItem is ComboBoxItem cbi && int.TryParse(cbi.Content?.ToString(), out var parsed)) bits = parsed;

                var kp = await Task.Run(() => RSAHelper.GenerateKeyPair(bits));

                RSA_E.Text = kp.PublicE.ToString();
                RSA_D.Text = kp.PrivateD.ToString();
                RSA_N.Text = kp.N.ToString();
            }
            catch (Exception ex)
            {
            }
            finally
            {
                RSA_Generate.IsEnabled = true;
                RSA_Progress.IsActive = false;
                RSA_Progress.Visibility = Visibility.Collapsed;
            }
        }

        private void RSA_Encrypt_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!BigInteger.TryParse(RSA_E.Text?.Trim(), out var ePub) ||
                    !BigInteger.TryParse(RSA_N.Text?.Trim(), out var n))
                {
                    return;
                }

                var plain = RSA_Plain.Text ?? "";
                var base64 = RSAHelper.EncryptStringToBase64(plain, ePub, n);
                RSA_Cipher.Text = base64;
            }
            catch (Exception ex)
            {
            }
        }

        private void RSA_Decrypt_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!BigInteger.TryParse(RSA_D.Text?.Trim(), out var d) ||
                    !BigInteger.TryParse(RSA_N.Text?.Trim(), out var n))
                {
                    return;
                }

                var base64 = RSA_Cipher.Text ?? "";
                var plain = RSAHelper.DecryptFromBase64(base64, d, n);
                var dlg = new ContentDialog()
                {
                    Title = "Plaintext",
                    Content = plain,
                    CloseButtonText = "OK",
                    XamlRoot = this.Content.XamlRoot
                };
                _ = dlg.ShowAsync();
            }
            catch (Exception ex)
            {
            }
        }

        private void RSA_Clear_Click(object sender, RoutedEventArgs e)
        {
            RSA_Bits.SelectedIndex = 0;
            RSA_E.Text = ""; RSA_D.Text = ""; RSA_N.Text = ""; RSA_Plain.Text = ""; RSA_Cipher.Text = "";
        }

        private void Vigenere_Encrypt_Click(object sender, RoutedEventArgs e)
        {
            var plain = Vigenere_Input.Text ?? "";
            var key = Vigenere_Key.Text ?? "";
            try
            {
                var cipher = Vigenere.Encrypt(plain, key, useRemoveDiacritics: true);
                Vigenere_Output.Text = cipher;
            }
            catch (Exception ex)
            {
                Vigenere_Status.Text = "Lỗi: " + ex.Message;
            }
        }

        private void Vigenere_Decrypt_Click(object sender, RoutedEventArgs e)
        {
            var cipher = Vigenere_Input.Text ?? "";
            var key = Vigenere_Key.Text ?? "";
            try
            {
                var plain = Vigenere.Decrypt(cipher, key, useRemoveDiacritics: true);
                Vigenere_Output.Text = plain;
            }
            catch (Exception ex)
            {
                Vigenere_Status.Text = "Lỗi: " + ex.Message;
            }
        }

        private void Vigenere_Clear_Click(object sender, RoutedEventArgs e)
        {
            Vigenere_Key.Text = "";
            Vigenere_Input.Text = "";
            Vigenere_Output.Text = "";
            Vigenere_Status.Text = "";
        }

        private void Caesar_Encrypt_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(Caesar_Shift.Text, out int s))
            {
                Caesar_Status.Text = "Shift không hợp lệ!";
                return;
            }

            Caesar_Output.Text = Caesar.Encrypt(Caesar_Input.Text, s);
            Caesar_Status.Text = "Đã mã hóa.";
        }

        private void Caesar_Decrypt_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(Caesar_Shift.Text, out int s))
            {
                Caesar_Status.Text = "Shift không hợp lệ!";
                return;
            }

            Caesar_Output.Text = Caesar.Decrypt(Caesar_Input.Text, s);
            Caesar_Status.Text = "Đã giải mã.";
        }

        private void Caesar_Clear_Click(object sender, RoutedEventArgs e)
        {
            Caesar_Shift.Text = "";
            Caesar_Input.Text = "";
            Caesar_Output.Text = "";
            Caesar_Status.Text = "";
        }
    }
}
