using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp1.Pages
{
    /// <summary>
    /// OrderPage.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class OrderPage : Page
    {
        public OrderPage()
        {
            InitializeComponent();
        }

        private void Prev_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack) //이전으로 갈 수 있지? 그럼 빽
            {
                NavigationService.GoBack();
            }
       
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoForward)
            {
                NavigationService.GoForward();
            }
            else
            {
                PlacePage placePage = new PlacePage();
                NavigationService.Navigate(placePage);
            }
        
        }
    }
}
