using RunTimeThemes.ViewModels;

namespace RunTimeThemes;

public partial class MainPage : ContentPage
{
	private readonly MainPageViewModel _mainPageViewModel;
	public MainPage()
	{
		InitializeComponent();
		_mainPageViewModel = new MainPageViewModel();
		BindingContext = _mainPageViewModel;
	}
}
