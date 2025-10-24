using MVVM_MGMM.MVVM.Views;

namespace MVVM_MGMM
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new ComandosView();
        }
    }
}
