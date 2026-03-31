using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1pang
{
    public partial class MainWindow : Window
    {
        // Collection to store data
        public ObservableCollection<Student> Students { get; set; }

        public MainWindow()
        {
            InitializeComponent();

            // Initialize collection
            Students = new ObservableCollection<Student>();

            // Bind to DataGrid
            dataGrid.ItemsSource = Students;
        }

        // SAVE BUTTON
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullname.Text) ||
                string.IsNullOrWhiteSpace(Program.Text) ||
                comboBoxOfficer.SelectedItem == null)
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            // Get selected officer
            string officer = (comboBoxOfficer.SelectedItem as ComboBoxItem)?.Content.ToString();

            // Add to list
            Students.Add(new Student
            {
                Firstname = txtFullname.Text,
                program = Program.Text,
                officer = officer
            });

            // Clear inputs
            txtFullname.Clear();
            Program.Clear();
            comboBoxOfficer.SelectedIndex = -1;
        }

        // DELETE BUTTON
        private void btnDeleteData_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Student selectedStudent)
            {
                Students.Remove(selectedStudent);
                btnDeleteData.IsEnabled = false;
            }
        }

        // ENABLE DELETE BUTTON WHEN SELECTED
        private void dataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            btnDeleteData.IsEnabled = dataGrid.SelectedItem != null;
        }
    }

    // MODEL CLASS
    public class Student
    {
        public string Firstname { get; set; }
        public string program { get; set; }
        public string officer { get; set; }
    }
}