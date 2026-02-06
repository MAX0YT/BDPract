using BDPract.Models;
using BDPract.Services;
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

namespace BDPract.Pages
{
    /// <summary>
    /// Логика взаимодействия для CreateClient.xaml
    /// </summary>
    public partial class CreateClient : Page
    {
        private JawPractContext _db;
        private User _user;
        private bool _isTriedValidate;
        //private string _phoneDigits;
        public CreateClient(User user)
        {
            _isTriedValidate = false;
            _db = Helper.GetContext();
            _user = user;
            InitializeComponent();
        }

        private void txtbPhone_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_isTriedValidate)
                Validate();
            txtbPhone.Text = PhoneFormat(txtbPhone.Text);
            txtbPhone.CaretIndex = txtbPhone.Text.Length;
        }

        private void txtbSurname_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (_isTriedValidate)
                Validate();
        }

        private void txtbName_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (_isTriedValidate)
                Validate();
        }

        private void txtbPatronymic_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (_isTriedValidate)
                Validate();
        }

        private void txtbEmail_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (_isTriedValidate)
                Validate();
        }

        private void btnCreateClient_Click(object sender, RoutedEventArgs e)
        {
            if (Validate())
            {
                int id = _db.Clients.ToList().OrderBy(cl => cl.ClientId).Last().ClientId + 1;
                string phone = txtbPhone.Text;
                string surname = txtbSurname.Text;
                string name = txtbName.Text;
                string patronymic = (txtbPatronymic.Text == "") ? null : txtbPatronymic.Text;
                string email = (txtbEmail.Text == "") ? null : txtbEmail.Text;
                try
                {
                    Models.Client client = new Models.Client
                    {
                        ClientId = id,
                        Surname = surname,
                        Name = name,
                        Patronymic = patronymic,
                        Phone = phone,
                        Email = email,
                    };
                    _db.Clients.Add(client);
                    _db.SaveChanges();
                    MessageBox.Show("Клиент успешно добавлен","Успех",MessageBoxButton.OK,MessageBoxImage.Information);
                    NavigationService.GoBack();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при создании пользователя: {ex.Message}","Ошибка",MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        private string PhoneFormat(string str)
        {
            string formatedString = "";
            string stringDigits = new string(str.Where(char.IsDigit).ToArray());
            if (stringDigits == "")
                return "";
            if (stringDigits[0] == '7' ||  stringDigits[0] == '8')
            {
                if (stringDigits[0] == '7')
                    formatedString += "+7";
                else
                    formatedString += "8";

                if (stringDigits.Length > 1)
                    formatedString += "-";
                for (int i = 1; i < stringDigits.Length && i < 4; i++)
                    formatedString += stringDigits[i];

                if (stringDigits.Length > 4)
                    formatedString += "-";
                for (int i = 4; i < stringDigits.Length && i < 7; i++)
                    formatedString += stringDigits[i];

                if (stringDigits.Length > 7)
                    formatedString += "-";
                for (int i = 7; i < stringDigits.Length && i < 9; i++)
                    formatedString += stringDigits[i];

                if (stringDigits.Length > 9)
                    formatedString += "-";
                for (int i = 9; i < stringDigits.Length && i < 11; i++)
                    formatedString += stringDigits[i];
            }
            return formatedString;
        }
        private string PhoneFormat(string str, out bool isFull)
        {
            isFull = false;
            string formatedString = "";
            string stringDigits = new string(str.Where(char.IsDigit).ToArray());
            if (stringDigits == "")
                return "";
            if (stringDigits[0] == '7' || stringDigits[0] == '8')
            {
                if (stringDigits[0] == '7')
                    formatedString += "+7";
                else
                    formatedString += "8";

                if (stringDigits.Length > 1)
                    formatedString += "-";
                for (int i = 1; i < stringDigits.Length && i < 4; i++)
                    formatedString += stringDigits[i];

                if (stringDigits.Length > 4)
                    formatedString += "-";
                for (int i = 4; i < stringDigits.Length && i < 7; i++)
                    formatedString += stringDigits[i];

                if (stringDigits.Length > 7)
                    formatedString += "-";
                for (int i = 7; i < stringDigits.Length && i < 9; i++)
                    formatedString += stringDigits[i];

                if (stringDigits.Length > 9)
                    formatedString += "-";
                for (int i = 9; i < stringDigits.Length && i < 11; i++)
                    formatedString += stringDigits[i];
            }
            isFull = stringDigits.Length >= 11;
            return formatedString;
        }
        private void txtbPhone_GotFocus(object sender, RoutedEventArgs e)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                txtbPhone.CaretIndex = txtbPhone.Text.Length;
            }), System.Windows.Threading.DispatcherPriority.Input);
        }
        private bool Validate()
        {
            string warnings = "";
            _isTriedValidate = true;
            bool isValidated = true;
            bool phoneIsFull;
            string phone = PhoneFormat(txtbPhone.Text, out phoneIsFull);
            if (txtbPhone.Text == "")
            {
                isValidated = false;
                warnings += "Введите номер телефона\n";
            }
            else if (!phoneIsFull)
            {
                isValidated = false;
                warnings += "Введите весь номер телефона\n";
            }
            if (txtbSurname.Text == "")
            {
                isValidated = false;
                warnings += "Введите фамилию\n";
            }
            else if (txtbSurname.Text.Length > 50)
            {
                isValidated = false;
                warnings += "Фамилия слишком большая\n";
            }
            if (txtbName.Text == "")
            {
                isValidated = false;
                warnings += "Введите имя\n";
            }
            else if (txtbName.Text.Length > 50)
            {
                isValidated = false;
                warnings += "Имя слишком большое\n";
            }
            if (txtbPatronymic.Text.Length > 50)
            {
                isValidated = false;
                warnings += "Отчество слишком большое\n";
            }
            if (txtbEmail.Text.Length > 100)
            {
                isValidated = false;
                warnings += "Почта слишком большая\n";
            }
            txtWarnings.Text = warnings;
            return isValidated;
        }
    }
}
