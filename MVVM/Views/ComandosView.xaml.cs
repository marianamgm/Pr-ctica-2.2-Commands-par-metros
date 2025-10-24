using System.Security.Cryptography.X509Certificates;
using MVVM_MGMM.MVVM.ViewModels;

namespace MVVM_MGMM.MVVM.Views;

public partial class ComandosView : ContentPage
{
	public ComandosView()
	{
		InitializeComponent();

		BindingContext = new ComandosViewModel();


		
	}

  
}