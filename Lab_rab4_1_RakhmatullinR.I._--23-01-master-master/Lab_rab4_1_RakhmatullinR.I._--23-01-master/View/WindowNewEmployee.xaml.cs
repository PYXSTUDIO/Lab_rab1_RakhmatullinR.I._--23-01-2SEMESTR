using System.Windows;
using Lab_rab4_1_RakhmatullinR.I.___23_01_master.Model;
using Lab_rab4_1_RakhmatullinR.I.___23_01_master.ViewModel;

namespace Lab_rab4_1_RakhmatullinR.I.___23_01_master.View
{
    public partial class WindowNewEmployee : Window
    {
        public WindowNewEmployee()
        {
            InitializeComponent();
            DataContext = new PersonDPO(); // Инициализация для нового сотрудника
            DataContext = new MainViewModel();
        }


    }


}