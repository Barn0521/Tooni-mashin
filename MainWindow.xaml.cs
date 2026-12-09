using System;
using System.Windows;
using System.Windows.Controls;

namespace CalculatorApp
{
    public partial class MainWindow : Window
    {
        private double эхнийТоо = 0;
        private string сонгосонҮйлдэл = "";
        private bool шинэТооОруулахЁстой = true;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Number_Click(object sender, RoutedEventArgs e)
        {
            string тоо = (sender as Button).Content.ToString();

            if (DisplayText.Text == "0" || шинэТооОруулахЁстой)
            {
                DisplayText.Text = тоо;
                шинэТооОруулахЁстой = false;
            }
            else
            {
                DisplayText.Text += тоо;
            }
        }

        private void Decimal_Click(object sender, RoutedEventArgs e)
        {
            if (шинэТооОруулахЁстой)
            {
                DisplayText.Text = "0.";
                шинэТооОруулахЁстой = false;
            }
            else if (!DisplayText.Text.Contains("."))
            {
                DisplayText.Text += ".";
            }
        }

        private void Operator_Click(object sender, RoutedEventArgs e)
        {
            эхнийТоо = Convert.ToDouble(DisplayText.Text);
            сонгосонҮйлдэл = (sender as Button).Content.ToString();
            шинэТооОруулахЁстой = true;
        }

        private void Equals_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(сонгосонҮйлдэл))
                return;

            double хоёрДахьТоо = Convert.ToDouble(DisplayText.Text);
            double үрДүн = 0;

            switch (сонгосонҮйлдэл)
            {
                case "+":
                    үрДүн = эхнийТоо + хоёрДахьТоо;
                    break;
                case "−":
                    үрДүн = эхнийТоо - хоёрДахьТоо;
                    break;
                case "×":
                    үрДүн = эхнийТоо * хоёрДахьТоо;
                    break;
                case "÷":
                    if (хоёрДахьТоо == 0)
                    {
                        DisplayText.Text = "0-д хуваж болохгүй";
                        сонгосонҮйлдэл = "";
                        шинэТооОруулахЁстой = true;
                        return;
                    }
                    үрДүн = эхнийТоо / хоёрДахьТоо;
                    break;
            }

            DisplayText.Text = үрДүн.ToString();
            сонгосонҮйлдэл = "";
            шинэТооОруулахЁстой = true;
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            string tag = (sender as Button).Tag?.ToString();

            DisplayText.Text = "0";
            шинэТооОруулахЁстой = true;

            if (tag == "C")
            {
                эхнийТоо = 0;
                сонгосонҮйлдэл = "";
            }
        }

        private void Backspace_Click(object sender, RoutedEventArgs e)
        {
            if (DisplayText.Text.Length > 1)
            {
                DisplayText.Text = DisplayText.Text.Substring(0, DisplayText.Text.Length - 1);
            }
            else
            {
                DisplayText.Text = "0";
                шинэТооОруулахЁстой = true;
            }
        }

        private void PlusMinus_Click(object sender, RoutedEventArgs e)
        {
            if (DisplayText.Text == "0")
                return;

            if (DisplayText.Text.StartsWith("-"))
                DisplayText.Text = DisplayText.Text.Substring(1);
            else
                DisplayText.Text = "-" + DisplayText.Text;
        }
    }
}