using System.Windows;
using Lab_rab4_1_RakhmatullinR.I.___23_01_master.View;
using Lab_rab4_1_RakhmatullinR.I.___23_01_master.ViewModel;

namespace Lab_rab4_1_RakhmatullinR.I.___23_01_master
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}