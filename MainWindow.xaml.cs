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
using Galileo6;
using System.Collections.Generic;
using System.Configuration;

namespace Appendix
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public LinkedList<double> sensorA_Data;
        public LinkedList<double> sensorB_Data;
        private ReadData readData; // Declare an instance of ReadData

        public MainWindow()
        {
            InitializeComponent();
            readData = new ReadData(); // Initialize the ReadData instance
            LoadData(); // Load data when the window is initialized
            DisplayData(); // Display the loaded data in the ListView
        }

        private void ListView1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        public void LoadData()
        {
            sensorA_Data = new LinkedList<double>();
            sensorB_Data = new LinkedList<double>();
            // Simulate loading data from a file or database

            
            for (int i = 0; i < 100; i++)
            {
                var reader = readData.SensorA(100.0, 1.0); // Use the instance to call the method
                var reader2 = readData.SensorB(100.0, 1.0); // Use the instance to call the method

                sensorA_Data.AddFirst(((float)reader));
                sensorB_Data.AddFirst(((float)reader2));
            }
        }

        public void DisplayData()
        {
            var dataList = new List<SensorDataPair>();
            var aEnum = sensorA_Data.GetEnumerator();
            var bEnum = sensorB_Data.GetEnumerator();

            while (aEnum.MoveNext() && bEnum.MoveNext())
            {
                dataList.Add(new SensorDataPair
                {
                    SensorA = aEnum.Current,
                    SensorB = bEnum.Current
                });
            }

            ListView1.ItemsSource = dataList;
        }
        public void SelectionSort(LinkedList<double>list)
        {
            int min = 0;
            int max = list.Count;

            for (int i = 0;i < max - 1; i++)
            {
                min = i;
                for (int j = min + 1; j < max; j++)
                {
                    if(list.ElementAt(j)< list.ElementAt(min)){
                        min = j;
                    }
                }
                LinkedListNode<double> currentMin = list.Find(list.ElementAt(min));
                LinkedListNode<double> currentI = list.Find(list.ElementAt(i));

                var temp = currentMin.Value;
                currentMin.Value = currentI.Value;
                currentI.Value = temp;
            }
        }
        public void InsertionSort(LinkedList<double> list)
        {
            int max = list.Count;
            for (int i = 0; i < max - 1; i++)
            {
                for (int j = i + 1; j >0 ; j--)
                {
                    if (list.ElementAt(j - 1) > list.ElementAt(j))
                    {
                        LinkedListNode<double> current = list.Find(list.ElementAt(j));
                    }
                }
            }
        }
        private void DoActionButton_Click(object sender, RoutedEventArgs e)
        {

        }
        public void BinarySearchIterative(LinkedList<double> list, double value)
        {
            int min = 0;
            int max = list.Count - 1;
            while (min <= max)
            {
                int mid = (min + max) / 2;
                if (list.ElementAt(mid) == value)
                {
                    MessageBox.Show($"Value {value} found at index {mid}");
                    return;
                }
                else if (list.ElementAt(mid) < value)
                {
                    min = mid + 1;
                }
                else
                {
                    max = mid - 1;
                }
            }
            MessageBox.Show($"Value {value} not found in the list.");
        }
        public void BinarySearchRecursive(LinkedList<double> list, double value, int min, int max)
        {
            if (min > max)
            {
                MessageBox.Show($"Value {value} not found in the list.");
                return;
            }
            int mid = (min + max) / 2;
            if (list.ElementAt(mid) == value)
            {
                MessageBox.Show($"Value {value} found at index {mid}");
                return;
            }
            else if (list.ElementAt(mid) < value)
            {
                BinarySearchRecursive(list, value, mid + 1, max);
            }
            else
            {
                BinarySearchRecursive(list, value, min, mid - 1);
            }
        }
    }

    public class SensorDataPair
    {
        public double SensorA { get; set; }
        public double SensorB { get; set; }
    }

    
}