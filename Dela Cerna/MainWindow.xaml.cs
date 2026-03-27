using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Collections.ObjectModel;

namespace Dela_Cerna
{
    //1. Create a class that matches your DataGrid Bindings
    public class CustomerOrder
    {
        public string CustomerName { get; set; } = "";
        public string Address { get; set; } = "";
        public string Order { get; set; } = "";
        public string Payment { get; set; } = "";
        public string Price { get; set; } = "";
        public string Quantity { get; set; } = "";
        public string Discount { get; set; } = "";
        public string TotalAmount { get; set; } = "";
        public string Status { get; set; } = "Pending";
    }
    public partial class MainWindow : Window
    {
        // 2. This list holds the data shown in DataGrid
        public
            ObservableCollection<CustomerOrder> Orders
        { get; set; }


        public MainWindow()
        {
            InitializeComponent();
            Orders = new
                ObservableCollection<CustomerOrder>();
            dataGrid.ItemsSource = Orders; // Connects the List to the UI
        }

        //3. Logic for the Save Button
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // Get VAlue from the Radio Buttons for Quantity
            string selectedQty = "";
            if (rbOne.IsChecked == true) selectedQty = "1";
            else if (rbTwo.IsChecked == true) selectedQty = "2";

            var newOrder = new CustomerOrder
            {
                CustomerName = txtCustomerName.Text,
                Address = txtAddress.Text,
                Order = comboboxOrder.Text,
                Payment = comboboxOrder.Text,
                Quantity = selectedQty,
                Price = txtPrice.Text,
                TotalAmount = "Calculated Value Here"
            };

            Orders.Add(newOrder);
            ClearFields();

        }
        private void
           btnDeleteData_Click_1(Object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is CustomerOrder selected)
            {
                Orders.Remove(selected);
            }
        }

        private void ClearFields()
        {
            txtCustomerName.Clear();
            txtAddress.Clear();
        }

    }
}

