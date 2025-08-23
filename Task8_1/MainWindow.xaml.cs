using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Task8_1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public List<Products> products = new List<Products>();
        public MainWindow()
        {
            InitializeComponent();
            products.Add(new Products()
            {
                ProductName = "Яблоки",
                ProductPrice = 299.99m,
                ProductImagePath= "Images/apple.png",
                ProductType = ProductTypes.Food
            });
            lstBox.ItemsSource = products;
            products.Add(new Products()
            {
                ProductName = "Холодильник",
                ProductPrice = 59999.99m,
                ProductImagePath = "Images/fridge.png",
                ProductType = ProductTypes.Electronic
            });
            lstBox.ItemsSource = products;
            products.Add(new Products()
            {
                ProductName = "Бананы",
                ProductPrice = 199.49m,
                ProductImagePath = "Images/banana.png",
                ProductType = ProductTypes.Food
            });
            lstBox.ItemsSource = products;
        }
    }
}