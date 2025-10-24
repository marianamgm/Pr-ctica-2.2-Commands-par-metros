using MVVM_MGMM.MVVM.ViewModels;

namespace MVVM_MGMM.MVVM.Views;

public partial class GenteView : ContentPage
{
	public GenteView()
	{
		InitializeComponent();

        BindingContext = new GenteViewModel();

    }
}