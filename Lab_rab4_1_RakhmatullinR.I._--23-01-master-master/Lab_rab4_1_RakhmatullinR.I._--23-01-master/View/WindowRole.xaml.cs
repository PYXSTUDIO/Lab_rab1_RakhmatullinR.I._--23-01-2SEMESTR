using System.Windows;
using Lab_rab4_1_RakhmatullinR.I.___23_01_master.ViewModel;

namespace Lab_rab4_1_RakhmatullinR.I.___23_01_master.View
{
    public partial class WindowRole : Window
    {
        public WindowRole()
        {
            InitializeComponent();
            DataContext = RoleViewModel.Instance;
        }
    }
}