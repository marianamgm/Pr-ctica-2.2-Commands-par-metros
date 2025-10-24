using MVVM_MGMM.MVVM.ViewModels;

namespace MVVM_MGMM.MVVM.Views;

public partial class PersonView : ContentPage
{
	public PersonView()
	{
		InitializeComponent();

        BindingContext = new PersonViewModel();
    }
	
}