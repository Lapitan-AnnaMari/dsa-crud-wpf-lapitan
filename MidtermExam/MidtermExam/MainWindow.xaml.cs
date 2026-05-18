using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.Remoting.Messaging;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Linq;
using static MidtermExam.MainWindow;
using static System.Net.Mime.MediaTypeNames;

namespace MidtermExam
{
    public partial class MainWindow : Window
    {
        public List<Shopping> shoppings { get; }
        public List<Cartzz> cartz { get; }

        public class Cartzz
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public decimal Price { get; set; }
        }
        public class Shopping
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public decimal Price { get; set; }
        }
        public MainWindow()
        {
            InitializeComponent();

            shoppings = new List<Shopping>
            {
                new Shopping { Id = 1, Name = "Diamond", Description = "Ultra-mega hard stone", Price = 750},
                new Shopping { Id = 1, Name = "Sword", Description = "Antigravity strong", Price = 1980}
            };
            this.DataContext = this;
        }

        private void AddClick(object sender, RoutedEventArgs e)
        {

            try
            {
                if (NameInput.Text != " " && DescriptionInput.Text != " " && PriceInput.Text != " ")
                {
                    shoppings.Add(new Shopping
                    {
                        Id = int.Parse(IdInput.Text),
                        Name = NameInput.Text,
                        Description = DescriptionInput.Text,
                        Price = decimal.Parse(PriceInput.Text)
                    });
                    Itemz.Items.Refresh();

                    IdInput.Text = " ";
                    NameInput.Text = " ";
                    DescriptionInput.Text = " ";
                    PriceInput.Text = " ";
                }

            }
        
            catch (FormatException)
            {
                MessageBox.Show("Please fill in all field correctly");
            }
        }

        private void RemoveClick(object sender, RoutedEventArgs e)
        {
            Shopping selectedMenu = Itemz.SelectedItem as Shopping;
            if (selectedMenu != null)
            {
                shoppings.Remove(selectedMenu);
                Itemz.Items.Refresh();
            }
            else
            {
                MessageBox.Show("Please select an item to remove");
            }
        }

        private void AddToCartClick(object sender, RoutedEventArgs e)
        {
            try
            {
                Cartzz selectedMenu = Itemz.SelectedItem as Cartzz;
                if (selectedMenu != null) 
                {
                    cartz.Add(selectedMenu);
                    Cart.Items.Refresh();
                }
                
            }
            catch (FormatException)
            {
                MessageBox.Show("Please follow blabla");
            }
        }


        private void ClearClick(object sender, RoutedEventArgs e)
        {
            IdInput.Text = " ";
            NameInput.Text = " ";
            DescriptionInput.Text = " ";
            PriceInput.Text = " ";
        }
    }
}

