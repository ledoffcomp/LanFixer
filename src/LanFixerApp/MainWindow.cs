using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Management;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Reflection;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Microsoft.Win32;

namespace LanFixerApp;

public class MainWindow : Window
{
	private const string IconMenu = "M3,6 H21 V8 H3 V6 Z M3,11 H21 V13 H3 V11 Z M3,16 H21 V18 H3 V16 Z";

	private const string IconHome = "M12,3 L3,10.5 V20 C3,20.6 3.4,21 4,21 H9 V14 H15 V21 H20 C20.6,21 21,20.6 21,20 V10.5 L12,3 Z";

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

	private static readonly System.Windows.Media.Color BgTop = System.Windows.Media.Color.FromRgb(24, 25, 36);

	private static readonly System.Windows.Media.Color BgBottom = System.Windows.Media.Color.FromRgb(16, 17, 25);

	private static readonly System.Windows.Media.Color SidebarBg = System.Windows.Media.Color.FromRgb(28, 30, 42);

	private static readonly System.Windows.Media.Color CardBg = System.Windows.Media.Color.FromRgb(32, 34, 46);

	private static readonly System.Windows.Media.Color CardInnerBg = System.Windows.Media.Color.FromRgb(38, 41, 56);

	private static readonly System.Windows.Media.Color CardBorder = System.Windows.Media.Color.FromArgb(56, byte.MaxValue, byte.MaxValue, byte.MaxValue);

	private static readonly System.Windows.Media.Color TextPrimary = System.Windows.Media.Color.FromRgb(246, 247, 251);

	private static readonly System.Windows.Media.Color TextSecondary = System.Windows.Media.Color.FromRgb(192, 198, 218);

	private static readonly System.Windows.Media.Color AccentViolet = System.Windows.Media.Color.FromRgb(118, 96, 245);

	private static readonly System.Windows.Media.Color AccentMagenta = System.Windows.Media.Color.FromRgb(198, 92, 168);

	private static readonly System.Windows.Media.Color AccentPeach = System.Windows.Media.Color.FromRgb(245, 162, 114);

	private static readonly System.Windows.Media.Color StatusOk = System.Windows.Media.Color.FromRgb(52, 211, 153);

	private static readonly System.Windows.Media.Color StatusWarn = System.Windows.Media.Color.FromRgb(251, 191, 36);

	private static readonly System.Windows.Media.Color StatusErr = System.Windows.Media.Color.FromRgb(248, 113, 113);

	private readonly string _previewPath;

	private readonly Dictionary<string, FrameworkElement> _views = new Dictionary<string, FrameworkElement>();

	private readonly Dictionary<string, Button> _navButtons = new Dictionary<string, Button>();

	private readonly List<TextBlock> _navLabels = new List<TextBlock>();

	private Border _sidebarBorder;

	private bool _sidebarExpanded;

	private string _activeSection = "home";

	private Button _btnFixAll;

	private TextBlock _fixAllTitle;

	private TextBlock _fixAllSub;

	private Ellipse _pulseRing;

	private Ellipse _orbitRing;

	private RotateTransform _orbitRotate;

	private ScaleTransform _pulseScale;

	private Canvas _gaugeCanvas;

	private TextBlock _gaugeMainText;

	private TextBlock _gaugeSubText;

	private TextBlock _gaugeTitleBadge;

	private Border _chipNetDot;

	private Border _chipPrintDot;

	private Border _chipSmbDot;

	private StackPanel _checksPanel;

	private TextBlock _spoolCountText;

	private Button _btnClearSpool;

	private TextBox _txtTarget;

	private TextBlock _pingStatusText;

	private Border _pingStatusDot;

	private TextBlock _footerStatusText;

	private Ellipse _footerStatusDot;

	private TextBox _logBox;

	private bool _isBusy;

