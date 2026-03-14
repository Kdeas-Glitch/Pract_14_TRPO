using Pract_12.Data;
using Pract_12.Service;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace Pract_12.Pages
{
    /// <summary>
    /// Логика взаимодействия для GroupInteresPage.xaml
    /// </summary>
    public partial class GroupInteresPage : Page
    {
        public ObservableCollection<InterestGroup> Groups { get; set; }
        public InterestGroup SelectedGroup { get; set; }
        InterestGroupService interestGroupService = new InterestGroupService();
        public ObservableCollection<UserInterestGroup> UsersInGroup { get; set; } = new();
        public GroupInteresPage()
        {
            InitializeComponent();

            Groups = interestGroupService.InterestGroups;
            DataContext = this;
        }

        private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UsersInGroup.Clear();
            if (SelectedGroup != null)
            {
                foreach (UserInterestGroup group in SelectedGroup.UserInterestGroups)
                {
                    UsersInGroup.Add(group);
                }
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditInterstedGroupPage(null));
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedGroup == null)
            {
                MessageBox.Show("Выберите группу");
                return;
            }
            NavigationService.Navigate(new AddEditInterstedGroupPage(SelectedGroup));
        }

        private void Back_Button(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedGroup == null)
            {
                MessageBox.Show("Выберите группу");
                return;
            }
            UsersInGroup.Clear();
            interestGroupService.Remove(SelectedGroup);
        }
    }
}
