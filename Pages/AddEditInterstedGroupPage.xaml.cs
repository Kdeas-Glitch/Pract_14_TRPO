using Pract_12.Data;
using Pract_12.Service;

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

namespace Pract_12.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddEditInterstedGroupPage.xaml
    /// </summary>
    public partial class AddEditInterstedGroupPage : Page
    {

        public InterestGroup InterestGroup { get; set; } = new();
        private InterestGroupService InterestGroupService = new();
        bool isEdit = false;
        private InterestGroup _tempGroup = new();

        public AddEditInterstedGroupPage(InterestGroup interestGroup)
        {
            InitializeComponent();
            if (interestGroup != null)
            {
                InterestGroup = interestGroup;
                isEdit = true;
                _tempGroup.Title = interestGroup.Title;
                _tempGroup.Description = interestGroup.Description;
            }
            DataContext = InterestGroup;
        }


        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(InterestGroup.Title) || string.IsNullOrEmpty(InterestGroup.Description))
            {
                MessageBox.Show("Заполните поля!");
            }
            else if (Validation.GetHasError(titleBox) || Validation.GetHasError(descBox))
            {
                MessageBox.Show("Исправьте ошибки!");
            }
            else
            {
                if (!isEdit) InterestGroupService.Add(InterestGroup);
                InterestGroupService.Commit();
                NavigationService.GoBack();
                //NavigationService.Navigate(new GroupsPage());
            }
        }

        private void Back_Button(object sender, RoutedEventArgs e)
        {
            InterestGroup.Title = _tempGroup.Title;
            InterestGroup.Description = _tempGroup.Description;
            NavigationService.GoBack();
        }
    }
}