	public MainWindow(string previewPath)
	{
		_previewPath = previewPath;
		Title = "LanFixer — Мастер локальной сети и принтеров";
		Width = 880.0;
		Height = 590.0;
		WindowStartupLocation = WindowStartupLocation.CenterScreen;
		WindowStyle = WindowStyle.None;
		AllowsTransparency = true;
		Background = System.Windows.Media.Brushes.Transparent;
		ResizeMode = ResizeMode.CanMinimize;
		FontFamily = new System.Windows.Media.FontFamily("Segoe UI");
		UseLayoutRounding = true;
		SnapsToDevicePixels = true;
		TextOptions.SetTextFormattingMode(this, TextFormattingMode.Display);
		TextOptions.SetTextRenderingMode(this, TextRenderingMode.ClearType);
		RenderOptions.SetBitmapScalingMode(this, BitmapScalingMode.HighQuality);
		try
		{
			string location = Assembly.GetExecutingAssembly().Location;
			if (File.Exists(location))
			{
				using Icon icon = System.Drawing.Icon.ExtractAssociatedIcon(location);
				if (icon != null)
				{
					Icon = Imaging.CreateBitmapSourceFromHIcon(icon.Handle, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
				}
			}
		}
		catch
		{
		}
		BuildUI();
		ApplyCustomScrollbarStyle();
		Loaded += OnWindowLoaded;
	}

	private void ApplyCustomScrollbarStyle()
	{
		Style value = (Style)XamlReader.Parse("\n<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'\n       xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'\n       TargetType='{x:Type ScrollBar}'>\n    <Setter Property='OverridesDefaultStyle' Value='True'/>\n    <Setter Property='Width' Value='6'/>\n    <Setter Property='MinWidth' Value='6'/>\n    <Setter Property='Template'>\n        <Setter.Value>\n            <ControlTemplate TargetType='{x:Type ScrollBar}'>\n                <Grid Background='Transparent'>\n                    <Track x:Name='PART_Track' IsDirectionReversed='True'>\n                        <Track.Thumb>\n                            <Thumb>\n                                <Thumb.Template>\n                                    <ControlTemplate TargetType='{x:Type Thumb}'>\n                                        <Border CornerRadius='3' Background='#45FFFFFF'/>\n                                    </ControlTemplate>\n                                </Thumb.Template>\n                            </Thumb>\n                        </Track.Thumb>\n                    </Track>\n                </Grid>\n            </ControlTemplate>\n        </Setter.Value>\n    </Setter>\n</Style>");
		Resources.Add(typeof(ScrollBar), value);
	}

	private void BuildUI()
	{
		Grid grid = new Grid();
		grid.Margin = new Thickness(18.0);
		grid.UseLayoutRounding = true;
		Grid grid2 = grid;
		Border border = new Border();
		border.CornerRadius = new CornerRadius(24.0);
		border.Background = new SolidColorBrush(System.Windows.Media.Color.FromRgb(14, 15, 22));
		border.IsHitTestVisible = false;
		border.Effect = new DropShadowEffect
		{
			Color = Colors.Black,
			BlurRadius = 24.0,
			ShadowDepth = 6.0,
			Opacity = 0.65
		};
		Border element = border;
		grid2.Children.Add(element);
		Border border2 = new Border();
		border2.CornerRadius = new CornerRadius(24.0);
		border2.BorderThickness = new Thickness(1.0);
		border2.BorderBrush = new LinearGradientBrush(System.Windows.Media.Color.FromArgb(90, byte.MaxValue, byte.MaxValue, byte.MaxValue), System.Windows.Media.Color.FromArgb(30, byte.MaxValue, byte.MaxValue, byte.MaxValue), new System.Windows.Point(0.0, 0.0), new System.Windows.Point(0.0, 1.0));
		border2.Background = new LinearGradientBrush(BgTop, BgBottom, new System.Windows.Point(0.0, 0.0), new System.Windows.Point(1.0, 1.0));
		Border border3 = border2;
		Grid grid3 = new Grid();
		Grid grid4 = new Grid();
		grid4.IsHitTestVisible = false;
		Grid grid5 = grid4;
		grid5.Children.Add(new Ellipse
		{
			Width = 380.0,
			Height = 300.0,
			HorizontalAlignment = HorizontalAlignment.Left,
			VerticalAlignment = VerticalAlignment.Top,
			Margin = new Thickness(-80.0, -90.0, 0.0, 0.0),
			Fill = new RadialGradientBrush(System.Windows.Media.Color.FromArgb(42, 124, 108, 240), System.Windows.Media.Color.FromArgb(0, 124, 108, 240))
		});
		grid5.Children.Add(new Ellipse
		{
			Width = 340.0,
			Height = 280.0,
			HorizontalAlignment = HorizontalAlignment.Right,
			VerticalAlignment = VerticalAlignment.Bottom,
			Margin = new Thickness(0.0, 0.0, -70.0, -80.0),
			Fill = new RadialGradientBrush(System.Windows.Media.Color.FromArgb(34, 244, 114, 182), System.Windows.Media.Color.FromArgb(0, 244, 114, 182))
		});
		Grid grid6 = new Grid();
		grid6.Margin = new Thickness(18.0, 16.0, 18.0, 16.0);
		Grid grid7 = grid6;
		grid7.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		grid7.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(1.0, GridUnitType.Star)
		});
		grid7.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		Grid grid8 = new Grid();
		grid8.Margin = new Thickness(0.0, 0.0, 0.0, 14.0);
		Grid grid9 = grid8;
		grid9.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid9.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid9.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid9.MouseLeftButtonDown += (object s, MouseButtonEventArgs e) =>
		{
			if (e.ButtonState == MouseButtonState.Pressed)
			{
				DragMove();
			}
		};
		Border border4 = new Border();
		border4.CornerRadius = new CornerRadius(17.0);
		border4.Background = new SolidColorBrush(CardBg);
		border4.BorderBrush = new SolidColorBrush(CardBorder);
		border4.BorderThickness = new Thickness(1.0);
		border4.Padding = new Thickness(12.0, 6.0, 14.0, 6.0);
		Border border5 = border4;
		StackPanel stackPanel = new StackPanel();
		stackPanel.Orientation = Orientation.Horizontal;
		stackPanel.VerticalAlignment = VerticalAlignment.Center;
		StackPanel stackPanel2 = stackPanel;
		stackPanel2.Children.Add(CreateVectorIcon("M12,2 C6.48,2 2,6.48 2,12 C2,17.52 6.48,22 12,22 C17.52,22 22,17.52 22,12 C22,6.48 17.52,2 12,2 Z M11,19.93 C7.05,19.44 4,16.08 4,12 C4,11.38 4.08,10.79 4.21,10.21 L9,15 V16 C9,17.1 9.9,18 11,18 V19.93 Z M17.9,17.39 C17.64,16.58 16.9,16 16,16 H15 V13 C15,12.45 14.55,12 14,12 H8 V10 H10 C10.55,10 11,9.55 11,9 V7 H13 C14.1,7 15,6.1 15,5 V4.59 C17.93,5.78 20,8.65 20,12 C20,14.08 19.2,15.97 17.9,17.39 Z", 16.0, AccentViolet, new Thickness(0.0, 0.0, 8.0, 0.0)));
		stackPanel2.Children.Add(new TextBlock
		{
			Text = "LanFixer",
			Foreground = new SolidColorBrush(TextPrimary),
			FontWeight = FontWeights.SemiBold,
			FontSize = 13.5,
			VerticalAlignment = VerticalAlignment.Center
		});
		stackPanel2.Children.Add(new Border
		{
			Width = 1.0,
			Height = 13.0,
			Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(60, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
			Margin = new Thickness(10.0, 0.0, 10.0, 0.0),
			VerticalAlignment = VerticalAlignment.Center
		});
		stackPanel2.Children.Add(new TextBlock
		{
			Text = $"{Environment.MachineName}  •  {GetLocalIpSummary()}",
			Foreground = new SolidColorBrush(TextSecondary),
			FontSize = 12.0,
			VerticalAlignment = VerticalAlignment.Center
		});
		border5.Child = stackPanel2;
		Grid.SetColumn(border5, 0);
		grid9.Children.Add(border5);
		StackPanel stackPanel3 = new StackPanel();
		stackPanel3.Orientation = Orientation.Horizontal;
		stackPanel3.VerticalAlignment = VerticalAlignment.Center;
		StackPanel stackPanel4 = stackPanel3;
		stackPanel4.Children.Add(CreateWindowBtn("—", isClose: false, () =>
		{
			WindowState = WindowState.Minimized;
		}));
		stackPanel4.Children.Add(CreateWindowBtn("✕", isClose: true, () =>
		{
			Close();
		}));
		Grid.SetColumn(stackPanel4, 2);
		grid9.Children.Add(stackPanel4);
		Grid.SetRow(grid9, 0);
		grid7.Children.Add(grid9);
		Grid grid10 = new Grid();
		grid10.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid10.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(16.0)
		});
		grid10.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		_sidebarBorder = BuildSidebarMenu();
		Grid.SetColumn(_sidebarBorder, 0);
		grid10.Children.Add(_sidebarBorder);
		Grid grid11 = new Grid();
		_views["home"] = BuildHomeView();
		_views["nodes"] = BuildNodesView();
		_views["spooler"] = BuildSpoolerView();
		_views["remote"] = BuildRemoteView();
		_views["log"] = BuildLogView();
		foreach (KeyValuePair<string, FrameworkElement> view in _views)
		{
			view.Value.Visibility = ((!(view.Key == "home")) ? Visibility.Collapsed : Visibility.Visible);
			grid11.Children.Add(view.Value);
		}
		Grid.SetColumn(grid11, 2);
		grid10.Children.Add(grid11);
		Grid.SetRow(grid10, 1);
		grid7.Children.Add(grid10);
		Border border6 = new Border();
		border6.CornerRadius = new CornerRadius(14.0);
		border6.Background = new SolidColorBrush(CardBg);
		border6.BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, byte.MaxValue, byte.MaxValue, byte.MaxValue));
		border6.BorderThickness = new Thickness(1.0);
		border6.Padding = new Thickness(14.0, 7.0, 14.0, 7.0);
		border6.Margin = new Thickness(0.0, 12.0, 0.0, 0.0);
		Border border7 = border6;
		Grid grid12 = new Grid();
		grid12.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid12.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		StackPanel stackPanel5 = new StackPanel();
		stackPanel5.Orientation = Orientation.Horizontal;
		stackPanel5.VerticalAlignment = VerticalAlignment.Center;
		StackPanel stackPanel6 = stackPanel5;
		_footerStatusDot = new Ellipse
		{
			Width = 8.0,
			Height = 8.0,
			Fill = new SolidColorBrush(StatusOk),
			Margin = new Thickness(0.0, 0.0, 10.0, 0.0),
			VerticalAlignment = VerticalAlignment.Center
		};
		_footerStatusText = new TextBlock
		{
			Text = "Готово к работе. Права администратора подтверждены.",
			Foreground = new SolidColorBrush(TextSecondary),
			FontSize = 12.0,
			VerticalAlignment = VerticalAlignment.Center,
			TextTrimming = TextTrimming.CharacterEllipsis
		};
		stackPanel6.Children.Add(_footerStatusDot);
		stackPanel6.Children.Add(_footerStatusText);
		Grid.SetColumn(stackPanel6, 0);
		grid12.Children.Add(stackPanel6);
		Button element2 = CreateSubtleActionBtn("Журнал", () =>
		{
			SwitchSection("log");
		});
		Grid.SetColumn(element2, 1);
		grid12.Children.Add(element2);
		border7.Child = grid12;
		Grid.SetRow(border7, 2);
		grid7.Children.Add(border7);
		grid3.Children.Add(grid5);
		grid3.Children.Add(grid7);
		border3.Child = grid3;
		grid2.Children.Add(border3);
		Content = grid2;
		SwitchSection("home");
	}

	private Border BuildSidebarMenu()
	{
		Border border = new Border();
		border.Width = 60.0;
		border.CornerRadius = new CornerRadius(20.0);
		border.Background = new SolidColorBrush(SidebarBg);
		border.BorderBrush = new LinearGradientBrush(System.Windows.Media.Color.FromArgb(72, byte.MaxValue, byte.MaxValue, byte.MaxValue), System.Windows.Media.Color.FromArgb(24, byte.MaxValue, byte.MaxValue, byte.MaxValue), new System.Windows.Point(0.0, 0.0), new System.Windows.Point(0.0, 1.0));
		border.BorderThickness = new Thickness(1.0);
		border.Padding = new Thickness(8.0, 12.0, 8.0, 12.0);
		border.VerticalAlignment = VerticalAlignment.Stretch;
		Border border2 = border;
		StackPanel stackPanel = new StackPanel();
		stackPanel.Orientation = Orientation.Vertical;
		StackPanel stackPanel2 = stackPanel;
		Button button = CreateSidebarItem("toggle", "M3,6 H21 V8 H3 V6 Z M3,11 H21 V13 H3 V11 Z M3,16 H21 V18 H3 V16 Z", "Меню", () =>
		{
			ToggleSidebar();
		}, registerNav: false);
		button.Margin = new Thickness(0.0, 0.0, 0.0, 12.0);
		stackPanel2.Children.Add(button);
		stackPanel2.Children.Add(new Border
		{
			Height = 1.0,
			Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(28, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
			Margin = new Thickness(6.0, 0.0, 6.0, 12.0)
		});
		stackPanel2.Children.Add(CreateSidebarItem("home", "M12,3 L3,10.5 V20 C3,20.6 3.4,21 4,21 H9 V14 H15 V21 H20 C20.6,21 21,20.6 21,20 V10.5 L12,3 Z", "Главная", () =>
		{
			SwitchSection("home");
		}, registerNav: true));
		stackPanel2.Children.Add(CreateSidebarItem("nodes", "M19.14,12.94 C19.18,12.64 19.2,12.33 19.2,12 C19.2,11.68 19.18,11.36 19.13,11.06 L21.16,9.48 C21.34,9.34 21.39,9.07 21.28,8.87 L19.36,5.55 C19.24,5.33 18.99,5.26 18.77,5.33 L16.38,6.29 C15.88,5.91 15.35,5.59 14.76,5.35 L14.4,2.81 C14.36,2.57 14.16,2.4 13.92,2.4 H10.08 C9.84,2.4 9.65,2.57 9.61,2.81 L9.25,5.35 C8.66,5.59 8.12,5.92 7.63,6.29 L5.24,5.33 C5.02,5.25 4.77,5.33 4.65,5.55 L2.74,8.87 C2.62,9.08 2.66,9.34 2.86,9.48 L4.89,11.06 C4.84,11.36 4.8,11.69 4.8,12 C4.8,12.31 4.82,12.64 4.87,12.94 L2.84,14.52 C2.66,14.66 2.61,14.93 2.72,15.13 L4.64,18.45 C4.76,18.67 5.01,18.74 5.23,18.67 L7.62,17.71 C8.12,18.09 8.65,18.41 9.24,18.65 L9.6,21.19 C9.65,21.43 9.84,21.6 10.08,21.6 H13.92 C14.16,21.6 14.36,21.43 14.39,21.19 L14.75,18.65 C15.34,18.41 15.88,18.09 16.37,17.71 L18.76,18.67 C18.98,18.75 19.23,18.67 19.35,18.45 L21.27,15.13 C21.39,14.91 21.34,14.66 21.15,14.52 L19.14,12.94 Z M12,15.6 C10.02,15.6 8.4,13.98 8.4,12 C8.4,10.02 10.02,8.4 12,8.4 C13.98,8.4 15.6,10.02 15.6,12 C15.6,13.98 13.98,15.6 12,15.6 Z", "Узлы и службы", () =>
		{
			SwitchSection("nodes");
		}, registerNav: true));
		stackPanel2.Children.Add(CreateSidebarItem("spooler", "M19,8 H5 C3.3,8 2,9.3 2,11 V17 H6 V21 H18 V17 H22 V11 C22,9.3 20.7,8 19,8 Z M16,19 H8 V14 H16 V19 Z M19,12 C18.4,12 18,11.6 18,11 C18,10.4 18.4,10 19,10 C19.6,10 20,10.4 20,11 C20,11.6 19.6,12 19,12 Z M18,3 H6 V7 H18 V3 Z", "Очередь печати", () =>
		{
			SwitchSection("spooler");
		}, registerNav: true));
		stackPanel2.Children.Add(CreateSidebarItem("remote", "M10,4 H4 C2.9,4 2,4.9 2,6 V18 C2,19.1 2.9,20 4,20 H20 C21.1,20 22,19.1 22,18 V8 C22,6.9 21.1,6 20,6 H12 L10,4 Z", "Удалённый ПК", () =>
		{
			SwitchSection("remote");
		}, registerNav: true));
		stackPanel2.Children.Add(CreateSidebarItem("log", "M14,2 H6 C4.9,2 4,2.9 4,4 V20 C4,21.1 4.9,22 6,22 H18 C19.1,22 20,21.1 20,20 V8 L14,2 Z M16,18 H8 V16 H16 V18 Z M16,14 H8 V12 H16 V14 Z M13,9 V3.5 L18.5,9 H13 Z", "Журнал", () =>
		{
			SwitchSection("log");
		}, registerNav: true));
		border2.Child = stackPanel2;
		return border2;
	}

	private Button CreateSidebarItem(string key, string iconData, string label, Action onClick, bool registerNav)
	{
		StackPanel stackPanel = new StackPanel();
		stackPanel.Orientation = Orientation.Horizontal;
		stackPanel.VerticalAlignment = VerticalAlignment.Center;
		StackPanel stackPanel2 = stackPanel;
		Grid grid = new Grid();
		grid.Width = 28.0;
		grid.Height = 28.0;
		grid.Margin = new Thickness(7.0, 0.0, 0.0, 0.0);
		Grid grid2 = grid;
		grid2.Children.Add(CreateVectorIcon(iconData, 17.0, TextPrimary, new Thickness(0.0)));
		stackPanel2.Children.Add(grid2);
		TextBlock textBlock = new TextBlock();
		textBlock.Text = label;
		textBlock.Foreground = new SolidColorBrush(TextPrimary);
		textBlock.FontSize = 13.0;
		textBlock.FontWeight = FontWeights.Medium;
		textBlock.Margin = new Thickness(10.0, 0.0, 6.0, 0.0);
		textBlock.VerticalAlignment = VerticalAlignment.Center;
		textBlock.Visibility = Visibility.Collapsed;
		TextBlock textBlock2 = textBlock;
		_navLabels.Add(textBlock2);
		stackPanel2.Children.Add(textBlock2);
		Button button = new Button();
		button.Content = stackPanel2;
		button.Height = 42.0;
		button.Margin = new Thickness(0.0, 0.0, 0.0, 6.0);
		button.Cursor = Cursors.Hand;
		button.ToolTip = label;
		button.HorizontalContentAlignment = HorizontalAlignment.Left;
		Button button2 = button;
		ApplySidebarBtnTemplate(button2, active: false);
		button2.Click += (object s, RoutedEventArgs e) =>
		{
			onClick();
		};
		if (registerNav)
		{
			_navButtons[key] = button2;
		}
		return button2;
	}

	private void ApplySidebarBtnTemplate(Button btn, bool active)
	{
		ControlTemplate controlTemplate = new ControlTemplate(typeof(Button));
		FrameworkElementFactory frameworkElementFactory = new FrameworkElementFactory(typeof(Border));
		frameworkElementFactory.Name = "bd";
		frameworkElementFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(12.0));
		frameworkElementFactory.SetValue(Border.BackgroundProperty, active ? new SolidColorBrush(System.Windows.Media.Color.FromArgb(65, 118, 96, 245)) : System.Windows.Media.Brushes.Transparent);
		frameworkElementFactory.SetValue(Border.BorderBrushProperty, active ? new SolidColorBrush(System.Windows.Media.Color.FromArgb(120, 156, 138, byte.MaxValue)) : System.Windows.Media.Brushes.Transparent);
		frameworkElementFactory.SetValue(Border.BorderThicknessProperty, new Thickness(1.0));
		FrameworkElementFactory frameworkElementFactory2 = new FrameworkElementFactory(typeof(ContentPresenter));
		frameworkElementFactory2.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Left);
		frameworkElementFactory2.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
		frameworkElementFactory.AppendChild(frameworkElementFactory2);
		controlTemplate.VisualTree = frameworkElementFactory;
		if (!active)
		{
			Trigger trigger = new Trigger();
			trigger.Property = UIElement.IsMouseOverProperty;
			trigger.Value = true;
			Trigger trigger2 = trigger;
			trigger2.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush(System.Windows.Media.Color.FromArgb(26, byte.MaxValue, byte.MaxValue, byte.MaxValue)), "bd"));
			controlTemplate.Triggers.Add(trigger2);
		}
		btn.Template = controlTemplate;
	}

	private void ToggleSidebar()
	{
		_sidebarExpanded = !_sidebarExpanded;
		foreach (TextBlock navLabel in _navLabels)
		{
			navLabel.Visibility = ((!_sidebarExpanded) ? Visibility.Collapsed : Visibility.Visible);
		}
		DoubleAnimation doubleAnimation = new DoubleAnimation();
		doubleAnimation.To = (_sidebarExpanded ? 196 : 60);
		doubleAnimation.Duration = TimeSpan.FromMilliseconds(220.0);
		doubleAnimation.EasingFunction = new CubicEase
		{
			EasingMode = EasingMode.EaseOut
		};
		DoubleAnimation animation = doubleAnimation;
		_sidebarBorder.BeginAnimation(FrameworkElement.WidthProperty, animation);
	}

	private void SwitchSection(string key)
	{
		_activeSection = key;
		foreach (KeyValuePair<string, FrameworkElement> view in _views)
		{
			view.Value.Visibility = ((!(view.Key == key)) ? Visibility.Collapsed : Visibility.Visible);
		}
		foreach (KeyValuePair<string, Button> navButton in _navButtons)
		{
			ApplySidebarBtnTemplate(navButton.Value, navButton.Key == key);
		}
	}

	private Border BuildHomeView()
	{
		Border border = new Border();
		Grid grid = new Grid();
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(22.0)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.12, GridUnitType.Star)
		});
		Border border2 = CreateGlassCard(new Thickness(18.0));
		Grid grid2 = new Grid();
		grid2.HorizontalAlignment = HorizontalAlignment.Center;
		grid2.VerticalAlignment = VerticalAlignment.Center;
		Grid grid3 = grid2;
		_pulseScale = new ScaleTransform(1.0, 1.0);
		_pulseRing = new Ellipse
		{
			Width = 228.0,
			Height = 228.0,
			StrokeThickness = 2.0,
			Stroke = new LinearGradientBrush(System.Windows.Media.Color.FromArgb(165, 138, 118, byte.MaxValue), System.Windows.Media.Color.FromArgb(145, 224, 112, 184), new System.Windows.Point(0.0, 0.0), new System.Windows.Point(1.0, 1.0)),
			RenderTransformOrigin = new System.Windows.Point(0.5, 0.5),
			RenderTransform = _pulseScale,
			IsHitTestVisible = false
		};
		grid3.Children.Add(_pulseRing);
		_orbitRotate = new RotateTransform(0.0);
		_orbitRing = new Ellipse
		{
			Width = 252.0,
			Height = 252.0,
			StrokeThickness = 1.5,
			StrokeDashArray = new DoubleCollection { 16.0, 10.0 },
			Stroke = new SolidColorBrush(System.Windows.Media.Color.FromArgb(95, 180, 158, byte.MaxValue)),
			RenderTransformOrigin = new System.Windows.Point(0.5, 0.5),
			RenderTransform = _orbitRotate,
			IsHitTestVisible = false
		};
		grid3.Children.Add(_orbitRing);
		Ellipse ellipse = new Ellipse();
		ellipse.Width = 210.0;
		ellipse.Height = 210.0;
		ellipse.Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(94, 76, 224));
		ellipse.IsHitTestVisible = false;
		ellipse.Effect = new DropShadowEffect
		{
			Color = System.Windows.Media.Color.FromRgb(138, 92, 246),
			BlurRadius = 32.0,
			ShadowDepth = 0.0,
			Opacity = 0.55
		};
		Ellipse element = ellipse;
		grid3.Children.Add(element);
		LinearGradientBrush linearGradientBrush = new LinearGradientBrush();
		linearGradientBrush.StartPoint = new System.Windows.Point(0.0, 0.0);
		linearGradientBrush.EndPoint = new System.Windows.Point(1.0, 1.0);
		linearGradientBrush.GradientStops = new GradientStopCollection
		{
			new GradientStop(System.Windows.Media.Color.FromRgb(94, 76, 224), 0.0),
			new GradientStop(System.Windows.Media.Color.FromRgb(154, 82, 206), 0.55),
			new GradientStop(System.Windows.Media.Color.FromRgb(204, 88, 152), 1.0)
		};
		LinearGradientBrush value = linearGradientBrush;
		ScaleTransform btnScale = new ScaleTransform(1.0, 1.0);
		_btnFixAll = new Button
		{
			Width = 212.0,
			Height = 212.0,
			Cursor = Cursors.Hand,
			RenderTransformOrigin = new System.Windows.Point(0.5, 0.5),
			RenderTransform = btnScale,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center
		};
		ControlTemplate controlTemplate = new ControlTemplate(typeof(Button));
		FrameworkElementFactory frameworkElementFactory = new FrameworkElementFactory(typeof(Border));
		frameworkElementFactory.Name = "bd";
		frameworkElementFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(106.0));
		frameworkElementFactory.SetValue(Border.BackgroundProperty, value);
		frameworkElementFactory.SetValue(Border.BorderBrushProperty, new LinearGradientBrush(System.Windows.Media.Color.FromArgb(170, byte.MaxValue, byte.MaxValue, byte.MaxValue), System.Windows.Media.Color.FromArgb(55, byte.MaxValue, byte.MaxValue, byte.MaxValue), new System.Windows.Point(0.0, 0.0), new System.Windows.Point(0.0, 1.0)));
		frameworkElementFactory.SetValue(Border.BorderThicknessProperty, new Thickness(1.5));
		FrameworkElementFactory frameworkElementFactory2 = new FrameworkElementFactory(typeof(ContentPresenter));
		frameworkElementFactory2.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
		frameworkElementFactory2.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
		frameworkElementFactory.AppendChild(frameworkElementFactory2);
		controlTemplate.VisualTree = frameworkElementFactory;
		Trigger trigger = new Trigger();
		trigger.Property = UIElement.IsEnabledProperty;
		trigger.Value = false;
		Trigger trigger2 = trigger;
		trigger2.Setters.Add(new Setter(UIElement.OpacityProperty, 0.72, "bd"));
		controlTemplate.Triggers.Add(trigger2);
		_btnFixAll.Template = controlTemplate;
		StackPanel stackPanel = new StackPanel();
		stackPanel.HorizontalAlignment = HorizontalAlignment.Center;
		stackPanel.VerticalAlignment = VerticalAlignment.Center;
		StackPanel stackPanel2 = stackPanel;
		Border border3 = new Border();
		border3.Width = 58.0;
		border3.Height = 58.0;
		border3.CornerRadius = new CornerRadius(29.0);
		border3.Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(46, byte.MaxValue, byte.MaxValue, byte.MaxValue));
		border3.BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(80, byte.MaxValue, byte.MaxValue, byte.MaxValue));
		border3.BorderThickness = new Thickness(1.0);
		border3.HorizontalAlignment = HorizontalAlignment.Center;
		border3.Margin = new Thickness(0.0, 0.0, 0.0, 12.0);
		border3.Child = CreateVectorIcon("M12,2 L4,5.5 V11.5 C4,16.8 7.4,21.6 12,23 C16.6,21.6 20,16.8 20,11.5 V5.5 L12,2 Z M10.6,15.6 L7.3,12.3 L8.7,10.9 L10.6,12.8 L15.3,8.1 L16.7,9.5 L10.6,15.6 Z", 28.0, Colors.White, new Thickness(0.0));
		Border element2 = border3;
		_fixAllTitle = new TextBlock
		{
			Text = "Починить сеть",
			Foreground = System.Windows.Media.Brushes.White,
			FontSize = 18.5,
			FontWeight = FontWeights.SemiBold,
			HorizontalAlignment = HorizontalAlignment.Center
		};
		_fixAllSub = new TextBlock
		{
			Text = "Полная диагностика и ремонт",
			Foreground = new SolidColorBrush(System.Windows.Media.Color.FromArgb(230, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
			FontSize = 11.5,
			Margin = new Thickness(0.0, 4.0, 0.0, 0.0),
			HorizontalAlignment = HorizontalAlignment.Center
		};
		stackPanel2.Children.Add(element2);
		stackPanel2.Children.Add(_fixAllTitle);
		stackPanel2.Children.Add(_fixAllSub);
		_btnFixAll.Content = stackPanel2;
		_btnFixAll.MouseEnter += (object s, MouseEventArgs e) =>
		{
			AnimateScale(btnScale, 1.035, 160);
		};
		_btnFixAll.MouseLeave += (object s, MouseEventArgs e) =>
		{
			AnimateScale(btnScale, 1.0, 180);
		};
		_btnFixAll.PreviewMouseLeftButtonDown += (object s, MouseButtonEventArgs e) =>
		{
			AnimateScale(btnScale, 0.97, 80);
		};
		_btnFixAll.PreviewMouseLeftButtonUp += (object s, MouseButtonEventArgs e) =>
		{
			AnimateScale(btnScale, 1.035, 120);
		};
		_btnFixAll.Click += async (object s, RoutedEventArgs e) =>
		{
			await RunFullRepairAsync();
		};
		grid3.Children.Add(_btnFixAll);
		border2.Child = grid3;
		StartButtonIdleAnimations();
		Grid.SetColumn(border2, 0);
		grid.Children.Add(border2);
		Border border4 = CreateGlassCard(new Thickness(20.0, 18.0, 20.0, 18.0));
		Grid grid4 = new Grid();
		grid4.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		grid4.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(1.0, GridUnitType.Star)
		});
		grid4.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		Grid grid5 = new Grid();
		grid5.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid5.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid5.Children.Add(new TextBlock
		{
			Text = "Здоровье сети",
			Foreground = new SolidColorBrush(TextPrimary),
			FontSize = 16.5,
			FontWeight = FontWeights.SemiBold,
			VerticalAlignment = VerticalAlignment.Center
		});
		Border border5 = new Border();
		border5.CornerRadius = new CornerRadius(10.0);
		border5.Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(30, 52, 211, 153));
		border5.BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(65, 52, 211, 153));
		border5.BorderThickness = new Thickness(1.0);
		border5.Padding = new Thickness(10.0, 4.0, 10.0, 4.0);
		Border border6 = border5;
		_gaugeTitleBadge = new TextBlock
		{
			Text = "Проверка...",
			Foreground = new SolidColorBrush(StatusOk),
			FontSize = 11.5,
			FontWeight = FontWeights.SemiBold
		};
		border6.Child = _gaugeTitleBadge;
		Grid.SetColumn(border6, 1);
		grid5.Children.Add(border6);
		Grid.SetRow(grid5, 0);
		grid4.Children.Add(grid5);
		Grid grid6 = new Grid();
		grid6.HorizontalAlignment = HorizontalAlignment.Center;
		grid6.VerticalAlignment = VerticalAlignment.Center;
		Grid grid7 = grid6;
		_gaugeCanvas = new Canvas
		{
			Width = 256.0,
			Height = 216.0
		};
		grid7.Children.Add(_gaugeCanvas);
		StackPanel stackPanel3 = new StackPanel();
		stackPanel3.VerticalAlignment = VerticalAlignment.Center;
		stackPanel3.HorizontalAlignment = HorizontalAlignment.Center;
		stackPanel3.Margin = new Thickness(0.0, 10.0, 0.0, 0.0);
		StackPanel stackPanel4 = stackPanel3;
		_gaugeMainText = new TextBlock
		{
			Text = "—",
			Foreground = new SolidColorBrush(TextPrimary),
			FontSize = 40.0,
			FontWeight = FontWeights.SemiBold,
			HorizontalAlignment = HorizontalAlignment.Center
		};
		Typography.SetNumeralAlignment(_gaugeMainText, FontNumeralAlignment.Tabular);
		_gaugeSubText = new TextBlock
		{
			Text = "Сканирование системы",
			Foreground = new SolidColorBrush(TextSecondary),
			FontSize = 12.0,
			HorizontalAlignment = HorizontalAlignment.Center,
			Margin = new Thickness(0.0, 2.0, 0.0, 0.0)
		};
		stackPanel4.Children.Add(_gaugeMainText);
		stackPanel4.Children.Add(_gaugeSubText);
		grid7.Children.Add(stackPanel4);
		Grid.SetRow(grid7, 1);
		grid4.Children.Add(grid7);
		Grid grid8 = new Grid();
		grid8.Margin = new Thickness(0.0, 8.0, 0.0, 0.0);
		Grid grid9 = grid8;
		grid9.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid9.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(8.0)
		});
		grid9.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid9.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(8.0)
		});
		grid9.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		Button element3 = CreateCategoryChip("Сеть", out _chipNetDot, () =>
		{
			SwitchSection("nodes");
		});
		Grid.SetColumn(element3, 0);
		grid9.Children.Add(element3);
		Button element4 = CreateCategoryChip("Печать", out _chipPrintDot, () =>
		{
			SwitchSection("nodes");
		});
		Grid.SetColumn(element4, 2);
		grid9.Children.Add(element4);
		Button element5 = CreateCategoryChip("SMB", out _chipSmbDot, () =>
		{
			SwitchSection("nodes");
		});
		Grid.SetColumn(element5, 4);
		grid9.Children.Add(element5);
		Grid.SetRow(grid9, 2);
		grid4.Children.Add(grid9);
		border4.Child = grid4;
		Grid.SetColumn(border4, 2);
		grid.Children.Add(border4);
		border.Child = grid;
		return border;
	}

	private void StartButtonIdleAnimations()
	{
		DoubleAnimation doubleAnimation = new DoubleAnimation(0.96, 1.18, TimeSpan.FromSeconds(2.3));
		doubleAnimation.RepeatBehavior = RepeatBehavior.Forever;
		doubleAnimation.EasingFunction = new QuadraticEase
		{
			EasingMode = EasingMode.EaseOut
		};
		DoubleAnimation animation = doubleAnimation;
		DoubleAnimation doubleAnimation2 = new DoubleAnimation(0.96, 1.18, TimeSpan.FromSeconds(2.3));
		doubleAnimation2.RepeatBehavior = RepeatBehavior.Forever;
		doubleAnimation2.EasingFunction = new QuadraticEase
		{
			EasingMode = EasingMode.EaseOut
		};
		DoubleAnimation animation2 = doubleAnimation2;
		DoubleAnimation doubleAnimation3 = new DoubleAnimation(0.65, 0.0, TimeSpan.FromSeconds(2.3));
		doubleAnimation3.RepeatBehavior = RepeatBehavior.Forever;
		doubleAnimation3.EasingFunction = new QuadraticEase
		{
			EasingMode = EasingMode.EaseOut
		};
		DoubleAnimation animation3 = doubleAnimation3;
		_pulseScale.BeginAnimation(ScaleTransform.ScaleXProperty, animation);
		_pulseScale.BeginAnimation(ScaleTransform.ScaleYProperty, animation2);
		_pulseRing.BeginAnimation(UIElement.OpacityProperty, animation3);
		DoubleAnimation doubleAnimation4 = new DoubleAnimation(0.0, 360.0, TimeSpan.FromSeconds(16.0));
		doubleAnimation4.RepeatBehavior = RepeatBehavior.Forever;
		DoubleAnimation animation4 = doubleAnimation4;
		_orbitRotate.BeginAnimation(RotateTransform.AngleProperty, animation4);
	}

	private static void AnimateScale(ScaleTransform st, double to, int ms)
	{
		TimeSpan timeSpan = TimeSpan.FromMilliseconds(ms);
		CubicEase cubicEase = new CubicEase();
		cubicEase.EasingMode = EasingMode.EaseOut;
		CubicEase easingFunction = cubicEase;
		st.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(to, timeSpan)
		{
			EasingFunction = easingFunction
		});
		st.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(to, timeSpan)
		{
			EasingFunction = easingFunction
		});
	}

	private Border BuildNodesView()
	{
		Border border = CreateGlassCard(new Thickness(18.0, 16.0, 18.0, 14.0));
		Grid grid = new Grid();
		grid.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		grid.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(1.0, GridUnitType.Star)
		});
		Grid grid2 = new Grid();
		grid2.Margin = new Thickness(0.0, 0.0, 0.0, 12.0);
		Grid grid3 = grid2;
		grid3.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid3.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid3.Children.Add(new TextBlock
		{
			Text = "Состояние узлов сети и печати",
			Foreground = new SolidColorBrush(TextPrimary),
			FontSize = 16.0,
			FontWeight = FontWeights.SemiBold,
			VerticalAlignment = VerticalAlignment.Center
		});
		Button element = CreateSubtleActionBtn("Обновить", async () =>
		{
			await RunScanAsync();
		});
		Grid.SetColumn(element, 1);
		grid3.Children.Add(element);
		Grid.SetRow(grid3, 0);
		grid.Children.Add(grid3);
		ScrollViewer scrollViewer = new ScrollViewer();
		scrollViewer.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
		scrollViewer.HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
		ScrollViewer scrollViewer2 = scrollViewer;
		_checksPanel = new StackPanel();
		scrollViewer2.Content = _checksPanel;
		Grid.SetRow(scrollViewer2, 1);
		grid.Children.Add(scrollViewer2);
		border.Child = grid;
		return border;
	}

	private Border BuildSpoolerView()
	{
		Border border = CreateGlassCard(new Thickness(24.0, 22.0, 24.0, 22.0));
		StackPanel stackPanel = new StackPanel();
		stackPanel.VerticalAlignment = VerticalAlignment.Center;
		stackPanel.HorizontalAlignment = HorizontalAlignment.Center;
		stackPanel.MaxWidth = 440.0;
		StackPanel stackPanel2 = stackPanel;
		Border border2 = new Border();
		border2.Width = 64.0;
		border2.Height = 64.0;
		border2.CornerRadius = new CornerRadius(32.0);
		border2.Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(35, 245, 162, 114));
		border2.BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(80, 245, 162, 114));
		border2.BorderThickness = new Thickness(1.0);
		border2.HorizontalAlignment = HorizontalAlignment.Center;
		border2.Margin = new Thickness(0.0, 0.0, 0.0, 16.0);
		border2.Child = CreateVectorIcon("M19,8 H5 C3.3,8 2,9.3 2,11 V17 H6 V21 H18 V17 H22 V11 C22,9.3 20.7,8 19,8 Z M16,19 H8 V14 H16 V19 Z M19,12 C18.4,12 18,11.6 18,11 C18,10.4 18.4,10 19,10 C19.6,10 20,10.4 20,11 C20,11.6 19.6,12 19,12 Z M18,3 H6 V7 H18 V3 Z", 28.0, AccentPeach, new Thickness(0.0));
		Border element = border2;
		stackPanel2.Children.Add(element);
		stackPanel2.Children.Add(new TextBlock
		{
			Text = "Очередь заданий печати (Spooler)",
			Foreground = new SolidColorBrush(TextPrimary),
			FontSize = 18.0,
			FontWeight = FontWeights.SemiBold,
			HorizontalAlignment = HorizontalAlignment.Center
		});
		_spoolCountText = new TextBlock
		{
			Text = "Очередь свободна (0 заданий)",
			Foreground = new SolidColorBrush(TextSecondary),
			FontSize = 13.5,
			Margin = new Thickness(0.0, 8.0, 0.0, 18.0),
			HorizontalAlignment = HorizontalAlignment.Center,
			TextAlignment = TextAlignment.Center
		};
		stackPanel2.Children.Add(_spoolCountText);
		stackPanel2.Children.Add(new TextBlock
		{
			Text = "Останавливает службу диспетчера печати, удаляет зависшие документы из System32\\spool\\PRINTERS и запускает службу заново.",
			Foreground = new SolidColorBrush(System.Windows.Media.Color.FromArgb(180, 192, 198, 218)),
			FontSize = 12.0,
			TextWrapping = TextWrapping.Wrap,
			TextAlignment = TextAlignment.Center,
			Margin = new Thickness(0.0, 0.0, 0.0, 22.0)
		});
		_btnClearSpool = CreateGlassButton("Очистить зависшую очередь печати", "M17.65,6.35 C16.2,4.9 14.21,4 12,4 C7.58,4 4.01,7.58 4.01,12 C4.01,16.42 7.58,20 12,20 C15.73,20 18.84,17.45 19.73,14 H17.65 C16.83,16.33 14.61,18 12,18 C8.69,18 6,15.31 6,12 C6,8.69 8.69,6 12,6 C13.66,6 15.14,6.69 16.22,7.78 L13,11 H20 V4 L17.65,6.35 Z", async () =>
		{
			await RunClearSpoolerAsync();
		}, emphasized: true);
		_btnClearSpool.Width = 280.0;
		_btnClearSpool.Height = 42.0;
		stackPanel2.Children.Add(_btnClearSpool);
		border.Child = stackPanel2;
		return border;
	}

	private Border BuildRemoteView()
	{
		Border border = CreateGlassCard(new Thickness(24.0, 22.0, 24.0, 22.0));
		StackPanel stackPanel = new StackPanel();
		stackPanel.VerticalAlignment = VerticalAlignment.Center;
		stackPanel.MaxWidth = 520.0;
		stackPanel.Width = 500.0;
		StackPanel stackPanel2 = stackPanel;
		Grid grid = new Grid();
		grid.Margin = new Thickness(0.0, 0.0, 0.0, 14.0);
		Grid grid2 = grid;
		grid2.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid2.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid2.Children.Add(new TextBlock
		{
			Text = "Удалённый ПК и сетевые принтеры",
			Foreground = new SolidColorBrush(TextPrimary),
			FontSize = 17.0,
			FontWeight = FontWeights.SemiBold,
			VerticalAlignment = VerticalAlignment.Center
		});
		StackPanel stackPanel3 = new StackPanel();
		stackPanel3.Orientation = Orientation.Horizontal;
		stackPanel3.VerticalAlignment = VerticalAlignment.Center;
		StackPanel stackPanel4 = stackPanel3;
		_pingStatusDot = new Border
		{
			Width = 8.0,
			Height = 8.0,
			CornerRadius = new CornerRadius(4.0),
			Background = new SolidColorBrush(TextSecondary),
			Margin = new Thickness(0.0, 0.0, 7.0, 0.0),
			VerticalAlignment = VerticalAlignment.Center
		};
		_pingStatusText = new TextBlock
		{
			Text = "Не проверен",
			Foreground = new SolidColorBrush(TextSecondary),
			FontSize = 12.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		stackPanel4.Children.Add(_pingStatusDot);
		stackPanel4.Children.Add(_pingStatusText);
		Grid.SetColumn(stackPanel4, 1);
		grid2.Children.Add(stackPanel4);
		stackPanel2.Children.Add(grid2);
		Border inputWrap = new Border
		{
			CornerRadius = new CornerRadius(12.0),
			Background = new SolidColorBrush(System.Windows.Media.Color.FromRgb(22, 24, 33)),
			BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(62, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
			BorderThickness = new Thickness(1.0),
			Padding = new Thickness(12.0, 10.0, 12.0, 10.0),
			Margin = new Thickness(0.0, 0.0, 0.0, 6.0)
		};
		Grid grid3 = new Grid();
		grid3.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid3.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		Viewbox element = CreateVectorIcon("M12,2 C6.48,2 2,6.48 2,12 C2,17.52 6.48,22 12,22 C17.52,22 22,17.52 22,12 C22,6.48 17.52,2 12,2 Z M12,20 C7.58,20 4,16.42 4,12 C4,7.58 7.58,4 12,4 C16.42,4 20,7.58 20,12 C20,16.42 16.42,20 12,20 Z M12,7 C9.24,7 7,9.24 7,12 C7,14.76 9.24,17 12,17 C14.76,17 17,14.76 17,12 C17,9.24 14.76,7 12,7 Z M12,14 C10.9,14 10,13.1 10,12 C10,10.9 10.9,10 12,10 C13.1,10 14,10.9 14,12 C14,13.1 13.1,14 12,14 Z", 15.0, TextSecondary, new Thickness(0.0, 0.0, 10.0, 0.0));
		Grid.SetColumn(element, 0);
		grid3.Children.Add(element);
		_txtTarget = new TextBox
		{
			Text = "WIN-1SCPCE344K0",
			Background = System.Windows.Media.Brushes.Transparent,
			BorderThickness = new Thickness(0.0),
			Foreground = new SolidColorBrush(TextPrimary),
			CaretBrush = new SolidColorBrush(AccentViolet),
			SelectionBrush = new SolidColorBrush(AccentViolet),
			FontSize = 14.0,
			FontFamily = new System.Windows.Media.FontFamily("Consolas"),
			VerticalContentAlignment = VerticalAlignment.Center
		};
		_txtTarget.GotFocus += (object s, RoutedEventArgs e) =>
		{
			inputWrap.BorderBrush = new SolidColorBrush(AccentViolet);
		};
		_txtTarget.LostFocus += (object s, RoutedEventArgs e) =>
		{
			inputWrap.BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(62, byte.MaxValue, byte.MaxValue, byte.MaxValue));
		};
		Grid.SetColumn(_txtTarget, 1);
		grid3.Children.Add(_txtTarget);
		inputWrap.Child = grid3;
		stackPanel2.Children.Add(inputWrap);
		stackPanel2.Children.Add(new TextBlock
		{
			Text = "Введите сетевое имя компьютера (без \\\\) или его IPv4-адрес",
			Foreground = new SolidColorBrush(System.Windows.Media.Color.FromArgb(170, 192, 198, 218)),
			FontSize = 11.5,
			Margin = new Thickness(2.0, 0.0, 0.0, 18.0)
		});
		Grid grid4 = new Grid();
		grid4.Margin = new Thickness(0.0, 0.0, 0.0, 10.0);
		Grid grid5 = grid4;
		grid5.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid5.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(10.0)
		});
		grid5.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		Button button = CreateGlassButton("Проверить связь", "M12,2 C6.48,2 2,6.48 2,12 C2,17.52 6.48,22 12,22 C17.52,22 22,17.52 22,12 C22,6.48 17.52,2 12,2 Z M12,20 C7.58,20 4,16.42 4,12 C4,7.58 7.58,4 12,4 C16.42,4 20,7.58 20,12 C20,16.42 16.42,20 12,20 Z M12,7 C9.24,7 7,9.24 7,12 C7,14.76 9.24,17 12,17 C14.76,17 17,14.76 17,12 C17,9.24 14.76,7 12,7 Z M12,14 C10.9,14 10,13.1 10,12 C10,10.9 10.9,10 12,10 C13.1,10 14,10.9 14,12 C14,13.1 13.1,14 12,14 Z", async () =>
		{
			await RunPingAsync();
		}, emphasized: false);
		button.Height = 40.0;
		Grid.SetColumn(button, 0);
		grid5.Children.Add(button);
		Button button2 = CreateGlassButton("Доступ без пароля", "M18,8 H17 V6 C17,3.24 14.76,1 12,1 C9.72,1 7.8,2.52 7.21,4.61 L9.14,5.16 C9.5,3.92 10.64,3 12,3 C13.65,3 15,4.35 15,6 V8 H6 C4.9,8 4,8.9 4,10 V20 C4,21.1 4.9,22 6,22 H18 C19.1,22 20,21.1 20,20 V10 C20,8.9 19.1,8 18,8 Z M12,17 C10.9,17 10,16.1 10,15 C10,13.9 10.9,13 12,13 C13.1,13 14,13.9 14,15 C14,16.1 13.1,17 12,17 Z", () =>
		{
			SaveGuestCredentials();
		}, emphasized: false);
		button2.Height = 40.0;
		Grid.SetColumn(button2, 2);
		grid5.Children.Add(button2);
		stackPanel2.Children.Add(grid5);
		Button button3 = CreateGlassButton("Открыть ПК в Проводнике", "M10,4 H4 C2.9,4 2,4.9 2,6 V18 C2,19.1 2.9,20 4,20 H20 C21.1,20 22,19.1 22,18 V8 C22,6.9 21.1,6 20,6 H12 L10,4 Z", () =>
		{
			OpenTargetInExplorer();
		}, emphasized: true);
		button3.Height = 42.0;
		stackPanel2.Children.Add(button3);
		border.Child = stackPanel2;
		return border;
	}

	private Border BuildLogView()
	{
		Border border = CreateGlassCard(new Thickness(20.0, 18.0, 20.0, 18.0));
		Grid grid = new Grid();
		grid.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		grid.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(1.0, GridUnitType.Star)
		});
		Grid grid2 = new Grid();
		grid2.Margin = new Thickness(0.0, 0.0, 0.0, 12.0);
		Grid grid3 = grid2;
		grid3.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid3.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid3.Children.Add(new TextBlock
		{
			Text = "Журнал диагностики и операций",
			Foreground = new SolidColorBrush(TextPrimary),
			FontSize = 16.0,
			FontWeight = FontWeights.SemiBold,
			VerticalAlignment = VerticalAlignment.Center
		});
		StackPanel stackPanel = new StackPanel();
		stackPanel.Orientation = Orientation.Horizontal;
		StackPanel stackPanel2 = stackPanel;
		stackPanel2.Children.Add(CreateSubtleActionBtn("Копировать журнал", () =>
		{
			try
			{
				Clipboard.SetText(_logBox.Text);
				SetFooterStatus("Журнал скопирован в буфер обмена.", StatusOk);
			}
			catch
			{
			}
		}));
		stackPanel2.Children.Add(new Border
		{
			Width = 8.0
		});
		stackPanel2.Children.Add(CreateSubtleActionBtn("На главную", () =>
		{
			SwitchSection("home");
		}));
		Grid.SetColumn(stackPanel2, 1);
		grid3.Children.Add(stackPanel2);
		Grid.SetRow(grid3, 0);
		grid.Children.Add(grid3);
		Border border2 = new Border();
		border2.CornerRadius = new CornerRadius(14.0);
		border2.Background = new SolidColorBrush(System.Windows.Media.Color.FromRgb(16, 17, 24));
		border2.BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, byte.MaxValue, byte.MaxValue, byte.MaxValue));
		border2.BorderThickness = new Thickness(1.0);
		border2.Padding = new Thickness(14.0);
		Border border3 = border2;
		_logBox = new TextBox
		{
			IsReadOnly = true,
			AcceptsReturn = true,
			TextWrapping = TextWrapping.Wrap,
			VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
			Background = System.Windows.Media.Brushes.Transparent,
			BorderThickness = new Thickness(0.0),
			Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(218, 224, 240)),
			SelectionBrush = new SolidColorBrush(AccentViolet),
			FontFamily = new System.Windows.Media.FontFamily("Consolas"),
			FontSize = 12.5
		};
		border3.Child = _logBox;
		Grid.SetRow(border3, 1);
		grid.Children.Add(border3);
		border.Child = grid;
		return border;
	}

	private Border CreateGlassCard(Thickness padding)
	{
		Border border = new Border();
		border.CornerRadius = new CornerRadius(20.0);
		border.Background = new SolidColorBrush(CardBg);
		border.BorderBrush = new LinearGradientBrush(System.Windows.Media.Color.FromArgb(72, byte.MaxValue, byte.MaxValue, byte.MaxValue), System.Windows.Media.Color.FromArgb(24, byte.MaxValue, byte.MaxValue, byte.MaxValue), new System.Windows.Point(0.0, 0.0), new System.Windows.Point(0.0, 1.0));
		border.BorderThickness = new Thickness(1.0);
		border.Padding = padding;
		return border;
	}

	private Button CreateCategoryChip(string label, out Border dotRef, Action onClick)
	{
		StackPanel stackPanel = new StackPanel();
		stackPanel.Orientation = Orientation.Horizontal;
		stackPanel.HorizontalAlignment = HorizontalAlignment.Center;
		stackPanel.VerticalAlignment = VerticalAlignment.Center;
		StackPanel stackPanel2 = stackPanel;
		dotRef = new Border
		{
			Width = 7.0,
			Height = 7.0,
			CornerRadius = new CornerRadius(4.0),
			Background = new SolidColorBrush(TextSecondary),
			Margin = new Thickness(0.0, 0.0, 6.0, 0.0),
			VerticalAlignment = VerticalAlignment.Center
		};
		stackPanel2.Children.Add(dotRef);
		stackPanel2.Children.Add(new TextBlock
		{
			Text = label,
			Foreground = new SolidColorBrush(TextPrimary),
			FontSize = 11.5,
			FontWeight = FontWeights.Medium,
			VerticalAlignment = VerticalAlignment.Center
		});
		Button button = new Button();
		button.Content = stackPanel2;
		button.Cursor = Cursors.Hand;
		button.ToolTip = "Открыть подробности в разделе «Узлы и службы»";
		Button button2 = button;
		ControlTemplate controlTemplate = new ControlTemplate(typeof(Button));
		FrameworkElementFactory frameworkElementFactory = new FrameworkElementFactory(typeof(Border));
		frameworkElementFactory.Name = "bd";
		frameworkElementFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(10.0));
		frameworkElementFactory.SetValue(Border.BackgroundProperty, new SolidColorBrush(CardInnerBg));
		frameworkElementFactory.SetValue(Border.BorderBrushProperty, new SolidColorBrush(System.Windows.Media.Color.FromArgb(38, byte.MaxValue, byte.MaxValue, byte.MaxValue)));
		frameworkElementFactory.SetValue(Border.BorderThicknessProperty, new Thickness(1.0));
		frameworkElementFactory.SetValue(Border.PaddingProperty, new Thickness(8.0, 6.0, 8.0, 6.0));
		FrameworkElementFactory frameworkElementFactory2 = new FrameworkElementFactory(typeof(ContentPresenter));
		frameworkElementFactory2.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
		frameworkElementFactory2.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
		frameworkElementFactory.AppendChild(frameworkElementFactory2);
		controlTemplate.VisualTree = frameworkElementFactory;
		Trigger trigger = new Trigger();
		trigger.Property = UIElement.IsMouseOverProperty;
		trigger.Value = true;
		Trigger trigger2 = trigger;
		trigger2.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush(System.Windows.Media.Color.FromRgb(46, 50, 68)), "bd"));
		controlTemplate.Triggers.Add(trigger2);
		button2.Template = controlTemplate;
		button2.Click += (object s, RoutedEventArgs e) =>
		{
			onClick();
		};
		return button2;
	}

	private Button CreateWindowBtn(string symbol, bool isClose, Action onClick)
	{
		Button button = new Button();
		button.Content = symbol;
		button.Width = 32.0;
		button.Height = 32.0;
		button.Margin = new Thickness(6.0, 0.0, 0.0, 0.0);
		button.Cursor = Cursors.Hand;
		button.Foreground = new SolidColorBrush(TextSecondary);
		button.FontSize = 12.0;
		button.FontWeight = FontWeights.SemiBold;
		Button button2 = button;
		ControlTemplate controlTemplate = new ControlTemplate(typeof(Button));
		FrameworkElementFactory frameworkElementFactory = new FrameworkElementFactory(typeof(Border));
		frameworkElementFactory.Name = "bd";
		frameworkElementFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(16.0));
		frameworkElementFactory.SetValue(Border.BackgroundProperty, new SolidColorBrush(CardBg));
		frameworkElementFactory.SetValue(Border.BorderBrushProperty, new SolidColorBrush(System.Windows.Media.Color.FromArgb(42, byte.MaxValue, byte.MaxValue, byte.MaxValue)));
		frameworkElementFactory.SetValue(Border.BorderThicknessProperty, new Thickness(1.0));
		FrameworkElementFactory frameworkElementFactory2 = new FrameworkElementFactory(typeof(ContentPresenter));
		frameworkElementFactory2.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
		frameworkElementFactory2.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
		frameworkElementFactory.AppendChild(frameworkElementFactory2);
		controlTemplate.VisualTree = frameworkElementFactory;
		Trigger trigger = new Trigger();
		trigger.Property = UIElement.IsMouseOverProperty;
		trigger.Value = true;
		Trigger trigger2 = trigger;
		trigger2.Setters.Add(new Setter(Border.BackgroundProperty, isClose ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(210, 64, 64)) : new SolidColorBrush(System.Windows.Media.Color.FromRgb(48, 52, 68)), "bd"));
		controlTemplate.Triggers.Add(trigger2);
		button2.Template = controlTemplate;
		button2.Click += (object s, RoutedEventArgs e) =>
		{
			onClick();
		};
		return button2;
	}

	private Button CreateGlassButton(string text, string iconData, Action onClick, bool emphasized)
	{
		StackPanel stackPanel = new StackPanel();
		stackPanel.Orientation = Orientation.Horizontal;
		stackPanel.HorizontalAlignment = HorizontalAlignment.Center;
		stackPanel.VerticalAlignment = VerticalAlignment.Center;
		StackPanel stackPanel2 = stackPanel;
		stackPanel2.Children.Add(CreateVectorIcon(iconData, 14.0, emphasized ? Colors.White : TextPrimary, new Thickness(0.0, 0.0, 7.0, 0.0)));
		stackPanel2.Children.Add(new TextBlock
		{
			Text = text,
			Foreground = new SolidColorBrush(emphasized ? Colors.White : TextPrimary),
			FontSize = 12.5,
			FontWeight = FontWeights.Medium,
			VerticalAlignment = VerticalAlignment.Center
		});
		Button button = new Button();
		button.Content = stackPanel2;
		button.Height = 36.0;
		button.Cursor = Cursors.Hand;
		Button button2 = button;
		SolidColorBrush value = (emphasized ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(86, 72, 198)) : new SolidColorBrush(CardInnerBg));
		SolidColorBrush value2 = (emphasized ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(106, 90, 224)) : new SolidColorBrush(System.Windows.Media.Color.FromRgb(48, 52, 70)));
		ControlTemplate controlTemplate = new ControlTemplate(typeof(Button));
		FrameworkElementFactory frameworkElementFactory = new FrameworkElementFactory(typeof(Border));
		frameworkElementFactory.Name = "bd";
		frameworkElementFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(12.0));
		frameworkElementFactory.SetValue(Border.BackgroundProperty, value);
		frameworkElementFactory.SetValue(Border.BorderBrushProperty, new SolidColorBrush(emphasized ? System.Windows.Media.Color.FromArgb(120, 166, 152, byte.MaxValue) : System.Windows.Media.Color.FromArgb(46, byte.MaxValue, byte.MaxValue, byte.MaxValue)));
		frameworkElementFactory.SetValue(Border.BorderThicknessProperty, new Thickness(1.0));
		frameworkElementFactory.SetValue(Border.PaddingProperty, new Thickness(12.0, 0.0, 12.0, 0.0));
		FrameworkElementFactory frameworkElementFactory2 = new FrameworkElementFactory(typeof(ContentPresenter));
		frameworkElementFactory2.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
		frameworkElementFactory2.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
		frameworkElementFactory.AppendChild(frameworkElementFactory2);
		controlTemplate.VisualTree = frameworkElementFactory;
		Trigger trigger = new Trigger();
		trigger.Property = UIElement.IsMouseOverProperty;
		trigger.Value = true;
		Trigger trigger2 = trigger;
		trigger2.Setters.Add(new Setter(Border.BackgroundProperty, value2, "bd"));
		controlTemplate.Triggers.Add(trigger2);
		Trigger trigger3 = new Trigger();
		trigger3.Property = UIElement.IsEnabledProperty;
		trigger3.Value = false;
		Trigger trigger4 = trigger3;
		trigger4.Setters.Add(new Setter(UIElement.OpacityProperty, 0.5, "bd"));
		controlTemplate.Triggers.Add(trigger4);
		button2.Template = controlTemplate;
		button2.Click += (object s, RoutedEventArgs e) =>
		{
			onClick();
		};
		return button2;
	}

	private Button CreateSubtleActionBtn(string text, Action onClick)
	{
		Button button = new Button();
		button.Content = text;
		button.Cursor = Cursors.Hand;
		button.Foreground = new SolidColorBrush(TextSecondary);
		button.FontSize = 12.0;
		button.FontWeight = FontWeights.Medium;
		Button button2 = button;
		ControlTemplate controlTemplate = new ControlTemplate(typeof(Button));
		FrameworkElementFactory frameworkElementFactory = new FrameworkElementFactory(typeof(Border));
		frameworkElementFactory.Name = "bd";
		frameworkElementFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(10.0));
		frameworkElementFactory.SetValue(Border.BackgroundProperty, new SolidColorBrush(CardInnerBg));
		frameworkElementFactory.SetValue(Border.BorderBrushProperty, new SolidColorBrush(System.Windows.Media.Color.FromArgb(38, byte.MaxValue, byte.MaxValue, byte.MaxValue)));
		frameworkElementFactory.SetValue(Border.BorderThicknessProperty, new Thickness(1.0));
		frameworkElementFactory.SetValue(Border.PaddingProperty, new Thickness(10.0, 4.0, 10.0, 4.0));
		FrameworkElementFactory frameworkElementFactory2 = new FrameworkElementFactory(typeof(ContentPresenter));
		frameworkElementFactory2.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
		frameworkElementFactory2.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
		frameworkElementFactory.AppendChild(frameworkElementFactory2);
		controlTemplate.VisualTree = frameworkElementFactory;
		Trigger trigger = new Trigger();
		trigger.Property = UIElement.IsMouseOverProperty;
		trigger.Value = true;
		Trigger trigger2 = trigger;
		trigger2.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush(System.Windows.Media.Color.FromRgb(48, 52, 70)), "bd"));
		controlTemplate.Triggers.Add(trigger2);
		button2.Template = controlTemplate;
		button2.Click += (object s, RoutedEventArgs e) =>
		{
			onClick();
		};
		return button2;
	}

	private Viewbox CreateVectorIcon(string pathData, double size, System.Windows.Media.Color color, Thickness margin)
	{
		System.Windows.Shapes.Path path = new System.Windows.Shapes.Path();
		path.Data = Geometry.Parse(pathData);
		path.Fill = new SolidColorBrush(color);
		path.Stretch = Stretch.Uniform;
		path.SnapsToDevicePixels = true;
		System.Windows.Shapes.Path child = path;
		Viewbox viewbox = new Viewbox();
		viewbox.Width = size;
		viewbox.Height = size;
		viewbox.Margin = margin;
		viewbox.Child = child;
		viewbox.SnapsToDevicePixels = true;
		viewbox.VerticalAlignment = VerticalAlignment.Center;
		viewbox.HorizontalAlignment = HorizontalAlignment.Center;
		return viewbox;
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
			DpiScale dpi = VisualTreeHelper.GetDpi(this);
			int pixelWidth = (int)Math.Ceiling(ActualWidth * dpi.DpiScaleX);
			int pixelHeight = (int)Math.Ceiling(ActualHeight * dpi.DpiScaleY);
			RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(pixelWidth, pixelHeight, dpi.PixelsPerInchX, dpi.PixelsPerInchY, PixelFormats.Pbgra32);
			renderTargetBitmap.Render(this);
			PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
			pngBitmapEncoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap));
			using FileStream stream = File.Create(path);
			pngBitmapEncoder.Save(stream);
		}
		catch
		{
		}
	}

	private void DrawRadialGauge(int okCount, int totalCount)
	{
		_gaugeCanvas.Children.Clear();
		double num = _gaugeCanvas.Width / 2.0;
		double num2 = _gaugeCanvas.Height / 2.0 + 10.0;
		double num3 = 96.0;
		double num4 = 81.0;
		double num5 = 70.0;
		int num6 = 40;
		double num7 = 135.0;
		double num8 = 270.0;
		Ellipse ellipse = new Ellipse();
		ellipse.Width = num5 * 2.0;
		ellipse.Height = num5 * 2.0;
		ellipse.Stroke = new SolidColorBrush(System.Windows.Media.Color.FromArgb(44, byte.MaxValue, byte.MaxValue, byte.MaxValue));
		ellipse.StrokeThickness = 1.0;
		ellipse.StrokeDashArray = new DoubleCollection { 2.0, 4.0 };
		Ellipse element = ellipse;
		Canvas.SetLeft(element, num - num5);
		Canvas.SetTop(element, num2 - num5);
		_gaugeCanvas.Children.Add(element);
		double num9 = ((totalCount > 0) ? ((double)okCount / (double)totalCount) : 0.0);
		int num10 = (int)Math.Round(num9 * (double)num6);
		for (int i = 0; i < num6; i++)
		{
			double num11 = (double)i / (double)(num6 - 1);
			double num12 = (num7 + num11 * num8) * Math.PI / 180.0;
			double x = num + Math.Cos(num12) * num4;
			double y = num2 + Math.Sin(num12) * num4;
			double x2 = num + Math.Cos(num12) * num3;
			double y2 = num2 + Math.Sin(num12) * num3;
			System.Windows.Media.Color color;
			if (i >= num10)
			{
				color = System.Windows.Media.Color.FromArgb(44, byte.MaxValue, byte.MaxValue, byte.MaxValue);
			}
			else if (num9 >= 0.999)
			{
				color = LerpColor(AccentViolet, StatusOk, num11);
			}
			else
			{
				color = ((num11 < 0.5) ? LerpColor(AccentViolet, AccentMagenta, num11 * 2.0) : LerpColor(AccentMagenta, AccentPeach, (num11 - 0.5) * 2.0));
			}
			Line line = new Line();
			line.X1 = x;
			line.Y1 = y;
			line.X2 = x2;
			line.Y2 = y2;
			line.Stroke = new SolidColorBrush(color);
			line.StrokeThickness = 3.2;
			line.StrokeStartLineCap = PenLineCap.Round;
			line.StrokeEndLineCap = PenLineCap.Round;
			Line element2 = line;
			_gaugeCanvas.Children.Add(element2);
		}
		TextBlock textBlock = new TextBlock();
		textBlock.Text = "0%";
		textBlock.Foreground = new SolidColorBrush(System.Windows.Media.Color.FromArgb(145, 192, 198, 218));
		textBlock.FontSize = 10.5;
		TextBlock element3 = textBlock;
		Canvas.SetLeft(element3, num - 78.0);
		Canvas.SetTop(element3, num2 + 72.0);
		_gaugeCanvas.Children.Add(element3);
		TextBlock textBlock2 = new TextBlock();
		textBlock2.Text = "100%";
		textBlock2.Foreground = new SolidColorBrush(System.Windows.Media.Color.FromArgb(145, 192, 198, 218));
		textBlock2.FontSize = 10.5;
		TextBlock element4 = textBlock2;
		Canvas.SetLeft(element4, num + 53.0);
		Canvas.SetTop(element4, num2 + 72.0);
		_gaugeCanvas.Children.Add(element4);
		int num13 = ((totalCount > 0) ? ((int)Math.Round(num9 * 100.0)) : 0);
		_gaugeMainText.Text = num13 + "%";
		_gaugeSubText.Text = $"В норме: {okCount} из {totalCount} узлов";
		Border border = (Border)_gaugeTitleBadge.Parent;
		if (okCount == totalCount)
		{
			_gaugeTitleBadge.Text = "Система готова";
			_gaugeTitleBadge.Foreground = new SolidColorBrush(StatusOk);
			border.Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(32, 52, 211, 153));
			border.BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(75, 52, 211, 153));
			_fixAllSub.Text = "Всё в норме • Повторить";
		}
		else
		{
			_gaugeTitleBadge.Text = "Нужен ремонт";
			_gaugeTitleBadge.Foreground = new SolidColorBrush(StatusWarn);
			border.Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(32, 251, 191, 36));
			border.BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(75, 251, 191, 36));
			_fixAllSub.Text = "Полная диагностика и ремонт";
		}
	}

	private static System.Windows.Media.Color LerpColor(System.Windows.Media.Color a, System.Windows.Media.Color b, double t)
	{
		t = Math.Max(0.0, Math.Min(1.0, t));
		return System.Windows.Media.Color.FromRgb((byte)((double)(int)a.R + (double)(b.R - a.R) * t), (byte)((double)(int)a.G + (double)(b.G - a.G) * t), (byte)((double)(int)a.B + (double)(b.B - a.B) * t));
	}

	private void RenderCheckItems(List<CheckItem> items, int spoolFiles)
	{
		_checksPanel.Children.Clear();
		foreach (CheckItem item in items)
		{
			Border border = new Border();
			border.CornerRadius = new CornerRadius(12.0);
			border.Background = new SolidColorBrush(CardInnerBg);
			border.BorderBrush = new SolidColorBrush(item.IsOk ? System.Windows.Media.Color.FromArgb(52, 52, 211, 153) : System.Windows.Media.Color.FromArgb(68, 251, 191, 36));
			border.BorderThickness = new Thickness(1.0);
			border.Padding = new Thickness(11.0, 7.0, 11.0, 7.0);
			border.Margin = new Thickness(0.0, 0.0, 0.0, 6.0);
			Border border2 = border;
			Grid grid = new Grid();
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(1.0, GridUnitType.Star)
			});
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
			Border border3 = new Border();
			border3.Width = 30.0;
			border3.Height = 30.0;
			border3.CornerRadius = new CornerRadius(9.0);
			border3.Background = new SolidColorBrush(item.IsOk ? System.Windows.Media.Color.FromArgb(36, 52, 211, 153) : System.Windows.Media.Color.FromArgb(38, 251, 191, 36));
			border3.Margin = new Thickness(0.0, 0.0, 11.0, 0.0);
			border3.Child = CreateVectorIcon(item.IconData, 15.0, item.IsOk ? StatusOk : StatusWarn, new Thickness(0.0));
			Border element = border3;
			Grid.SetColumn(element, 0);
			grid.Children.Add(element);
			StackPanel stackPanel = new StackPanel();
			stackPanel.VerticalAlignment = VerticalAlignment.Center;
			StackPanel stackPanel2 = stackPanel;
			stackPanel2.Children.Add(new TextBlock
			{
				Text = item.Title,
				Foreground = new SolidColorBrush(TextPrimary),
				FontSize = 13.0,
				FontWeight = FontWeights.SemiBold
			});
			stackPanel2.Children.Add(new TextBlock
			{
				Text = item.Detail,
				Foreground = new SolidColorBrush(TextSecondary),
				FontSize = 11.5,
				Margin = new Thickness(0.0, 1.0, 0.0, 0.0),
				TextTrimming = TextTrimming.CharacterEllipsis
			});
			Grid.SetColumn(stackPanel2, 1);
			grid.Children.Add(stackPanel2);
			if (item.IsOk)
			{
				Border border4 = new Border();
				border4.CornerRadius = new CornerRadius(8.0);
				border4.Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(34, 52, 211, 153));
				border4.BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(65, 52, 211, 153));
				border4.BorderThickness = new Thickness(1.0);
				border4.Padding = new Thickness(9.0, 3.0, 9.0, 3.0);
				border4.VerticalAlignment = VerticalAlignment.Center;
				border4.Margin = new Thickness(8.0, 0.0, 0.0, 0.0);
				Border border5 = border4;
				border5.Child = new TextBlock
				{
					Text = "Готово",
					Foreground = new SolidColorBrush(StatusOk),
					FontSize = 11.0,
					FontWeight = FontWeights.SemiBold
				};
				Grid.SetColumn(border5, 2);
				grid.Children.Add(border5);
			}
			else
			{
				string itemId = item.Id;
				Button button = new Button();
				button.Content = "Исправить";
				button.Cursor = Cursors.Hand;
				button.Foreground = new SolidColorBrush(StatusWarn);
				button.FontSize = 11.0;
				button.FontWeight = FontWeights.SemiBold;
				button.Margin = new Thickness(8.0, 0.0, 0.0, 0.0);
				button.VerticalAlignment = VerticalAlignment.Center;
				Button button2 = button;
				ControlTemplate controlTemplate = new ControlTemplate(typeof(Button));
				FrameworkElementFactory frameworkElementFactory = new FrameworkElementFactory(typeof(Border));
				frameworkElementFactory.Name = "bd";
				frameworkElementFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(8.0));
				frameworkElementFactory.SetValue(Border.BackgroundProperty, new SolidColorBrush(System.Windows.Media.Color.FromArgb(36, 251, 191, 36)));
				frameworkElementFactory.SetValue(Border.BorderBrushProperty, new SolidColorBrush(System.Windows.Media.Color.FromArgb(80, 251, 191, 36)));
				frameworkElementFactory.SetValue(Border.BorderThicknessProperty, new Thickness(1.0));
				frameworkElementFactory.SetValue(Border.PaddingProperty, new Thickness(10.0, 4.0, 10.0, 4.0));
				FrameworkElementFactory frameworkElementFactory2 = new FrameworkElementFactory(typeof(ContentPresenter));
				frameworkElementFactory2.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
				frameworkElementFactory2.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
				frameworkElementFactory.AppendChild(frameworkElementFactory2);
				controlTemplate.VisualTree = frameworkElementFactory;
				Trigger trigger = new Trigger();
				trigger.Property = UIElement.IsMouseOverProperty;
				trigger.Value = true;
				Trigger trigger2 = trigger;
				trigger2.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush(System.Windows.Media.Color.FromArgb(72, 251, 191, 36)), "bd"));
				controlTemplate.Triggers.Add(trigger2);
				button2.Template = controlTemplate;
				button2.Click += async (object s, RoutedEventArgs e) =>
				{
					await RepairSingleAsync(itemId);
				};
				Grid.SetColumn(button2, 2);
				grid.Children.Add(button2);
			}
			border2.Child = grid;
			_checksPanel.Children.Add(border2);
		}
		_spoolCountText.Text = ((spoolFiles == 0) ? "Очередь свободна (0 заданий)" : $"Обнаружено заданий в очереди: {spoolFiles}");
		_spoolCountText.Foreground = new SolidColorBrush((spoolFiles == 0) ? TextSecondary : StatusWarn);
		bool flag = items.Where((CheckItem x) => x.Id == "profile" || x.Id == "services" || x.Id == "firewall").All((CheckItem x) => x.IsOk);
		bool flag2 = items.Where((CheckItem x) => x.Id == "rpc" || x.Id == "spooler").All((CheckItem x) => x.IsOk);
		bool flag3 = items.Where((CheckItem x) => x.Id == "smb").All((CheckItem x) => x.IsOk);
		_chipNetDot.Background = new SolidColorBrush(flag ? StatusOk : StatusWarn);
		_chipPrintDot.Background = new SolidColorBrush(flag2 ? StatusOk : StatusWarn);
		_chipSmbDot.Background = new SolidColorBrush(flag3 ? StatusOk : StatusWarn);
		int okCount = Enumerable.Count(items, (CheckItem x) => x.IsOk);
		DrawRadialGauge(okCount, items.Count);
	}

	private async Task RunScanAsync()
	{
		if (!_isBusy)
		{
			SetBusy(busy: true, "Сканирование локальной сети и служб...");
			Tuple<List<CheckItem>, int> result = await Task.Run(() => ScanSystem());
			RenderCheckItems(result.Item1, result.Item2);
			int ok = Enumerable.Count(result.Item1, (CheckItem x) => x.IsOk);
			string msg = ((ok == result.Item1.Count) ? "Сканирование завершено: все 6 подсистем настроены корректно." : $"Сканирование завершено: в норме {ok} из {result.Item1.Count} узлов. Нажмите «Починить сеть».");
			WriteLog(msg);
			SetFooterStatus(msg, (ok == result.Item1.Count) ? StatusOk : StatusWarn);
			SetBusy(busy: false, null);
		}
	}

	private async Task RunFullRepairAsync()
	{
		if (!_isBusy)
		{
			SetBusy(busy: true, "Выполняется диагностика и ремонт...");
			_fixAllTitle.Text = "Настройка...";
			_fixAllSub.Text = "Сеть, службы, RPC и SMB";
			WriteLog("=== ЗАПУСК ПОЛНОЙ ДИАГНОСТИКИ И РЕМОНТА ===");
			await Task.Run(() =>
			{
				PerformFullRepair();
			});
			Tuple<List<CheckItem>, int> scan = await Task.Run(() => ScanSystem());
			_fixAllTitle.Text = "Починить сеть";
			RenderCheckItems(scan.Item1, scan.Item2);
			int ok = Enumerable.Count(scan.Item1, (CheckItem x) => x.IsOk);
			string summary = ((ok == scan.Item1.Count) ? "Ремонт завершён! Все параметры применены (рекомендуется перезагрузка)." : $"Ремонт выполнен. Активных узлов в норме: {ok} из {scan.Item1.Count}.");
			WriteLog("=== " + summary + " ===");
			SetFooterStatus(summary, (ok == scan.Item1.Count) ? StatusOk : StatusWarn);
			SetBusy(busy: false, null);
		}
	}

	private async Task RepairSingleAsync(string id)
	{
		if (!_isBusy)
		{
			SetBusy(busy: true, "Исправление выбранного узла...");
			await Task.Run(() =>
			{
				PerformSingleRepair(id);
			});
			Tuple<List<CheckItem>, int> scan = await Task.Run(() => ScanSystem());
			RenderCheckItems(scan.Item1, scan.Item2);
			CheckItem targetItem = scan.Item1.FirstOrDefault((CheckItem x) => x.Id == id);
			if (targetItem != null && targetItem.IsOk)
			{
				SetFooterStatus($"Узел «{targetItem.Title}» успешно исправлен.", StatusOk);
			}
			else
			{
				SetFooterStatus("Настройки узла применены. Проверьте статус в журнале.", StatusWarn);
			}
			SetBusy(busy: false, null);
		}
	}

	private async Task RunClearSpoolerAsync()
	{
		if (!_isBusy)
		{
			SetBusy(busy: true, "Очистка очереди печати...");
			await Task.Run(() =>
			{
				ClearPrintSpooler();
			});
			Tuple<List<CheckItem>, int> scan = await Task.Run(() => ScanSystem());
			RenderCheckItems(scan.Item1, scan.Item2);
			SetFooterStatus("Очередь печати полностью очищена и перезапущена.", StatusOk);
			SetBusy(busy: false, null);
		}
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
		WriteLog($"Проверка связи с '{target}'...");
		Tuple<bool, string, string> res = await Task.Run(() =>
		{
			try
			{
				using Ping ping = new Ping();
				PingReply pingReply = ping.Send(target, 1500);
				if (pingReply != null && pingReply.Status == IPStatus.Success)
				{
					return Tuple.Create(item1: true, $"Доступен ({pingReply.RoundtripTime} мс)", pingReply.Address.ToString());
				}
				return Tuple.Create(item1: false, "Не отвечает", "");
			}
			catch (Exception ex)
			{
				return Tuple.Create(item1: false, "Узел не найден", ex.Message);
			}
		});
		if (res.Item1)
		{
			_pingStatusText.Text = res.Item2;
			_pingStatusText.Foreground = new SolidColorBrush(StatusOk);
			_pingStatusDot.Background = new SolidColorBrush(StatusOk);
			string text = $"Узел '{target}' ({res.Item3}) отвечает по сети ({res.Item2}).";
			WriteLog(" -> " + text);
			SetFooterStatus(text, StatusOk);
		}
		else
		{
			_pingStatusText.Text = res.Item2;
			_pingStatusText.Foreground = new SolidColorBrush(StatusErr);
			_pingStatusDot.Background = new SolidColorBrush(StatusErr);
			string text2 = $"Узел '{target}' не отвечает (выключен, неверное имя или закрыт брандмауэром).";
			WriteLog(" -> " + text2);
			SetFooterStatus(text2, StatusErr);
		}
	}

	private void SaveGuestCredentials()
	{
		string targetHost = GetTargetHost();
		if (string.IsNullOrEmpty(targetHost))
		{
			SetFooterStatus("Укажите имя ПК или IP-адрес в поле ввода.", StatusErr);
			return;
		}
		RunHiddenProcess("cmd.exe", $"/c cmdkey /add:\"{targetHost}\" /user:Guest /pass:\"\" >nul 2>&1");
		string text = $"Гостевые учётные данные (Guest без пароля) сохранены для '{targetHost}'.";
		WriteLog(text);
		SetFooterStatus(text, StatusOk);
	}

	private void OpenTargetInExplorer()
	{
		string targetHost = GetTargetHost();
		if (string.IsNullOrEmpty(targetHost))
		{
			SetFooterStatus("Введите имя ПК или его IP-адрес.", StatusErr);
			return;
		}
		try
		{
			Process.Start("explorer.exe", "\\\\" + targetHost);
			string text = $"Открыт сетевой узел \\\\{targetHost} в Проводнике (дважды кликните по принтеру для установки).";
			WriteLog(text);
			SetFooterStatus(text, StatusOk);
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
		{
			SetFooterStatus(status, AccentViolet);
		}
	}

	private void SetFooterStatus(string text, System.Windows.Media.Color dotColor)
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

	private Tuple<List<CheckItem>, int> ScanSystem()
	{
		List<CheckItem> list = new List<CheckItem>();
		bool isOk = true;
		string detail = "Частная сеть (Private)";
		try
		{
			List<string> list2 = new List<string>();
			List<string> list3 = new List<string>();
			using (ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("root\\StandardCimv2", "SELECT Name, NetworkCategory, IPv4Connectivity FROM MSFT_NetConnectionProfile WHERE IPv4Connectivity != 0"))
			{
				foreach (ManagementObject item2 in managementObjectSearcher.Get())
				{
					string item = Convert.ToString(item2["Name"]);
					int num = Convert.ToInt32(item2["NetworkCategory"]);
					list3.Add(item);
					if (num == 0)
					{
						list2.Add(item);
					}
				}
			}
			if (list2.Count > 0)
			{
				isOk = false;
				detail = "Общедоступная: " + string.Join(", ", list2);
			}
			else if (list3.Count > 0)
			{
				detail = "Частная (" + string.Join(", ", list3) + ")";
			}
		}
		catch
		{
			detail = "Не удалось прочитать профиль";
		}
		list.Add(new CheckItem
		{
			Id = "profile",
			Title = "Профиль активной сети",
			Detail = detail,
			IsOk = isOk,
			IconData = "M12,2 C6.48,2 2,6.48 2,12 C2,17.52 6.48,22 12,22 C17.52,22 22,17.52 22,12 C22,6.48 17.52,2 12,2 Z M11,19.93 C7.05,19.44 4,16.08 4,12 C4,11.38 4.08,10.79 4.21,10.21 L9,15 V16 C9,17.1 9.9,18 11,18 V19.93 Z M17.9,17.39 C17.64,16.58 16.9,16 16,16 H15 V13 C15,12.45 14.55,12 14,12 H8 V10 H10 C10.55,10 11,9.55 11,9 V7 H13 C14.1,7 15,6.1 15,5 V4.59 C17.93,5.78 20,8.65 20,12 C20,14.08 19.2,15.97 17.9,17.39 Z"
		});
		string[] array = new string[7] { "FDResPub", "fdPHost", "SSDPSRV", "upnphost", "LanmanServer", "LanmanWorkstation", "Spooler" };
		int num2 = 0;
		List<string> list4 = new List<string>();
		string[] array2 = array;
		foreach (string text in array2)
		{
			try
			{
				using ServiceController serviceController = new ServiceController(text);
				bool flag = ReadDword("SYSTEM\\CurrentControlSet\\Services\\" + text, "Start") == 2;
				if (serviceController.Status == ServiceControllerStatus.Running && flag)
				{
					num2++;
				}
				else
				{
					list4.Add(text);
				}
			}
			catch
			{
				list4.Add(text);
			}
		}
		list.Add(new CheckItem
		{
			Id = "services",
			Title = "Службы обнаружения и печати",
			Detail = ((list4.Count == 0) ? $"Все {array.Length} служб запущены в автозапуске" : $"Активно {num2} из {array.Length} (нужно запустить: {list4.Count})"),
			IsOk = (list4.Count == 0),
			IconData = "M19.14,12.94 C19.18,12.64 19.2,12.33 19.2,12 C19.2,11.68 19.18,11.36 19.13,11.06 L21.16,9.48 C21.34,9.34 21.39,9.07 21.28,8.87 L19.36,5.55 C19.24,5.33 18.99,5.26 18.77,5.33 L16.38,6.29 C15.88,5.91 15.35,5.59 14.76,5.35 L14.4,2.81 C14.36,2.57 14.16,2.4 13.92,2.4 H10.08 C9.84,2.4 9.65,2.57 9.61,2.81 L9.25,5.35 C8.66,5.59 8.12,5.92 7.63,6.29 L5.24,5.33 C5.02,5.25 4.77,5.33 4.65,5.55 L2.74,8.87 C2.62,9.08 2.66,9.34 2.86,9.48 L4.89,11.06 C4.84,11.36 4.8,11.69 4.8,12 C4.8,12.31 4.82,12.64 4.87,12.94 L2.84,14.52 C2.66,14.66 2.61,14.93 2.72,15.13 L4.64,18.45 C4.76,18.67 5.01,18.74 5.23,18.67 L7.62,17.71 C8.12,18.09 8.65,18.41 9.24,18.65 L9.6,21.19 C9.65,21.43 9.84,21.6 10.08,21.6 H13.92 C14.16,21.6 14.36,21.43 14.39,21.19 L14.75,18.65 C15.34,18.41 15.88,18.09 16.37,17.71 L18.76,18.67 C18.98,18.75 19.23,18.67 19.35,18.45 L21.27,15.13 C21.39,14.91 21.34,14.66 21.15,14.52 L19.14,12.94 Z M12,15.6 C10.02,15.6 8.4,13.98 8.4,12 C8.4,10.02 10.02,8.4 12,8.4 C13.98,8.4 15.6,10.02 15.6,12 C15.6,13.98 13.98,15.6 12,15.6 Z"
		});
		bool flag2 = CheckFirewallRules();
		list.Add(new CheckItem
		{
			Id = "firewall",
			Title = "Правила Брандмауэра Windows",
			Detail = (flag2 ? "Обнаружение сети и общий доступ разрешены" : "Не все правила обнаружения/доступа активны"),
			IsOk = flag2,
			IconData = "M12,2 L4,5.5 V11.5 C4,16.8 7.4,21.6 12,23 C16.6,21.6 20,16.8 20,11.5 V5.5 L12,2 Z M10.6,15.6 L7.3,12.3 L8.7,10.9 L10.6,12.8 L15.3,8.1 L16.7,9.5 L10.6,15.6 Z"
		});
		bool flag3 = ReadDword("SOFTWARE\\Policies\\Microsoft\\Windows NT\\Printers\\RPC", "RpcUseNamedPipeProtocol") == 1;
		bool flag4 = ReadDword("SOFTWARE\\Policies\\Microsoft\\Windows NT\\Printers\\RPC", "RpcAuthentication") == 0;
		bool flag5 = ReadDword("SYSTEM\\CurrentControlSet\\Control\\Print", "RpcAuthnLevelPrivacyEnabled") == 0;
		bool flag6 = flag3 && flag4 && flag5;
		list.Add(new CheckItem
		{
			Id = "rpc",
			Title = "Печать по RPC (0x00000709 / 0x0000011b)",
			Detail = (flag6 ? "Named Pipes включён, блокировка конфиденциальности снята" : "Требуется патч реестра RPC для сетевых принтеров"),
			IsOk = flag6,
			IconData = "M19,8 H5 C3.3,8 2,9.3 2,11 V17 H6 V21 H18 V17 H22 V11 C22,9.3 20.7,8 19,8 Z M16,19 H8 V14 H16 V19 Z M19,12 C18.4,12 18,11.6 18,11 C18,10.4 18.4,10 19,10 C19.6,10 20,10.4 20,11 C20,11.6 19.6,12 19,12 Z M18,3 H6 V7 H18 V3 Z"
		});
		bool flag7 = ReadDword("SYSTEM\\CurrentControlSet\\Services\\LanmanWorkstation\\Parameters", "AllowInsecureGuestAuth") == 1;
		bool flag8 = ReadDword("SYSTEM\\CurrentControlSet\\Control\\Lsa", "everyoneincludesanonymous") == 1;
		bool flag9 = ReadDword("SYSTEM\\CurrentControlSet\\Control\\Lsa", "restrictanonymous") == 0;
		bool flag10 = ReadDword("SYSTEM\\CurrentControlSet\\Services\\LanmanWorkstation\\Parameters", "RequireSecuritySignature") == 0;
		bool flag11 = flag7 && flag8 && flag9 && flag10;
		list.Add(new CheckItem
		{
			Id = "smb",
			Title = "Гостевой доступ SMB без пароля",
			Detail = (flag11 ? "Вход без пароля разрешён, подпись SMB отключена" : "Требуется настройка гостевого входа для общих папок"),
			IsOk = flag11,
			IconData = "M12.65,10 C11.83,7.67 9.61,6 7,6 C3.69,6 1,8.69 1,12 C1,15.31 3.69,18 7,18 C9.61,18 11.83,16.33 12.65,14 H17 V18 H21 V14 H23 V10 H12.65 Z M7,14 C5.9,14 5,13.1 5,12 C5,10.9 5.9,10 7,10 C8.1,10 9,10.9 9,12 C9,13.1 8.1,14 7,14 Z"
		});
		int num3 = 0;
		try
		{
			string path = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "System32\\spool\\PRINTERS");
			if (Directory.Exists(path))
			{
				num3 = Directory.GetFiles(path).Length;
			}
		}
		catch
		{
		}
		list.Add(new CheckItem
		{
			Id = "spooler",
			Title = "Очередь заданий печати (Spooler)",
			Detail = ((num3 == 0) ? "Зависших заданий не найдено" : $"В очереди зависло файлов: {num3}"),
			IsOk = (num3 == 0),
			IconData = "M22.7,19 L13.6,9.9 C14.5,7.6 14,4.9 12.1,3 C10.1,1 7.1,0.6 4.7,1.7 L9,6 L6,9 L1.6,4.7 C0.4,7.1 0.9,10.1 2.9,12.1 C4.8,14 7.5,14.5 9.8,13.6 L18.9,22.7 C19.3,23.1 19.9,23.1 20.3,22.7 L22.6,20.4 C23.1,20 23.1,19.3 22.7,19 Z"
		});
		return Tuple.Create(list, num3);
	}

	private void PerformSingleRepair(string id)
	{
		switch (id)
		{
		case "profile":
			WriteLog("Перевод активных профилей сети в Частный (Private)...");
			RunPowerShell("Get-NetConnectionProfile | Where-Object { $_.IPv4Connectivity -ne 'Disconnected' -and $_.NetworkCategory -eq 'Public' } | Set-NetConnectionProfile -NetworkCategory Private -ErrorAction SilentlyContinue");
			break;
		case "services":
			WriteLog("Настройка автозапуска и запуск сетевых служб...");
			RepairServices();
			break;
		case "firewall":
			WriteLog("Разрешение сетевого обнаружения и общего доступа в Брандмауэре...");
			RunHiddenProcess("netsh", "advfirewall firewall set rule group=\"@FirewallAPI.dll,-32752\" new enable=Yes");
			RunHiddenProcess("netsh", "advfirewall firewall set rule group=\"@FirewallAPI.dll,-28502\" new enable=Yes");
			break;
		case "rpc":
			WriteLog("Применение патчей сетевых принтеров (RPC)...");
			WriteDword("SOFTWARE\\Policies\\Microsoft\\Windows NT\\Printers\\RPC", "RpcUseNamedPipeProtocol", 1);
			WriteDword("SOFTWARE\\Policies\\Microsoft\\Windows NT\\Printers\\RPC", "RpcAuthentication", 0);
			WriteDword("SYSTEM\\CurrentControlSet\\Control\\Print", "RpcAuthnLevelPrivacyEnabled", 0);
			RestartService("Spooler");
			break;
		case "smb":
			WriteLog("Включение гостевого доступа SMB и отключение обязательной подписи...");
			WriteDword("SYSTEM\\CurrentControlSet\\Services\\LanmanWorkstation\\Parameters", "AllowInsecureGuestAuth", 1);
			WriteDword("SYSTEM\\CurrentControlSet\\Control\\Lsa", "everyoneincludesanonymous", 1);
			WriteDword("SYSTEM\\CurrentControlSet\\Control\\Lsa", "restrictanonymous", 0);
			RunPowerShell("if (Get-Command Set-SmbClientConfiguration -ErrorAction SilentlyContinue) { Set-SmbClientConfiguration -RequireSecuritySignature $false -EnableInsecureGuestLogons $true -Force -ErrorAction SilentlyContinue; Set-SmbServerConfiguration -RequireSecuritySignature $false -Force -ErrorAction SilentlyContinue }");
			break;
		case "spooler":
			ClearPrintSpooler();
			break;
		}
	}

	private void RepairServices()
	{
		string[] array = new string[7] { "FDResPub", "fdPHost", "SSDPSRV", "upnphost", "LanmanServer", "LanmanWorkstation", "Spooler" };
		string[] array2 = array;
		foreach (string text in array2)
		{
			RunHiddenProcess("sc.exe", $"config \"{text}\" start= auto");
			try
			{
				using ServiceController serviceController = new ServiceController(text);
				if (serviceController.Status != ServiceControllerStatus.Running)
				{
					serviceController.Start();
					serviceController.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(5.0));
				}
			}
			catch
			{
			}
		}
	}

	private void PerformFullRepair()
	{
		WriteLog("[1/6] Перевод активных профилей сети в Частный (Private)...");
		RunPowerShell("Get-NetConnectionProfile | Where-Object { $_.IPv4Connectivity -ne 'Disconnected' -and $_.NetworkCategory -eq 'Public' } | Set-NetConnectionProfile -NetworkCategory Private -ErrorAction SilentlyContinue");
		WriteLog("[2/6] Настройка автозапуска и запуск сетевых служб...");
		RepairServices();
		WriteLog("[3/6] Разрешение сетевого обнаружения и общего доступа в Брандмауэре...");
		RunHiddenProcess("netsh", "advfirewall firewall set rule group=\"@FirewallAPI.dll,-32752\" new enable=Yes");
		RunHiddenProcess("netsh", "advfirewall firewall set rule group=\"@FirewallAPI.dll,-28502\" new enable=Yes");
		WriteLog("[4/6] Применение патчей сетевых принтеров (0x00000709 / 0x0000011b / 0x00000bc4)...");
		WriteDword("SOFTWARE\\Policies\\Microsoft\\Windows NT\\Printers\\RPC", "RpcUseNamedPipeProtocol", 1);
		WriteDword("SOFTWARE\\Policies\\Microsoft\\Windows NT\\Printers\\RPC", "RpcAuthentication", 0);
		WriteDword("SYSTEM\\CurrentControlSet\\Control\\Print", "RpcAuthnLevelPrivacyEnabled", 0);
		WriteLog("[5/6] Включение гостевого доступа SMB и отключение обязательной подписи...");
		WriteDword("SYSTEM\\CurrentControlSet\\Services\\LanmanWorkstation\\Parameters", "AllowInsecureGuestAuth", 1);
		WriteDword("SYSTEM\\CurrentControlSet\\Control\\Lsa", "everyoneincludesanonymous", 1);
		WriteDword("SYSTEM\\CurrentControlSet\\Control\\Lsa", "restrictanonymous", 0);
		RunPowerShell("if (Get-Command Set-SmbClientConfiguration -ErrorAction SilentlyContinue) { Set-SmbClientConfiguration -RequireSecuritySignature $false -EnableInsecureGuestLogons $true -Force -ErrorAction SilentlyContinue; Set-SmbServerConfiguration -RequireSecuritySignature $false -Force -ErrorAction SilentlyContinue }");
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
			using ServiceController serviceController = new ServiceController("Spooler");
			if (serviceController.Status == ServiceControllerStatus.Running)
			{
				serviceController.Stop();
				serviceController.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(8.0));
			}
		}
		catch
		{
		}
		try
		{
			string path = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "System32\\spool\\PRINTERS");
			if (Directory.Exists(path))
			{
				string[] files = Directory.GetFiles(path);
				foreach (string path2 in files)
				{
					try
					{
						File.Delete(path2);
					}
					catch
					{
					}
				}
			}
		}
		catch
		{
		}
		try
		{
			using ServiceController serviceController2 = new ServiceController("Spooler");
			serviceController2.Start();
			serviceController2.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(8.0));
		}
		catch
		{
		}
		WriteLog("Очередь печати очищена и служба запущена.");
	}

	private static void RestartService(string name)
	{
		try
		{
			using ServiceController serviceController = new ServiceController(name);
			if (serviceController.Status == ServiceControllerStatus.Running)
			{
				serviceController.Stop();
				serviceController.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(8.0));
			}
			serviceController.Start();
			serviceController.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(8.0));
		}
		catch
		{
		}
	}

	private static bool CheckFirewallRules()
	{
		try
		{
			Type typeFromProgID = Type.GetTypeFromProgID("HNetCfg.FwPolicy2");
			if (typeFromProgID == null)
			{
				return false;
			}
			dynamic val = Activator.CreateInstance(typeFromProgID);
			int num = (int)val.CurrentProfileTypes;
			bool flag = false;
			bool flag2 = false;
			foreach (dynamic item in val.Rules)
			{
				string text = item.Grouping as string;
				if (!string.IsNullOrEmpty(text))
				{
					if (text.IndexOf("-32752", StringComparison.OrdinalIgnoreCase) >= 0 && item.Enabled && (item.Profiles & num) != 0)
					{
						flag = true;
					}
					if (text.IndexOf("-28502", StringComparison.OrdinalIgnoreCase) >= 0 && item.Enabled && (item.Profiles & num) != 0)
					{
						flag2 = true;
					}
					if (flag && flag2)
					{
						return true;
					}
				}
			}
			return flag && flag2;
		}
		catch
		{
			return false;
		}
	}

	private static int? ReadDword(string subKey, string valueName)
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(subKey, writable: false);
			if (registryKey == null)
			{
				return null;
			}
			object value = registryKey.GetValue(valueName);
			return (value != null) ? new int?(Convert.ToInt32(value)) : ((int?)null);
		}
		catch
		{
			return null;
		}
	}

	private static void WriteDword(string subKey, string valueName, int value)
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.CreateSubKey(subKey);
			registryKey?.SetValue(valueName, value, RegistryValueKind.DWord);
		}
		catch
		{
		}
	}

	private static void RunPowerShell(string script)
	{
		string text = Convert.ToBase64String(Encoding.Unicode.GetBytes(script));
		RunHiddenProcess("powershell.exe", "-NoProfile -ExecutionPolicy Bypass -EncodedCommand " + text);
	}

	private static void RunHiddenProcess(string file, string args)
	{
		try
		{
			ProcessStartInfo processStartInfo = new ProcessStartInfo(file, args);
			processStartInfo.CreateNoWindow = true;
			processStartInfo.UseShellExecute = false;
			processStartInfo.WindowStyle = ProcessWindowStyle.Hidden;
			ProcessStartInfo startInfo = processStartInfo;
			using Process process = Process.Start(startInfo);
			process?.WaitForExit(15000);
		}
		catch
		{
		}
	}

	private static string GetLocalIpSummary()
	{
		try
		{
			List<string> list = new List<string>();
			NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
			foreach (NetworkInterface networkInterface in allNetworkInterfaces)
			{
				if (networkInterface.OperationalStatus != OperationalStatus.Up || networkInterface.NetworkInterfaceType == NetworkInterfaceType.Loopback)
				{
					continue;
				}
				foreach (UnicastIPAddressInformation unicastAddress in networkInterface.GetIPProperties().UnicastAddresses)
				{
					if (unicastAddress.Address.AddressFamily == AddressFamily.InterNetwork)
					{
						string text = unicastAddress.Address.ToString();
						if (!text.StartsWith("169.254."))
						{
							list.Add(text);
						}
					}
				}
			}
			return (list.Count > 0) ? string.Join(", ", list.Take(3)) : "Нет подключения";
		}
		catch
		{
			return "Нет данных";
		}
	}
}
