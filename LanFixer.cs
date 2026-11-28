using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Reflection;
using System.Security.Principal;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Microsoft.Win32;

[assembly: AssemblyTitle("LanFixer — Мастер локальной сети и принтеров")]
[assembly: AssemblyProduct("LanFixer Utility")]
[assembly: AssemblyVersion("2.0.0.0")]

namespace LanFixerApp
{
    public class CheckItem
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Detail { get; set; }
        public bool IsOk { get; set; }
        public string IconData { get; set; }
    }

    public class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            string previewPath = null;
            for (int i = 0; i < args.Length; i++)
            {
                if (args[i] == "--preview-shot" && i + 1 < args.Length)
                    previewPath = args[i + 1];
            }

            if (previewPath == null && !IsAdministrator())
            {
                try
                {
                    var psi = new ProcessStartInfo(Assembly.GetExecutingAssembly().Location)
                    {
                        Verb = "runas",
                        UseShellExecute = true
                    };
                    Process.Start(psi);
                }
                catch { }
                return;
            }

            var app = new Application();
            app.ShutdownMode = ShutdownMode.OnMainWindowClose;
            var win = new MainWindow(previewPath);
            app.MainWindow = win;
            if (previewPath != null)
            {
                win.Show();
                app.Run();
            }
            else
            {
                win.ShowDialog();
            }
        }

        private static bool IsAdministrator()
        {
            try
            {
                var identity = WindowsIdentity.GetCurrent();
                var principal = new WindowsPrincipal(identity);
                return principal.IsInRole(WindowsBuiltInRole.Administrator);
            }
            catch { return false; }
        }
    }

    public class MainWindow : Window
    {
        // Palette — Dark VisionOS / Smart Home Glassmorphism
        private static readonly Color BgTop = Color.FromArgb(245, 28, 29, 39);
        private static readonly Color BgBottom = Color.FromArgb(245, 19, 20, 28);
        private static readonly Color CardBg = Color.FromArgb(28, 255, 255, 255);
        private static readonly Color CardHoverBg = Color.FromArgb(40, 255, 255, 255);
        private static readonly Color CardBorder = Color.FromArgb(46, 255, 255, 255);
        private static readonly Color TextPrimary = Color.FromRgb(245, 246, 250);
        private static readonly Color TextSecondary = Color.FromRgb(182, 187, 206);
        private static readonly Color AccentViolet = Color.FromRgb(118, 96, 245);
        private static readonly Color AccentMagenta = Color.FromRgb(198, 92, 168);
        private static readonly Color AccentPeach = Color.FromRgb(245, 162, 114);
        private static readonly Color StatusOk = Color.FromRgb(52, 211, 153);
        private static readonly Color StatusWarn = Color.FromRgb(251, 191, 36);
        private static readonly Color StatusErr = Color.FromRgb(248, 113, 113);

        // Vector icons (24x24 viewbox)
        private const string IconShield = "M12,2 L4,5.5 V11.5 C4,16.8 7.4,21.6 12,23 C16.6,21.6 20,16.8 20,11.5 V5.5 L12,2 Z M10.6,15.6 L7.3,12.3 L8.7,10.9 L10.6,12.8 L15.3,8.1 L16.7,9.5 L10.6,15.6 Z";
        private const string IconWrench = "M22.7,19 L13.6,9.9 C14.5,7.6 14,4.9 12.1,3 C10.1,1 7.1,0.6 4.7,1.7 L9,6 L6,9 L1.6,4.7 C0.4,7.1 0.9,10.1 2.9,12.1 C4.8,14 7.5,14.5 9.8,13.6 L18.9,22.7 C19.3,23.1 19.9,23.1 20.3,22.7 L22.6,20.4 C23.1,20 23.1,19.3 22.7,19 Z";
        private const string IconPrinter = "M19,8 H5 C3.3,8 2,9.3 2,11 V17 H6 V21 H18 V17 H22 V11 C22,9.3 20.7,8 19,8 Z M16,19 H8 V14 H16 V19 Z M19,12 C18.4,12 18,11.6 18,11 C18,10.4 18.4,10 19,10 C19.6,10 20,10.4 20,11 C20,11.6 19.6,12 19,12 Z M18,3 H6 V7 H18 V3 Z";
        private const string IconFolder = "M10,4 H4 C2.9,4 2,4.9 2,6 V18 C2,19.1 2.9,20 4,20 H20 C21.1,20 22,19.1 22,18 V8 C22,6.9 21.1,6 20,6 H12 L10,4 Z";
        private const string IconRefresh = "M17.65,6.35 C16.2,4.9 14.21,4 12,4 C7.58,4 4.01,7.58 4.01,12 C4.01,16.42 7.58,20 12,20 C15.73,20 18.84,17.45 19.73,14 H17.65 C16.83,16.33 14.61,18 12,18 C8.69,18 6,15.31 6,12 C6,8.69 8.69,6 12,6 C13.66,6 15.14,6.69 16.22,7.78 L13,11 H20 V4 L17.65,6.35 Z";
        private const string IconNetwork = "M12,2 C6.48,2 2,6.48 2,12 C2,17.52 6.48,22 12,22 C17.52,22 22,17.52 22,12 C22,6.48 17.52,2 12,2 Z M11,19.93 C7.05,19.44 4,16.08 4,12 C4,11.38 4.08,10.79 4.21,10.21 L9,15 V16 C9,17.1 9.9,18 11,18 V19.93 Z M17.9,17.39 C17.64,16.58 16.9,16 16,16 H15 V13 C15,12.45 14.55,12 14,12 H8 V10 H10 C10.55,10 11,9.55 11,9 V7 H13 C14.1,7 15,6.1 15,5 V4.59 C17.93,5.78 20,8.65 20,12 C20,14.08 19.2,15.97 17.9,17.39 Z";
        private const string IconService = "M19.14,12.94 C19.18,12.64 19.2,12.33 19.2,12 C19.2,11.68 19.18,11.36 19.13,11.06 L21.16,9.48 C21.34,9.34 21.39,9.07 21.28,8.87 L19.36,5.55 C19.24,5.33 18.99,5.26 18.77,5.33 L16.38,6.29 C15.88,5.91 15.35,5.59 14.76,5.35 L14.4,2.81 C14.36,2.57 14.16,2.4 13.92,2.4 H10.08 C9.84,2.4 9.65,2.57 9.61,2.81 L9.25,5.35 C8.66,5.59 8.12,5.92 7.63,6.29 L5.24,5.33 C5.02,5.25 4.77,5.33 4.65,5.55 L2.74,8.87 C2.62,9.08 2.66,9.34 2.86,9.48 L4.89,11.06 C4.84,11.36 4.8,11.69 4.8,12 C4.8,12.31 4.82,12.64 4.87,12.94 L2.84,14.52 C2.66,14.66 2.61,14.93 2.72,15.13 L4.64,18.45 C4.76,18.67 5.01,18.74 5.23,18.67 L7.62,17.71 C8.12,18.09 8.65,18.41 9.24,18.65 L9.6,21.19 C9.65,21.43 9.84,21.6 10.08,21.6 H13.92 C14.16,21.6 14.36,21.43 14.39,21.19 L14.75,18.65 C15.34,18.41 15.88,18.09 16.37,17.71 L18.76,18.67 C18.98,18.75 19.23,18.67 19.35,18.45 L21.27,15.13 C21.39,14.91 21.34,14.66 21.15,14.52 L19.14,12.94 Z M12,15.6 C10.02,15.6 8.4,13.98 8.4,12 C8.4,10.02 10.02,8.4 12,8.4 C13.98,8.4 15.6,10.02 15.6,12 C15.6,13.98 13.98,15.6 12,15.6 Z";
        private const string IconKey = "M12.65,10 C11.83,7.67 9.61,6 7,6 C3.69,6 1,8.69 1,12 C1,15.31 3.69,18 7,18 C9.61,18 11.83,16.33 12.65,14 H17 V18 H21 V14 H23 V10 H12.65 Z M7,14 C5.9,14 5,13.1 5,12 C5,10.9 5.9,10 7,10 C8.1,10 9,10.9 9,12 C9,13.1 8.1,14 7,14 Z";
        private const string IconLockOpen = "M18,8 H17 V6 C17,3.24 14.76,1 12,1 C9.72,1 7.8,2.52 7.21,4.61 L9.14,5.16 C9.5,3.92 10.64,3 12,3 C13.65,3 15,4.35 15,6 V8 H6 C4.9,8 4,8.9 4,10 V20 C4,21.1 4.9,22 6,22 H18 C19.1,22 20,21.1 20,20 V10 C20,8.9 19.1,8 18,8 Z M12,17 C10.9,17 10,16.1 10,15 C10,13.9 10.9,13 12,13 C13.1,13 14,13.9 14,15 C14,16.1 13.1,17 12,17 Z";
        private const string IconPing = "M12,2 C6.48,2 2,6.48 2,12 C2,17.52 6.48,22 12,22 C17.52,22 22,17.52 22,12 C22,6.48 17.52,2 12,2 Z M12,20 C7.58,20 4,16.42 4,12 C4,7.58 7.58,4 12,4 C16.42,4 20,7.58 20,12 C20,16.42 16.42,20 12,20 Z M12,7 C9.24,7 7,9.24 7,12 C7,14.76 9.24,17 12,17 C14.76,17 17,14.76 17,12 C17,9.24 14.76,7 12,7 Z M12,14 C10.9,14 10,13.1 10,12 C10,10.9 10.9,10 12,10 C13.1,10 14,10.9 14,12 C14,13.1 13.1,14 12,14 Z";
        private const string IconLog = "M14,2 H6 C4.9,2 4,2.9 4,4 V20 C4,21.1 4.9,22 6,22 H18 C19.1,22 20,21.1 20,20 V8 L14,2 Z M16,18 H8 V16 H16 V18 Z M16,14 H8 V12 H16 V14 Z M13,9 V3.5 L18.5,9 H13 Z";

        private readonly string _previewPath;
        private Border _dashboardView;
        private Border _logView;
        private Button _tabDashBtn;
        private Button _tabLogBtn;

        private StackPanel _checksPanel;
        private Canvas _gaugeCanvas;
        private TextBlock _gaugeMainText;
        private TextBlock _gaugeSubText;
        private TextBlock _gaugeTitleBadge;

        private Button _btnFixAll;
        private TextBlock _fixAllTitle;
        private TextBlock _fixAllSub;
        private Border _fixToggleThumb;
        private Border _fixToggleTrack;

        private TextBlock _spoolCountText;
        private Button _btnClearSpool;

        private TextBox _txtTarget;
        private TextBlock _pingStatusText;
        private Border _pingStatusDot;

        private TextBlock _footerStatusText;
        private Ellipse _footerStatusDot;
        private TextBox _logBox;

        private bool _isBusy = false;

        public MainWindow(string previewPath)
        {
            _previewPath = previewPath;
            Title = "LanFixer — Мастер локальной сети и принтеров";
            Width = 1056;
            Height = 740;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            ResizeMode = ResizeMode.CanMinimize;
            FontFamily = new FontFamily("Segoe UI");

            try
            {
                string exePath = Assembly.GetExecutingAssembly().Location;
                if (File.Exists(exePath))
                {
                    using (var sysIcon = System.Drawing.Icon.ExtractAssociatedIcon(exePath))
                    {
                        if (sysIcon != null)
                        {
                            Icon = System.Windows.Interop.Imaging.CreateBitmapSourceFromHIcon(
                                sysIcon.Handle, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
                        }
                    }
                }
            }
            catch { }

            BuildUI();
            ApplyCustomScrollbarStyle();
            Loaded += OnWindowLoaded;
        }

        private void ApplyCustomScrollbarStyle()
        {
            const string xaml = @"
<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
       xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
       TargetType='{x:Type ScrollBar}'>
    <Setter Property='OverridesDefaultStyle' Value='True'/>
    <Setter Property='Width' Value='6'/>
    <Setter Property='MinWidth' Value='6'/>
    <Setter Property='Template'>
        <Setter.Value>
            <ControlTemplate TargetType='{x:Type ScrollBar}'>
                <Grid Background='Transparent'>
                    <Track x:Name='PART_Track' IsDirectionReversed='True'>
                        <Track.Thumb>
                            <Thumb>
                                <Thumb.Template>
                                    <ControlTemplate TargetType='{x:Type Thumb}'>
                                        <Border CornerRadius='3' Background='#45FFFFFF'/>
                                    </ControlTemplate>
                                </Thumb.Template>
                            </Thumb>
                        </Track.Thumb>
                    </Track>
                </Grid>
            </ControlTemplate>
        </Setter.Value>
    </Setter>
</Style>";
            var sbStyle = (Style)System.Windows.Markup.XamlReader.Parse(xaml);
            Resources.Add(typeof(System.Windows.Controls.Primitives.ScrollBar), sbStyle);
        }

        private void BuildUI()
        {
            // Outer shadow wrapper
            var outerGrid = new Grid { Margin = new Thickness(18) };

            var mainShell = new Border
            {
                CornerRadius = new CornerRadius(26),
                BorderThickness = new Thickness(1),
                BorderBrush = new SolidColorBrush(Color.FromArgb(62, 255, 255, 255)),
                Background = new LinearGradientBrush(BgTop, BgBottom, new Point(0, 0), new Point(1, 1)),
                Effect = new DropShadowEffect
                {
                    Color = Colors.Black,
                    BlurRadius = 26,
                    ShadowDepth = 6,
                    Opacity = 0.65
                }
            };

            // Subtle ambient radial glow inside top-left & bottom-right
            var shellClipGrid = new Grid();
            var glowLayer = new Grid { IsHitTestVisible = false };
            glowLayer.Children.Add(new Ellipse
            {
                Width = 420,
                Height = 320,
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(-90, -100, 0, 0),
                Fill = new RadialGradientBrush(Color.FromArgb(46, 124, 108, 240), Color.FromArgb(0, 124, 108, 240))
            });
            glowLayer.Children.Add(new Ellipse
            {
                Width = 380,
                Height = 300,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Bottom,
                Margin = new Thickness(0, 0, -80, -90),
                Fill = new RadialGradientBrush(Color.FromArgb(36, 244, 114, 182), Color.FromArgb(0, 244, 114, 182))
            });

            var rootLayout = new Grid { Margin = new Thickness(20, 16, 20, 16) };
            rootLayout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Header pill
            rootLayout.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // Main body
            rootLayout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Footer status

            // --- ROW 0: TOP BAR ---
            var headerGrid = new Grid { Margin = new Thickness(0, 0, 0, 16) };
            headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            headerGrid.MouseLeftButtonDown += (s, e) => { if (e.ButtonState == MouseButtonState.Pressed) DragMove(); };

            // Brand + Host info pill
            var hostPill = new Border
            {
                CornerRadius = new CornerRadius(18),
                Background = new SolidColorBrush(Color.FromArgb(24, 255, 255, 255)),
                BorderBrush = new SolidColorBrush(CardBorder),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(12, 7, 14, 7)
            };
            var hostRow = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            hostRow.Children.Add(CreateVectorIcon(IconNetwork, 17, AccentViolet, new Thickness(0, 0, 9, 0)));
            hostRow.Children.Add(new TextBlock
            {
                Text = "LanFixer",
                Foreground = new SolidColorBrush(TextPrimary),
                FontWeight = FontWeights.SemiBold,
                FontSize = 13.5,
                VerticalAlignment = VerticalAlignment.Center
            });
            hostRow.Children.Add(new Border
            {
                Width = 1,
                Height = 14,
                Background = new SolidColorBrush(Color.FromArgb(55, 255, 255, 255)),
                Margin = new Thickness(10, 0, 10, 0),
                VerticalAlignment = VerticalAlignment.Center
            });
            string ipSummary = GetLocalIpSummary();
            hostRow.Children.Add(new TextBlock
            {
                Text = string.Format("{0}  •  {1}", Environment.MachineName, ipSummary),
                Foreground = new SolidColorBrush(TextSecondary),
                FontSize = 12,
                VerticalAlignment = VerticalAlignment.Center
            });
            hostPill.Child = hostRow;
            Grid.SetColumn(hostPill, 0);
            headerGrid.Children.Add(hostPill);

            // Center navigation pill (like reference top room selector)
            var navPill = new Border
            {
                CornerRadius = new CornerRadius(20),
                Background = new SolidColorBrush(Color.FromArgb(22, 255, 255, 255)),
                BorderBrush = new SolidColorBrush(CardBorder),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(4),
                HorizontalAlignment = HorizontalAlignment.Center
            };
            var navStack = new StackPanel { Orientation = Orientation.Horizontal };
            _tabDashBtn = CreatePillTab("Панель управления", true, () => SwitchTab(true));
            _tabLogBtn = CreatePillTab("Журнал операций", false, () => SwitchTab(false));
            navStack.Children.Add(_tabDashBtn);
            navStack.Children.Add(_tabLogBtn);
            navPill.Child = navStack;
            Grid.SetColumn(navPill, 1);
            headerGrid.Children.Add(navPill);

            // Window controls
            var winCtrl = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            winCtrl.Children.Add(CreateWindowBtn("—", false, () => WindowState = WindowState.Minimized));
            winCtrl.Children.Add(CreateWindowBtn("✕", true, () => Close()));
            Grid.SetColumn(winCtrl, 2);
            headerGrid.Children.Add(winCtrl);

            Grid.SetRow(headerGrid, 0);
            rootLayout.Children.Add(headerGrid);

            // --- ROW 1: LEFT DOCK + CONTENT ---
            var bodyGrid = new Grid();
            bodyGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto }); // Left dock
            bodyGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }); // Main content

            // Left floating glass dock
            var dock = new Border
            {
                Width = 54,
                CornerRadius = new CornerRadius(27),
                Background = new SolidColorBrush(Color.FromArgb(24, 255, 255, 255)),
                BorderBrush = new SolidColorBrush(CardBorder),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(0, 12, 0, 12),
                Margin = new Thickness(0, 0, 16, 0),
                VerticalAlignment = VerticalAlignment.Center
            };
            var dockStack = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center };
            dockStack.Children.Add(CreateDockBtn(IconRefresh, "Пересканировать систему", async () => await RunScanAsync()));
            dockStack.Children.Add(CreateDockBtn(IconWrench, "Полный ремонт сети и принтеров", async () => await RunFullRepairAsync()));
            dockStack.Children.Add(CreateDockBtn(IconPrinter, "Очистить зависшую очередь печати", async () => await RunClearSpoolerAsync()));
            dockStack.Children.Add(CreateDockBtn(IconFolder, "Открыть удалённый ПК в Проводнике", () => OpenTargetInExplorer()));
            dockStack.Children.Add(CreateDockBtn(IconLog, "Открыть журнал операций", () => SwitchTab(false)));
            dock.Child = dockStack;
            Grid.SetColumn(dock, 0);
            bodyGrid.Children.Add(dock);

            // Content container (Dashboard + Log)
            var contentHost = new Grid();
            _dashboardView = BuildDashboardView();
            _logView = BuildLogView();
            _logView.Visibility = Visibility.Collapsed;
            contentHost.Children.Add(_dashboardView);
            contentHost.Children.Add(_logView);

            Grid.SetColumn(contentHost, 1);
            bodyGrid.Children.Add(contentHost);

            Grid.SetRow(bodyGrid, 1);
            rootLayout.Children.Add(bodyGrid);

            // --- ROW 2: COMPACT FOOTER BAR ---
            var footerBar = new Border
            {
                CornerRadius = new CornerRadius(14),
                Background = new SolidColorBrush(Color.FromArgb(20, 255, 255, 255)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(32, 255, 255, 255)),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(14, 8, 14, 8),
                Margin = new Thickness(70, 14, 0, 0)
            };
            var footerGrid = new Grid();
            footerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            footerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var statusLeft = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            _footerStatusDot = new Ellipse
            {
                Width = 8,
                Height = 8,
                Fill = new SolidColorBrush(StatusOk),
                Margin = new Thickness(0, 0, 10, 0),
                VerticalAlignment = VerticalAlignment.Center
            };
            _footerStatusText = new TextBlock
            {
                Text = "Готово к работе. Права администратора подтверждены.",
                Foreground = new SolidColorBrush(TextSecondary),
                FontSize = 12.5,
                VerticalAlignment = VerticalAlignment.Center,
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            statusLeft.Children.Add(_footerStatusDot);
            statusLeft.Children.Add(_footerStatusText);
            Grid.SetColumn(statusLeft, 0);
            footerGrid.Children.Add(statusLeft);

            var openLogLink = CreateSubtleActionBtn("Подробнее в журнале", () => SwitchTab(false));
            Grid.SetColumn(openLogLink, 1);
            footerGrid.Children.Add(openLogLink);

            footerBar.Child = footerGrid;
            Grid.SetRow(footerBar, 2);
            rootLayout.Children.Add(footerBar);

            shellClipGrid.Children.Add(glowLayer);
            shellClipGrid.Children.Add(rootLayout);
            mainShell.Child = shellClipGrid;
            outerGrid.Children.Add(mainShell);
            Content = outerGrid;
        }

        private Border BuildDashboardView()
        {
            var container = new Border();
            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.22, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(16) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });

            // LEFT COLUMN: Subsystems Diagnostics + Bottom Action Pair
            var leftCol = new Grid();
            leftCol.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            leftCol.RowDefinitions.Add(new RowDefinition { Height = new GridLength(14) });
            leftCol.RowDefinitions.Add(new RowDefinition { Height = new GridLength(148) });

            // Card 1: Diagnostics list
            var diagCard = CreateGlassCard(new Thickness(16, 14, 16, 12));
            var diagGrid = new Grid();
            diagGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            diagGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            var diagHeader = new Grid { Margin = new Thickness(0, 0, 0, 10) };
            diagHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            diagHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var diagTitle = new TextBlock
            {
                Text = "Состояние узлов сети и печати",
                Foreground = new SolidColorBrush(TextPrimary),
                FontSize = 15.5,
                FontWeight = FontWeights.SemiBold,
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(diagTitle, 0);
            diagHeader.Children.Add(diagTitle);

            var rescanBtn = CreateSubtleActionBtn("Обновить", async () => await RunScanAsync());
            Grid.SetColumn(rescanBtn, 1);
            diagHeader.Children.Add(rescanBtn);

            Grid.SetRow(diagHeader, 0);
            diagGrid.Children.Add(diagHeader);

            var scroll = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
            };
            _checksPanel = new StackPanel();
            scroll.Content = _checksPanel;
            Grid.SetRow(scroll, 1);
            diagGrid.Children.Add(scroll);

            diagCard.Child = diagGrid;
            Grid.SetRow(diagCard, 0);
            leftCol.Children.Add(diagCard);

            // Bottom pair: Glowing Fix-All Card + Print Queue Card
            var bottomPair = new Grid();
            bottomPair.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.28, GridUnitType.Star) });
            bottomPair.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(14) });
            bottomPair.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });

            // Glowing gradient CTA card (Smart TV aesthetic from reference)
            var fixBrush = new LinearGradientBrush
            {
                StartPoint = new Point(0, 0),
                EndPoint = new Point(1, 1),
                GradientStops = new GradientStopCollection
                {
                    new GradientStop(Color.FromRgb(94, 76, 224), 0.0),
                    new GradientStop(Color.FromRgb(154, 82, 206), 0.55),
                    new GradientStop(Color.FromRgb(204, 88, 152), 1.0)
                }
            };

            _btnFixAll = new Button
            {
                Cursor = Cursors.Hand,
                BorderThickness = new Thickness(0),
                Background = Brushes.Transparent,
                Padding = new Thickness(0),
                HorizontalContentAlignment = HorizontalAlignment.Stretch,
                VerticalContentAlignment = VerticalAlignment.Stretch
            };

            var fixCardTemplate = new ControlTemplate(typeof(Button));
            var fixBorderFactory = new FrameworkElementFactory(typeof(Border));
            fixBorderFactory.Name = "bd";
            fixBorderFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(20));
            fixBorderFactory.SetValue(Border.BackgroundProperty, fixBrush);
            fixBorderFactory.SetValue(Border.BorderBrushProperty, new SolidColorBrush(Color.FromArgb(95, 255, 255, 255)));
            fixBorderFactory.SetValue(Border.BorderThicknessProperty, new Thickness(1));
            fixBorderFactory.SetValue(Border.PaddingProperty, new Thickness(18, 16, 18, 16));
            var cp = new FrameworkElementFactory(typeof(ContentPresenter));
            fixBorderFactory.AppendChild(cp);
            fixCardTemplate.VisualTree = fixBorderFactory;

            var hoverTrigger = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            hoverTrigger.Setters.Add(new Setter(Border.OpacityProperty, 0.92, "bd"));
            fixCardTemplate.Triggers.Add(hoverTrigger);
            var disabledTrigger = new Trigger { Property = UIElement.IsEnabledProperty, Value = false };
            disabledTrigger.Setters.Add(new Setter(Border.OpacityProperty, 0.65, "bd"));
            fixCardTemplate.Triggers.Add(disabledTrigger);
            _btnFixAll.Template = fixCardTemplate;

            var fixContent = new Grid();
            fixContent.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            fixContent.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            var fixTop = new Grid();
            fixTop.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            fixTop.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            fixTop.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var fixIconBadge = new Border
            {
                Width = 38,
                Height = 38,
                CornerRadius = new CornerRadius(12),
                Background = new SolidColorBrush(Color.FromArgb(46, 255, 255, 255)),
                Child = CreateVectorIcon(IconShield, 20, Colors.White, new Thickness(0))
            };
            Grid.SetColumn(fixIconBadge, 0);
            fixTop.Children.Add(fixIconBadge);

            // Pill toggle decoration like on reference card
            _fixToggleTrack = new Border
            {
                Width = 42,
                Height = 24,
                CornerRadius = new CornerRadius(12),
                Background = new SolidColorBrush(Color.FromArgb(65, 255, 255, 255)),
                Padding = new Thickness(3),
                VerticalAlignment = VerticalAlignment.Center
            };
            _fixToggleThumb = new Border
            {
                Width = 18,
                Height = 18,
                CornerRadius = new CornerRadius(9),
                Background = Brushes.White,
                HorizontalAlignment = HorizontalAlignment.Right
            };
            _fixToggleTrack.Child = _fixToggleThumb;
            Grid.SetColumn(_fixToggleTrack, 2);
            fixTop.Children.Add(_fixToggleTrack);

            Grid.SetRow(fixTop, 0);
            fixContent.Children.Add(fixTop);

            var fixTexts = new StackPanel { VerticalAlignment = VerticalAlignment.Bottom };
            _fixAllTitle = new TextBlock
            {
                Text = "Полный ремонт сети",
                Foreground = Brushes.White,
                FontSize = 15.5,
                FontWeight = FontWeights.SemiBold
            };
            _fixAllSub = new TextBlock
            {
                Text = "Исправить сеть, службы, RPC и SMB",
                Foreground = new SolidColorBrush(Color.FromArgb(230, 255, 255, 255)),
                FontSize = 12,
                Margin = new Thickness(0, 3, 0, 0),
                TextWrapping = TextWrapping.Wrap
            };
            fixTexts.Children.Add(_fixAllTitle);
            fixTexts.Children.Add(_fixAllSub);
            Grid.SetRow(fixTexts, 1);
            fixContent.Children.Add(fixTexts);

            _btnFixAll.Content = fixContent;
            _btnFixAll.Click += async (s, e) => await RunFullRepairAsync();
            Grid.SetColumn(_btnFixAll, 0);
            bottomPair.Children.Add(_btnFixAll);

            // Print Spooler Card
            var spoolCard = CreateGlassCard(new Thickness(16, 15, 16, 15));
            var spoolGrid = new Grid();
            spoolGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            spoolGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            spoolGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var spoolTop = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            spoolTop.Children.Add(CreateVectorIcon(IconPrinter, 18, AccentPeach, new Thickness(0, 0, 8, 0)));
            spoolTop.Children.Add(new TextBlock
            {
                Text = "Очередь печати",
                Foreground = new SolidColorBrush(TextPrimary),
                FontSize = 14,
                FontWeight = FontWeights.SemiBold
            });
            Grid.SetRow(spoolTop, 0);
            spoolGrid.Children.Add(spoolTop);

            _spoolCountText = new TextBlock
            {
                Text = "Очередь свободна (0)",
                Foreground = new SolidColorBrush(TextSecondary),
                FontSize = 12.5,
                VerticalAlignment = VerticalAlignment.Center,
                TextWrapping = TextWrapping.Wrap
            };
            Grid.SetRow(_spoolCountText, 1);
            spoolGrid.Children.Add(_spoolCountText);

            _btnClearSpool = CreateGlassButton("Очистить очередь", IconRefresh, async () => await RunClearSpoolerAsync(), false);
            Grid.SetRow(_btnClearSpool, 2);
            spoolGrid.Children.Add(_btnClearSpool);

            spoolCard.Child = spoolGrid;
            Grid.SetColumn(spoolCard, 2);
            bottomPair.Children.Add(spoolCard);

            Grid.SetRow(bottomPair, 2);
            leftCol.Children.Add(bottomPair);

            Grid.SetColumn(leftCol, 0);
            grid.Children.Add(leftCol);

            // RIGHT COLUMN: Radial Gauge Card (Smart plug 65W style) + Remote Host Card
            var rightCol = new Grid();
            rightCol.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1.18, GridUnitType.Star) });
            rightCol.RowDefinitions.Add(new RowDefinition { Height = new GridLength(14) });
            rightCol.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1.0, GridUnitType.Star) });

            // Radial Gauge Card
            var gaugeCard = CreateGlassCard(new Thickness(18, 16, 18, 16));
            var gaugeLayout = new Grid();
            gaugeLayout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            gaugeLayout.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            var gaugeHeader = new Grid();
            gaugeHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            gaugeHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            gaugeHeader.Children.Add(new TextBlock
            {
                Text = "Здоровье сети",
                Foreground = new SolidColorBrush(TextPrimary),
                FontSize = 15.5,
                FontWeight = FontWeights.SemiBold,
                VerticalAlignment = VerticalAlignment.Center
            });

            var badgeBorder = new Border
            {
                CornerRadius = new CornerRadius(10),
                Background = new SolidColorBrush(Color.FromArgb(30, 52, 211, 153)),
                Padding = new Thickness(9, 4, 9, 4)
            };
            _gaugeTitleBadge = new TextBlock
            {
                Text = "Проверка...",
                Foreground = new SolidColorBrush(StatusOk),
                FontSize = 11.5,
                FontWeight = FontWeights.SemiBold
            };
            badgeBorder.Child = _gaugeTitleBadge;
            Grid.SetColumn(badgeBorder, 1);
            gaugeHeader.Children.Add(badgeBorder);

            Grid.SetRow(gaugeHeader, 0);
            gaugeLayout.Children.Add(gaugeHeader);

            var gaugeCenter = new Grid { HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 4, 0, 0) };
            _gaugeCanvas = new Canvas { Width = 236, Height = 214 };
            gaugeCenter.Children.Add(_gaugeCanvas);

            var gaugeLabels = new StackPanel { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 14, 0, 0) };
            _gaugeMainText = new TextBlock
            {
                Text = "—",
                Foreground = new SolidColorBrush(TextPrimary),
                FontSize = 36,
                FontWeight = FontWeights.SemiBold,
                HorizontalAlignment = HorizontalAlignment.Center
            };
            _gaugeSubText = new TextBlock
            {
                Text = "Сканирование системы",
                Foreground = new SolidColorBrush(TextSecondary),
                FontSize = 11.5,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 2, 0, 0)
            };
            gaugeLabels.Children.Add(_gaugeMainText);
            gaugeLabels.Children.Add(_gaugeSubText);
            gaugeCenter.Children.Add(gaugeLabels);

            Grid.SetRow(gaugeCenter, 1);
            gaugeLayout.Children.Add(gaugeCenter);

            gaugeCard.Child = gaugeLayout;
            Grid.SetRow(gaugeCard, 0);
            rightCol.Children.Add(gaugeCard);

            // Remote PC & Printers Card
            var remoteCard = CreateGlassCard(new Thickness(18, 16, 18, 16));
            var remoteGrid = new Grid();
            remoteGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            remoteGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            remoteGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            remoteGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var remoteHeader = new Grid { Margin = new Thickness(0, 0, 0, 10) };
            remoteHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            remoteHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            remoteHeader.Children.Add(new TextBlock
            {
                Text = "Удалённый ПК и принтеры",
                Foreground = new SolidColorBrush(TextPrimary),
                FontSize = 15,
                FontWeight = FontWeights.SemiBold,
                VerticalAlignment = VerticalAlignment.Center
            });

            var pingPill = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            _pingStatusDot = new Border
            {
                Width = 7,
                Height = 7,
                CornerRadius = new CornerRadius(4),
                Background = new SolidColorBrush(TextSecondary),
                Margin = new Thickness(0, 0, 6, 0),
                VerticalAlignment = VerticalAlignment.Center
            };
            _pingStatusText = new TextBlock
            {
                Text = "Не проверен",
                Foreground = new SolidColorBrush(TextSecondary),
                FontSize = 11.5,
                VerticalAlignment = VerticalAlignment.Center
            };
            pingPill.Children.Add(_pingStatusDot);
            pingPill.Children.Add(_pingStatusText);
            Grid.SetColumn(pingPill, 1);
            remoteHeader.Children.Add(pingPill);

            Grid.SetRow(remoteHeader, 0);
            remoteGrid.Children.Add(remoteHeader);

            // Modern rounded input
            var inputWrap = new Border
            {
                CornerRadius = new CornerRadius(12),
                Background = new SolidColorBrush(Color.FromArgb(40, 0, 0, 0)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(45, 255, 255, 255)),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(12, 8, 12, 8),
                Margin = new Thickness(0, 0, 0, 10)
            };
            _txtTarget = new TextBox
            {
                Text = "WIN-1SCPCE344K0",
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Foreground = new SolidColorBrush(TextPrimary),
                CaretBrush = new SolidColorBrush(AccentViolet),
                SelectionBrush = new SolidColorBrush(AccentViolet),
                FontSize = 13.5,
                FontFamily = new FontFamily("Consolas"),
                VerticalContentAlignment = VerticalAlignment.Center
            };
            inputWrap.Child = _txtTarget;
            Grid.SetRow(inputWrap, 1);
            remoteGrid.Children.Add(inputWrap);

            // Two action buttons row 1: Ping + Guest access
            var btnRow1 = new Grid { Margin = new Thickness(0, 0, 0, 8), VerticalAlignment = VerticalAlignment.Bottom };
            btnRow1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0.85, GridUnitType.Star) });
            btnRow1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(8) });
            btnRow1.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.15, GridUnitType.Star) });

            var btnPing = CreateGlassButton("Проверить связь", IconPing, async () => await RunPingAsync(), false);
            Grid.SetColumn(btnPing, 0);
            btnRow1.Children.Add(btnPing);

            var btnCred = CreateGlassButton("Доступ без пароля", IconLockOpen, () => SaveGuestCredentials(), false);
            Grid.SetColumn(btnCred, 2);
            btnRow1.Children.Add(btnCred);

            Grid.SetRow(btnRow1, 2);
            remoteGrid.Children.Add(btnRow1);

            // Full-width Explorer button
            var btnExplorer = CreateGlassButton("Открыть ПК в Проводнике", IconFolder, () => OpenTargetInExplorer(), true);
            Grid.SetRow(btnExplorer, 3);
            remoteGrid.Children.Add(btnExplorer);

            remoteCard.Child = remoteGrid;
            Grid.SetRow(remoteCard, 2);
            rightCol.Children.Add(remoteCard);

            Grid.SetColumn(rightCol, 2);
            grid.Children.Add(rightCol);

            container.Child = grid;
            return container;
        }

        private Border BuildLogView()
        {
            var card = CreateGlassCard(new Thickness(20, 18, 20, 18));
            var grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            var head = new Grid { Margin = new Thickness(0, 0, 0, 12) };
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            head.Children.Add(new TextBlock
            {
                Text = "Журнал диагностики и операций",
                Foreground = new SolidColorBrush(TextPrimary),
                FontSize = 16,
                FontWeight = FontWeights.SemiBold,
                VerticalAlignment = VerticalAlignment.Center
            });

            var actions = new StackPanel { Orientation = Orientation.Horizontal };
            actions.Children.Add(CreateSubtleActionBtn("Копировать журнал", () =>
            {
                try
                {
                    Clipboard.SetText(_logBox.Text);
                    SetFooterStatus("Журнал скопирован в буфер обмена.", StatusOk);
                }
                catch { }
            }));
            actions.Children.Add(new Border { Width = 8 });
            actions.Children.Add(CreateSubtleActionBtn("Назад к панели", () => SwitchTab(true)));
            Grid.SetColumn(actions, 1);
            head.Children.Add(actions);

            Grid.SetRow(head, 0);
            grid.Children.Add(head);

            var logContainer = new Border
            {
                CornerRadius = new CornerRadius(14),
                Background = new SolidColorBrush(Color.FromArgb(140, 10, 11, 16)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(30, 255, 255, 255)),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(14)
            };
            _logBox = new TextBox
            {
                IsReadOnly = true,
                AcceptsReturn = true,
                TextWrapping = TextWrapping.Wrap,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Foreground = new SolidColorBrush(Color.FromRgb(218, 224, 240)),
                SelectionBrush = new SolidColorBrush(AccentViolet),
                FontFamily = new FontFamily("Consolas"),
                FontSize = 12.5
            };
            logContainer.Child = _logBox;
            Grid.SetRow(logContainer, 1);
            grid.Children.Add(logContainer);

            card.Child = grid;
            return card;
        }

        private Border CreateGlassCard(Thickness padding)
        {
            return new Border
            {
                CornerRadius = new CornerRadius(20),
                Background = new SolidColorBrush(CardBg),
                BorderBrush = new SolidColorBrush(CardBorder),
                BorderThickness = new Thickness(1),
                Padding = padding
            };
        }

        private Button CreatePillTab(string title, bool active, Action onClick)
        {
            var btn = new Button
            {
                Content = title,
                Cursor = Cursors.Hand,
                FontSize = 12.5,
                FontWeight = FontWeights.Medium,
                Padding = new Thickness(16, 7, 16, 7),
                BorderThickness = new Thickness(0),
                Foreground = new SolidColorBrush(active ? Colors.White : TextSecondary)
            };
            ApplyPillTemplate(btn, active);
            btn.Click += (s, e) => onClick();
            return btn;
        }

        private void ApplyPillTemplate(Button btn, bool active)
        {
            btn.Foreground = new SolidColorBrush(active ? Colors.White : TextSecondary);
            var tpl = new ControlTemplate(typeof(Button));
            var bd = new FrameworkElementFactory(typeof(Border));
            bd.Name = "bd";
            bd.SetValue(Border.CornerRadiusProperty, new CornerRadius(16));
            bd.SetValue(Border.PaddingProperty, new Thickness(16, 7, 16, 7));
            bd.SetValue(Border.BackgroundProperty, active
                ? new SolidColorBrush(Color.FromArgb(72, 255, 255, 255))
                : Brushes.Transparent);
            var cp = new FrameworkElementFactory(typeof(ContentPresenter));
            cp.SetValue(HorizontalAlignmentProperty, HorizontalAlignment.Center);
            cp.SetValue(VerticalAlignmentProperty, VerticalAlignment.Center);
            bd.AppendChild(cp);
            tpl.VisualTree = bd;

            if (!active)
            {
                var tr = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
                tr.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush(Color.FromArgb(24, 255, 255, 255)), "bd"));
                tpl.Triggers.Add(tr);
            }
            btn.Template = tpl;
        }

        private void SwitchTab(bool showDashboard)
        {
            _dashboardView.Visibility = showDashboard ? Visibility.Visible : Visibility.Collapsed;
            _logView.Visibility = showDashboard ? Visibility.Collapsed : Visibility.Visible;
            ApplyPillTemplate(_tabDashBtn, showDashboard);
            ApplyPillTemplate(_tabLogBtn, !showDashboard);
        }

        private Button CreateWindowBtn(string symbol, bool isClose, Action onClick)
        {
            var btn = new Button
            {
                Content = symbol,
                Width = 32,
                Height = 32,
                Margin = new Thickness(6, 0, 0, 0),
                Cursor = Cursors.Hand,
                Foreground = new SolidColorBrush(TextSecondary),
                FontSize = 12,
                FontWeight = FontWeights.SemiBold
            };
            var tpl = new ControlTemplate(typeof(Button));
            var bd = new FrameworkElementFactory(typeof(Border));
            bd.Name = "bd";
            bd.SetValue(Border.CornerRadiusProperty, new CornerRadius(16));
            bd.SetValue(Border.BackgroundProperty, new SolidColorBrush(Color.FromArgb(24, 255, 255, 255)));
            bd.SetValue(Border.BorderBrushProperty, new SolidColorBrush(Color.FromArgb(38, 255, 255, 255)));
            bd.SetValue(Border.BorderThicknessProperty, new Thickness(1));
            var cp = new FrameworkElementFactory(typeof(ContentPresenter));
            cp.SetValue(HorizontalAlignmentProperty, HorizontalAlignment.Center);
            cp.SetValue(VerticalAlignmentProperty, VerticalAlignment.Center);
            bd.AppendChild(cp);
            tpl.VisualTree = bd;

            var tr = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            tr.Setters.Add(new Setter(Border.BackgroundProperty,
                isClose ? new SolidColorBrush(Color.FromArgb(190, 220, 68, 68)) : new SolidColorBrush(Color.FromArgb(52, 255, 255, 255)), "bd"));
            tpl.Triggers.Add(tr);
            btn.Template = tpl;
            btn.Click += (s, e) => onClick();
            return btn;
        }

        private Button CreateDockBtn(string iconData, string tooltip, Action onClick)
        {
            var btn = new Button
            {
                Width = 38,
                Height = 38,
                Margin = new Thickness(0, 5, 0, 5),
                Cursor = Cursors.Hand,
                ToolTip = tooltip,
                Content = CreateVectorIcon(iconData, 18, TextPrimary, new Thickness(0))
            };
            var tpl = new ControlTemplate(typeof(Button));
            var bd = new FrameworkElementFactory(typeof(Border));
            bd.Name = "bd";
            bd.SetValue(Border.CornerRadiusProperty, new CornerRadius(19));
            bd.SetValue(Border.BackgroundProperty, new SolidColorBrush(Color.FromArgb(0, 255, 255, 255)));
            var cp = new FrameworkElementFactory(typeof(ContentPresenter));
            cp.SetValue(HorizontalAlignmentProperty, HorizontalAlignment.Center);
            cp.SetValue(VerticalAlignmentProperty, VerticalAlignment.Center);
            bd.AppendChild(cp);
            tpl.VisualTree = bd;

            var tr = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            tr.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush(Color.FromArgb(46, 255, 255, 255)), "bd"));
            tpl.Triggers.Add(tr);
            btn.Template = tpl;
            btn.Click += (s, e) => onClick();
            return btn;
        }

        private Button CreateGlassButton(string text, string iconData, Action onClick, bool emphasized)
        {
            var row = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
            row.Children.Add(CreateVectorIcon(iconData, 14, emphasized ? Colors.White : TextPrimary, new Thickness(0, 0, 7, 0)));
            row.Children.Add(new TextBlock
            {
                Text = text,
                Foreground = new SolidColorBrush(emphasized ? Colors.White : TextPrimary),
                FontSize = 12.5,
                FontWeight = FontWeights.Medium,
                VerticalAlignment = VerticalAlignment.Center
            });

            var btn = new Button
            {
                Content = row,
                Height = 36,
                Cursor = Cursors.Hand
            };

            var bgNormal = emphasized
                ? new SolidColorBrush(Color.FromArgb(75, 118, 96, 245))
                : new SolidColorBrush(Color.FromArgb(26, 255, 255, 255));
            var bgHover = emphasized
                ? new SolidColorBrush(Color.FromArgb(115, 118, 96, 245))
                : new SolidColorBrush(Color.FromArgb(46, 255, 255, 255));

            var tpl = new ControlTemplate(typeof(Button));
            var bd = new FrameworkElementFactory(typeof(Border));
            bd.Name = "bd";
            bd.SetValue(Border.CornerRadiusProperty, new CornerRadius(12));
            bd.SetValue(Border.BackgroundProperty, bgNormal);
            bd.SetValue(Border.BorderBrushProperty, new SolidColorBrush(emphasized ? Color.FromArgb(110, 156, 138, 255) : Color.FromArgb(42, 255, 255, 255)));
            bd.SetValue(Border.BorderThicknessProperty, new Thickness(1));
            bd.SetValue(Border.PaddingProperty, new Thickness(10, 0, 10, 0));
            var cp = new FrameworkElementFactory(typeof(ContentPresenter));
            cp.SetValue(HorizontalAlignmentProperty, HorizontalAlignment.Center);
            cp.SetValue(VerticalAlignmentProperty, VerticalAlignment.Center);
            bd.AppendChild(cp);
            tpl.VisualTree = bd;

            var tr = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            tr.Setters.Add(new Setter(Border.BackgroundProperty, bgHover, "bd"));
            tpl.Triggers.Add(tr);

            var dis = new Trigger { Property = UIElement.IsEnabledProperty, Value = false };
            dis.Setters.Add(new Setter(Border.OpacityProperty, 0.5, "bd"));
            tpl.Triggers.Add(dis);

            btn.Template = tpl;
            btn.Click += (s, e) => onClick();
            return btn;
        }

        private Button CreateSubtleActionBtn(string text, Action onClick)
        {
            var btn = new Button
            {
                Content = text,
                Cursor = Cursors.Hand,
                Foreground = new SolidColorBrush(TextSecondary),
                FontSize = 12,
                FontWeight = FontWeights.Medium
            };
            var tpl = new ControlTemplate(typeof(Button));
            var bd = new FrameworkElementFactory(typeof(Border));
            bd.Name = "bd";
            bd.SetValue(Border.CornerRadiusProperty, new CornerRadius(10));
            bd.SetValue(Border.BackgroundProperty, new SolidColorBrush(Color.FromArgb(20, 255, 255, 255)));
            bd.SetValue(Border.BorderBrushProperty, new SolidColorBrush(Color.FromArgb(32, 255, 255, 255)));
            bd.SetValue(Border.BorderThicknessProperty, new Thickness(1));
            bd.SetValue(Border.PaddingProperty, new Thickness(10, 4, 10, 4));
            var cp = new FrameworkElementFactory(typeof(ContentPresenter));
            cp.SetValue(HorizontalAlignmentProperty, HorizontalAlignment.Center);
            cp.SetValue(VerticalAlignmentProperty, VerticalAlignment.Center);
            bd.AppendChild(cp);
            tpl.VisualTree = bd;

            var tr = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            tr.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush(Color.FromArgb(42, 255, 255, 255)), "bd"));
            tpl.Triggers.Add(tr);

            btn.Template = tpl;
            btn.Click += (s, e) => onClick();
            return btn;
        }

        private Viewbox CreateVectorIcon(string pathData, double size, Color color, Thickness margin)
        {
            var path = new System.Windows.Shapes.Path
            {
                Data = Geometry.Parse(pathData),
                Fill = new SolidColorBrush(color),
                Stretch = Stretch.Uniform
            };
            return new Viewbox
            {
                Width = size,
                Height = size,
                Margin = margin,
                Child = path,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center
            };
        }

        private async void OnWindowLoaded(object sender, RoutedEventArgs e)
        {
            WriteLog("Утилита LanFixer запущена.");
            await RunScanAsync();

            if (!string.IsNullOrEmpty(_previewPath))
            {
                await Task.Delay(250);
                RenderWindowToPng(_previewPath);
                Application.Current.Shutdown();
            }
        }

        private void RenderWindowToPng(string path)
        {
            try
            {
                UpdateLayout();
                var dpi = VisualTreeHelper.GetDpi(this);
                int pxW = (int)Math.Ceiling(ActualWidth * dpi.DpiScaleX);
                int pxH = (int)Math.Ceiling(ActualHeight * dpi.DpiScaleY);
                var rtb = new RenderTargetBitmap(pxW, pxH, dpi.PixelsPerInchX, dpi.PixelsPerInchY, PixelFormats.Pbgra32);
                rtb.Render(this);
                var enc = new PngBitmapEncoder();
                enc.Frames.Add(BitmapFrame.Create(rtb));
                using (var fs = File.Create(path))
                    enc.Save(fs);
            }
            catch { }
        }

        private void DrawRadialGauge(int okCount, int totalCount)
        {
            _gaugeCanvas.Children.Clear();
            double cx = _gaugeCanvas.Width / 2.0;
            double cy = _gaugeCanvas.Height / 2.0 + 10;
            double rOuter = 98;
            double rInner = 82;
            int segments = 36;
            double startDeg = 135;
            double sweepDeg = 270;

            double ratio = totalCount > 0 ? (double)okCount / totalCount : 0;
            int activeSegments = (int)Math.Round(ratio * segments);

            for (int i = 0; i < segments; i++)
            {
                double t = (double)i / (segments - 1);
                double angleRad = (startDeg + t * sweepDeg) * Math.PI / 180.0;
                double x1 = cx + Math.Cos(angleRad) * rInner;
                double y1 = cy + Math.Sin(angleRad) * rInner;
                double x2 = cx + Math.Cos(angleRad) * rOuter;
                double y2 = cy + Math.Sin(angleRad) * rOuter;

                Color segColor;
                if (i < activeSegments)
                {
                    if (ratio >= 0.999)
                    {
                        segColor = LerpColor(AccentViolet, StatusOk, t);
                    }
                    else
                    {
                        segColor = t < 0.5
                            ? LerpColor(AccentViolet, AccentMagenta, t * 2)
                            : LerpColor(AccentMagenta, AccentPeach, (t - 0.5) * 2);
                    }
                }
                else
                {
                    segColor = Color.FromArgb(38, 255, 255, 255);
                }

                var tick = new Line
                {
                    X1 = x1,
                    Y1 = y1,
                    X2 = x2,
                    Y2 = y2,
                    Stroke = new SolidColorBrush(segColor),
                    StrokeThickness = 3.6,
                    StrokeStartLineCap = PenLineCap.Round,
                    StrokeEndLineCap = PenLineCap.Round
                };
                _gaugeCanvas.Children.Add(tick);
            }

            int pct = totalCount > 0 ? (int)Math.Round(ratio * 100) : 0;
            _gaugeMainText.Text = pct + "%";
            _gaugeSubText.Text = string.Format("В норме: {0} из {1} узлов", okCount, totalCount);

            if (okCount == totalCount)
            {
                _gaugeTitleBadge.Text = "Система готова";
                _gaugeTitleBadge.Foreground = new SolidColorBrush(StatusOk);
                ((Border)_gaugeTitleBadge.Parent).Background = new SolidColorBrush(Color.FromArgb(32, 52, 211, 153));
            }
            else
            {
                _gaugeTitleBadge.Text = "Нужен ремонт";
                _gaugeTitleBadge.Foreground = new SolidColorBrush(StatusWarn);
                ((Border)_gaugeTitleBadge.Parent).Background = new SolidColorBrush(Color.FromArgb(32, 251, 191, 36));
            }
        }

        private static Color LerpColor(Color a, Color b, double t)
        {
            t = Math.Max(0, Math.Min(1, t));
            return Color.FromRgb(
                (byte)(a.R + (b.R - a.R) * t),
                (byte)(a.G + (b.G - a.G) * t),
                (byte)(a.B + (b.B - a.B) * t));
        }

        private void RenderCheckItems(List<CheckItem> items, int spoolFiles)
        {
            _checksPanel.Children.Clear();
            foreach (var item in items)
            {
                var rowCard = new Border
                {
                    CornerRadius = new CornerRadius(12),
                    Background = new SolidColorBrush(Color.FromArgb(16, 255, 255, 255)),
                    BorderBrush = new SolidColorBrush(item.IsOk ? Color.FromArgb(34, 52, 211, 153) : Color.FromArgb(52, 251, 191, 36)),
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(11, 7, 11, 7),
                    Margin = new Thickness(0, 0, 0, 6)
                };

                var row = new Grid();
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                var iconBadge = new Border
                {
                    Width = 28,
                    Height = 28,
                    CornerRadius = new CornerRadius(9),
                    Background = new SolidColorBrush(item.IsOk ? Color.FromArgb(30, 52, 211, 153) : Color.FromArgb(34, 251, 191, 36)),
                    Margin = new Thickness(0, 0, 11, 0),
                    Child = CreateVectorIcon(item.IconData, 15, item.IsOk ? StatusOk : StatusWarn, new Thickness(0))
                };
                Grid.SetColumn(iconBadge, 0);
                row.Children.Add(iconBadge);

                var texts = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
                texts.Children.Add(new TextBlock
                {
                    Text = item.Title,
                    Foreground = new SolidColorBrush(TextPrimary),
                    FontSize = 13,
                    FontWeight = FontWeights.Medium
                });
                texts.Children.Add(new TextBlock
                {
                    Text = item.Detail,
                    Foreground = new SolidColorBrush(TextSecondary),
                    FontSize = 11.5,
                    Margin = new Thickness(0, 1, 0, 0),
                    TextTrimming = TextTrimming.CharacterEllipsis
                });
                Grid.SetColumn(texts, 1);
                row.Children.Add(texts);

                var pill = new Border
                {
                    CornerRadius = new CornerRadius(8),
                    Background = new SolidColorBrush(item.IsOk ? Color.FromArgb(28, 52, 211, 153) : Color.FromArgb(32, 251, 191, 36)),
                    Padding = new Thickness(8, 3, 8, 3),
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(8, 0, 0, 0)
                };
                pill.Child = new TextBlock
                {
                    Text = item.IsOk ? "OK" : "Исправить",
                    Foreground = new SolidColorBrush(item.IsOk ? StatusOk : StatusWarn),
                    FontSize = 11,
                    FontWeight = FontWeights.SemiBold
                };
                Grid.SetColumn(pill, 2);
                row.Children.Add(pill);

                rowCard.Child = row;
                _checksPanel.Children.Add(rowCard);
            }

            _spoolCountText.Text = spoolFiles == 0
                ? "Очередь свободна (0 заданий)"
                : string.Format("Обнаружено заданий в очереди: {0}", spoolFiles);
            _spoolCountText.Foreground = new SolidColorBrush(spoolFiles == 0 ? TextSecondary : StatusWarn);

            int okCount = items.Count(x => x.IsOk);
            DrawRadialGauge(okCount, items.Count);
        }

        private async Task RunScanAsync()
        {
            if (_isBusy) return;
            SetBusy(true, "Сканирование локальной сети и служб...");
            var result = await Task.Run(() => ScanSystem());
            RenderCheckItems(result.Item1, result.Item2);
            int ok = result.Item1.Count(x => x.IsOk);
            string msg = ok == result.Item1.Count
                ? "Сканирование завершено: все 6 подсистем настроены корректно."
                : string.Format("Сканирование завершено: в норме {0} из {1} узлов. Нажмите «Полный ремонт сети».", ok, result.Item1.Count);
            WriteLog(msg);
            SetFooterStatus(msg, ok == result.Item1.Count ? StatusOk : StatusWarn);
            SetBusy(false, null);
        }

        private async Task RunFullRepairAsync()
        {
            if (_isBusy) return;
            SetBusy(true, "Выполняется диагностика и ремонт...");
            _fixAllTitle.Text = "Идёт настройка...";
            _fixAllSub.Text = "Применение параметров сети, служб и реестра";
            _fixToggleThumb.HorizontalAlignment = HorizontalAlignment.Left;

            WriteLog("=== ЗАПУСК ПОЛНОЙ ДИАГНОСТИКИ И РЕМОНТА ===");
            await Task.Run(() => PerformFullRepair());
            var scan = await Task.Run(() => ScanSystem());
            RenderCheckItems(scan.Item1, scan.Item2);

            _fixAllTitle.Text = "Полный ремонт сети";
            _fixAllSub.Text = "Исправить сеть, службы, RPC и SMB";
            _fixToggleThumb.HorizontalAlignment = HorizontalAlignment.Right;

            int ok = scan.Item1.Count(x => x.IsOk);
            string summary = ok == scan.Item1.Count
                ? "Ремонт завершён! Все параметры применены (рекомендуется перезагрузка)."
                : string.Format("Ремонт выполнен. Активных узлов в норме: {0} из {1}.", ok, scan.Item1.Count);
            WriteLog("=== " + summary + " ===");
            SetFooterStatus(summary, ok == scan.Item1.Count ? StatusOk : StatusWarn);
            SetBusy(false, null);
        }

        private async Task RunClearSpoolerAsync()
        {
            if (_isBusy) return;
            SetBusy(true, "Очистка очереди печати...");
            await Task.Run(() => ClearPrintSpooler());
            var scan = await Task.Run(() => ScanSystem());
            RenderCheckItems(scan.Item1, scan.Item2);
            SetFooterStatus("Очередь печати полностью очищена и перезапущена.", StatusOk);
            SetBusy(false, null);
        }

        private async Task RunPingAsync()
        {
            string target = GetTargetHost();
            if (string.IsNullOrEmpty(target))
            {
                SetFooterStatus("Укажите имя ПК или IP-адрес для проверки.", StatusErr);
                return;
            }
            _pingStatusText.Text = "Проверка...";
            _pingStatusDot.Background = new SolidColorBrush(StatusWarn);
            WriteLog(string.Format("Проверка связи с '{0}'...", target));

            var res = await Task.Run(() =>
            {
                try
                {
                    using (var ping = new Ping())
                    {
                        var reply = ping.Send(target, 1500);
                        if (reply != null && reply.Status == IPStatus.Success)
                            return Tuple.Create(true, string.Format("Доступен ({0} мс)", reply.RoundtripTime), reply.Address.ToString());
                        return Tuple.Create(false, "Не отвечает", "");
                    }
                }
                catch (Exception ex)
                {
                    return Tuple.Create(false, "Узел не найден", ex.Message);
                }
            });

            if (res.Item1)
            {
                _pingStatusText.Text = res.Item2;
                _pingStatusText.Foreground = new SolidColorBrush(StatusOk);
                _pingStatusDot.Background = new SolidColorBrush(StatusOk);
                string msg = string.Format("Узел '{0}' ({1}) отвечает по сети ({2}).", target, res.Item3, res.Item2);
                WriteLog(" -> " + msg);
                SetFooterStatus(msg, StatusOk);
            }
            else
            {
                _pingStatusText.Text = res.Item2;
                _pingStatusText.Foreground = new SolidColorBrush(StatusErr);
                _pingStatusDot.Background = new SolidColorBrush(StatusErr);
                string msg = string.Format("Узел '{0}' не отвечает (выключен, неверное имя или закрыт брандмауэром).", target);
                WriteLog(" -> " + msg);
                SetFooterStatus(msg, StatusErr);
            }
        }

        private void SaveGuestCredentials()
        {
            string target = GetTargetHost();
            if (string.IsNullOrEmpty(target))
            {
                SetFooterStatus("Укажите имя ПК или IP-адрес в поле ввода.", StatusErr);
                return;
            }
            RunHiddenProcess("cmd.exe", string.Format("/c cmdkey /add:\"{0}\" /user:Guest /pass:\"\" >nul 2>&1", target));
            string msg = string.Format("Гостевые учётные данные (Guest без пароля) сохранены для '{0}'.", target);
            WriteLog(msg);
            SetFooterStatus(msg, StatusOk);
        }

        private void OpenTargetInExplorer()
        {
            string target = GetTargetHost();
            if (string.IsNullOrEmpty(target))
            {
                SetFooterStatus("Введите имя ПК или его IP-адрес.", StatusErr);
                return;
            }
            try
            {
                Process.Start("explorer.exe", "\\\\" + target);
                string msg = string.Format("Открыт сетевой узел \\\\{0} в Проводнике (дважды кликните по принтеру для установки).", target);
                WriteLog(msg);
                SetFooterStatus(msg, StatusOk);
            }
            catch (Exception ex)
            {
                WriteLog("Ошибка запуска Проводника: " + ex.Message);
                SetFooterStatus("Не удалось открыть узел в Проводнике.", StatusErr);
            }
        }

        private string GetTargetHost()
        {
            return (_txtTarget.Text ?? "").Trim().TrimStart('\\');
        }

        private void SetBusy(bool busy, string status)
        {
            _isBusy = busy;
            _btnFixAll.IsEnabled = !busy;
            _btnClearSpool.IsEnabled = !busy;
            if (!string.IsNullOrEmpty(status))
                SetFooterStatus(status, AccentViolet);
        }

        private void SetFooterStatus(string text, Color dotColor)
        {
            Dispatcher.Invoke(() =>
            {
                _footerStatusText.Text = text;
                _footerStatusDot.Fill = new SolidColorBrush(dotColor);
            });
        }

        private void WriteLog(string text)
        {
            string line = string.Format("[{0}] {1}", DateTime.Now.ToString("HH:mm:ss"), text);
            Dispatcher.Invoke(() =>
            {
                _logBox.AppendText(line + Environment.NewLine);
                _logBox.ScrollToEnd();
            });
        }

        // --- SYSTEM SCANNING & REPAIR ---

        private Tuple<List<CheckItem>, int> ScanSystem()
        {
            var list = new List<CheckItem>();

            // 1. Network profile
            bool profileOk = true;
            string profileDetail = "Частная сеть (Private)";
            try
            {
                var publicNames = new List<string>();
                var allNames = new List<string>();
                using (var searcher = new ManagementObjectSearcher(@"root\StandardCimv2",
                    "SELECT Name, NetworkCategory, IPv4Connectivity FROM MSFT_NetConnectionProfile WHERE IPv4Connectivity != 0"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        string name = Convert.ToString(obj["Name"]);
                        int cat = Convert.ToInt32(obj["NetworkCategory"]);
                        allNames.Add(name);
                        if (cat == 0) publicNames.Add(name);
                    }
                }
                if (publicNames.Count > 0)
                {
                    profileOk = false;
                    profileDetail = "Общедоступная: " + string.Join(", ", publicNames);
                }
                else if (allNames.Count > 0)
                {
                    profileDetail = "Частная (" + string.Join(", ", allNames) + ")";
                }
            }
            catch
            {
                profileDetail = "Не удалось прочитать профиль";
            }
            list.Add(new CheckItem { Id = "profile", Title = "Профиль активной сети", Detail = profileDetail, IsOk = profileOk, IconData = IconNetwork });

            // 2. Services
            string[] reqServices = { "FDResPub", "fdPHost", "SSDPSRV", "upnphost", "LanmanServer", "LanmanWorkstation", "Spooler" };
            int runningCount = 0;
            var downNames = new List<string>();
            foreach (var sName in reqServices)
            {
                try
                {
                    using (var sc = new ServiceController(sName))
                    {
                        bool isAuto = ReadDword(@"SYSTEM\CurrentControlSet\Services\" + sName, "Start") == 2;
                        if (sc.Status == ServiceControllerStatus.Running && isAuto)
                            runningCount++;
                        else
                            downNames.Add(sName);
                    }
                }
                catch { downNames.Add(sName); }
            }
            list.Add(new CheckItem
            {
                Id = "services",
                Title = "Службы обнаружения и печати",
                Detail = downNames.Count == 0
                    ? string.Format("Все {0} служб запущены в автозапуске", reqServices.Length)
                    : string.Format("Активно {0} из {1} (нужно запустить: {2})", runningCount, reqServices.Length, downNames.Count),
                IsOk = downNames.Count == 0,
                IconData = IconService
            });

            // 3. Firewall
            bool fwOk = CheckFirewallRules();
            list.Add(new CheckItem
            {
                Id = "firewall",
                Title = "Правила Брандмауэра Windows",
                Detail = fwOk ? "Обнаружение сети и общий доступ разрешены" : "Не все правила обнаружения/доступа активны",
                IsOk = fwOk,
                IconData = IconShield
            });

            // 4. RPC Printer Patches
            bool rpcNamedPipe = ReadDword(@"SOFTWARE\Policies\Microsoft\Windows NT\Printers\RPC", "RpcUseNamedPipeProtocol") == 1;
            bool rpcNoAuth = ReadDword(@"SOFTWARE\Policies\Microsoft\Windows NT\Printers\RPC", "RpcAuthentication") == 0;
            bool privacyDisabled = ReadDword(@"SYSTEM\CurrentControlSet\Control\Print", "RpcAuthnLevelPrivacyEnabled") == 0;
            bool rpcOk = rpcNamedPipe && rpcNoAuth && privacyDisabled;
            list.Add(new CheckItem
            {
                Id = "rpc",
                Title = "Печать по RPC (0x00000709 / 0x0000011b)",
                Detail = rpcOk ? "Named Pipes включён, блокировка конфиденциальности снята" : "Требуется патч реестра RPC для сетевых принтеров",
                IsOk = rpcOk,
                IconData = IconPrinter
            });

            // 5. SMB Guest Access
            bool guestAuth = ReadDword(@"SYSTEM\CurrentControlSet\Services\LanmanWorkstation\Parameters", "AllowInsecureGuestAuth") == 1;
            bool everyoneAnon = ReadDword(@"SYSTEM\CurrentControlSet\Control\Lsa", "everyoneincludesanonymous") == 1;
            bool restrictAnonZero = ReadDword(@"SYSTEM\CurrentControlSet\Control\Lsa", "restrictanonymous") == 0;
            bool smbSignOff = ReadDword(@"SYSTEM\CurrentControlSet\Services\LanmanWorkstation\Parameters", "RequireSecuritySignature") == 0;
            bool smbOk = guestAuth && everyoneAnon && restrictAnonZero && smbSignOff;
            list.Add(new CheckItem
            {
                Id = "smb",
                Title = "Гостевой доступ SMB без пароля",
                Detail = smbOk ? "Вход без пароля разрешён, подпись SMB отключена" : "Требуется настройка гостевого входа для общих папок",
                IsOk = smbOk,
                IconData = IconKey
            });

            // 6. Print Spooler Queue
            int spoolFiles = 0;
            try
            {
                string spoolDir = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), @"System32\spool\PRINTERS");
                if (Directory.Exists(spoolDir))
                    spoolFiles = Directory.GetFiles(spoolDir).Length;
            }
            catch { }
            list.Add(new CheckItem
            {
                Id = "spooler",
                Title = "Очередь заданий печати (Spooler)",
                Detail = spoolFiles == 0 ? "Зависших заданий не найдено" : string.Format("В очереди зависло файлов: {0}", spoolFiles),
                IsOk = spoolFiles == 0,
                IconData = IconWrench
            });

            return Tuple.Create(list, spoolFiles);
        }

        private void PerformFullRepair()
        {
            // 1. Network Profile -> Private
            WriteLog("[1/6] Перевод активных профилей сети в Частный (Private)...");
            RunPowerShell("Get-NetConnectionProfile | Where-Object { $_.IPv4Connectivity -ne 'Disconnected' -and $_.NetworkCategory -eq 'Public' } | Set-NetConnectionProfile -NetworkCategory Private -ErrorAction SilentlyContinue");

            // 2. Services
            WriteLog("[2/6] Настройка автозапуска и запуск сетевых служб...");
            string[] services = { "FDResPub", "fdPHost", "SSDPSRV", "upnphost", "LanmanServer", "LanmanWorkstation", "Spooler" };
            foreach (var s in services)
            {
                RunHiddenProcess("sc.exe", string.Format("config \"{0}\" start= auto", s));
                try
                {
                    using (var sc = new ServiceController(s))
                    {
                        if (sc.Status != ServiceControllerStatus.Running)
                        {
                            sc.Start();
                            sc.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(5));
                        }
                    }
                }
                catch { }
            }

            // 3. Firewall
            WriteLog("[3/6] Разрешение сетевого обнаружения и общего доступа в Брандмауэре...");
            RunHiddenProcess("netsh", "advfirewall firewall set rule group=\"@FirewallAPI.dll,-32752\" new enable=Yes");
            RunHiddenProcess("netsh", "advfirewall firewall set rule group=\"@FirewallAPI.dll,-28502\" new enable=Yes");

            // 4. RPC Printer fixes
            WriteLog("[4/6] Применение патчей сетевых принтеров (0x00000709 / 0x0000011b / 0x00000bc4)...");
            WriteDword(@"SOFTWARE\Policies\Microsoft\Windows NT\Printers\RPC", "RpcUseNamedPipeProtocol", 1);
            WriteDword(@"SOFTWARE\Policies\Microsoft\Windows NT\Printers\RPC", "RpcAuthentication", 0);
            WriteDword(@"SYSTEM\CurrentControlSet\Control\Print", "RpcAuthnLevelPrivacyEnabled", 0);

            // 5. SMB Guest Access
            WriteLog("[5/6] Включение гостевого доступа SMB и отключение обязательной подписи...");
            WriteDword(@"SYSTEM\CurrentControlSet\Services\LanmanWorkstation\Parameters", "AllowInsecureGuestAuth", 1);
            WriteDword(@"SYSTEM\CurrentControlSet\Control\Lsa", "everyoneincludesanonymous", 1);
            WriteDword(@"SYSTEM\CurrentControlSet\Control\Lsa", "restrictanonymous", 0);
            RunPowerShell("if (Get-Command Set-SmbClientConfiguration -ErrorAction SilentlyContinue) { Set-SmbClientConfiguration -RequireSecuritySignature $false -EnableInsecureGuestLogons $true -Force -ErrorAction SilentlyContinue; Set-SmbServerConfiguration -RequireSecuritySignature $false -Force -ErrorAction SilentlyContinue }");

            // 6. Flush DNS/NetBIOS + Restart Spooler
            WriteLog("[6/6] Сброс кэша DNS/NetBIOS и перезапуск Диспетчера печати...");
            RunHiddenProcess("ipconfig", "/flushdns");
            RunHiddenProcess("nbtstat", "-R");
            RunHiddenProcess("nbtstat", "-RR");
            RestartService("Spooler");
        }

        private void ClearPrintSpooler()
        {
            WriteLog("Остановка службы печати и очистка зависших заданий...");
            try
            {
                using (var sc = new ServiceController("Spooler"))
                {
                    if (sc.Status == ServiceControllerStatus.Running)
                    {
                        sc.Stop();
                        sc.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(8));
                    }
                }
            }
            catch { }

            try
            {
                string spoolDir = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), @"System32\spool\PRINTERS");
                if (Directory.Exists(spoolDir))
                {
                    foreach (var file in Directory.GetFiles(spoolDir))
                    {
                        try { File.Delete(file); } catch { }
                    }
                }
            }
            catch { }

            try
            {
                using (var sc = new ServiceController("Spooler"))
                {
                    sc.Start();
                    sc.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(8));
                }
            }
            catch { }
            WriteLog("Очередь печати очищена и служба запущена.");
        }

        private static void RestartService(string name)
        {
            try
            {
                using (var sc = new ServiceController(name))
                {
                    if (sc.Status == ServiceControllerStatus.Running)
                    {
                        sc.Stop();
                        sc.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(8));
                    }
                    sc.Start();
                    sc.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(8));
                }
            }
            catch { }
        }

        private static bool CheckFirewallRules()
        {
            try
            {
                Type fwType = Type.GetTypeFromProgID("HNetCfg.FwPolicy2");
                if (fwType == null) return false;
                dynamic policy = Activator.CreateInstance(fwType);
                int currentProfiles = (int)policy.CurrentProfileTypes;
                bool hasDiscovery = false;
                bool hasSharing = false;
                foreach (dynamic rule in policy.Rules)
                {
                    string grp = rule.Grouping as string;
                    if (string.IsNullOrEmpty(grp)) continue;
                    if (grp.IndexOf("-32752", StringComparison.OrdinalIgnoreCase) >= 0 && rule.Enabled && (rule.Profiles & currentProfiles) != 0)
                        hasDiscovery = true;
                    if (grp.IndexOf("-28502", StringComparison.OrdinalIgnoreCase) >= 0 && rule.Enabled && (rule.Profiles & currentProfiles) != 0)
                        hasSharing = true;
                    if (hasDiscovery && hasSharing) return true;
                }
                return hasDiscovery && hasSharing;
            }
            catch { return false; }
        }

        private static int? ReadDword(string subKey, string valueName)
        {
            try
            {
                using (var key = Registry.LocalMachine.OpenSubKey(subKey, false))
                {
                    if (key == null) return null;
                    object val = key.GetValue(valueName);
                    return val != null ? (int?)Convert.ToInt32(val) : null;
                }
            }
            catch { return null; }
        }

        private static void WriteDword(string subKey, string valueName, int value)
        {
            try
            {
                using (var key = Registry.LocalMachine.CreateSubKey(subKey))
                {
                    if (key != null) key.SetValue(valueName, value, RegistryValueKind.DWord);
                }
            }
            catch { }
        }

        private static void RunPowerShell(string script)
        {
            string encoded = Convert.ToBase64String(Encoding.Unicode.GetBytes(script));
            RunHiddenProcess("powershell.exe", "-NoProfile -ExecutionPolicy Bypass -EncodedCommand " + encoded);
        }

        private static void RunHiddenProcess(string file, string args)
        {
            try
            {
                var psi = new ProcessStartInfo(file, args)
                {
                    CreateNoWindow = true,
                    UseShellExecute = false,
                    WindowStyle = ProcessWindowStyle.Hidden
                };
                using (var p = Process.Start(psi))
                {
                    if (p != null) p.WaitForExit(15000);
                }
            }
            catch { }
        }

        private static string GetLocalIpSummary()
        {
            try
            {
                var ips = new List<string>();
                foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus != OperationalStatus.Up) continue;
                    if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
                    foreach (var ua in ni.GetIPProperties().UnicastAddresses)
                    {
                        if (ua.Address.AddressFamily == AddressFamily.InterNetwork)
                        {
                            string s = ua.Address.ToString();
                            if (!s.StartsWith("169.254.")) ips.Add(s);
                        }
                    }
                }
                return ips.Count > 0 ? string.Join(", ", ips.Take(3)) : "Нет подключения";
            }
            catch { return "Нет данных"; }
        }
    }
}
