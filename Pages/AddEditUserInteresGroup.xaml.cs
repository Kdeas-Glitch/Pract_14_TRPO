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
    /// Логика взаимодействия для AddEditUserInteresGroup.xaml
    /// </summary>
    public partial class AddEditUserInteresGroup : Page
    {
        public User User { get; set; }
        public ObservableCollection<InterestGroup> Groups { get; set; }
        private InterestGroupService _interestGroupService = new InterestGroupService();
        public InterestGroup SelectedGroup { get; set; } = new();
        public UserInterestGroup UserGroup { get; set; } = new();
        private UserInterestGroupService _userInterestGroupService = new UserInterestGroupService();
        public ObservableCollection<UserInterestGroup> AllGroups { get; set; } = new();
        public AddEditUserInteresGroup(User user)
        {
            InitializeComponent();
            User = user;
            Groups = _interestGroupService.InterestGroups;
            UserGroup.JoinedAt = DateTime.Now;
            if (User.UserInterestGroups == null)
                User.UserInterestGroups = new();
            AllGroups = User.UserInterestGroups;
            SelectedGroup = Groups[0];
            DataContext = this;
            datePicker.Text = DateTime.Now.ToString();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedGroup != null && !Validation.GetHasError(datePicker))
            {
                for (int i = 0; i < AllGroups.Count; i++)
                {
                    if (AllGroups[i].InterestGroup == SelectedGroup)
                    {
                        MessageBox.Show("Выберите новую группу");
                        return;
                    }
                }

                UserGroup.InterestGroup = SelectedGroup;
                UserGroup.InterestGroupId = SelectedGroup.Id;
                UserGroup.User = User;
                UserGroup.UserId = User.Id;
                _userInterestGroupService.Add(UserGroup);
            }
            else
            {
                MessageBox.Show("Введите корректные данные!");
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
