namespace MyApp;

public partial class MainTabs : TabbedPage
{
	public MainTabs(MainPage home, AboutPage about)
	{
		InitializeComponent();
		Children.Add(home);
		Children.Add(about);
	}
}
