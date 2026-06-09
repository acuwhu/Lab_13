using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Lab_13.DBContext;

namespace Lab_13
{
    public partial class FormAddUsers : Form
    {
        public FormAddUsers()
        {
            InitializeComponent();
        }
        ModelEF model = new ModelEF();
        private void FormAddUsers_Load(object sender, EventArgs e)
        {
            bindingSourceRole.DataSource = model.Roles.ToList();
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            //проверка входных данных
            Regex reg = new Regex(@"^[A-Z0-9._%+-]+@[A-Z0-9.-]+\.[A-Z]{2,6}$",
RegexOptions.IgnoreCase);
            if (!reg.IsMatch(emailTB.Text))
            {
                MessageBox.Show("Почта не соотвествует требованиям!");
                return;
            }
            if (!passTB.Text.Equals(passTB2.Text))
            {
                MessageBox.Show("Пароли не равны!");
                return;
            }
            if (String.IsNullOrWhiteSpace(loginTB.Text) ||
            String.IsNullOrWhiteSpace(passTB.Text) ||
            String.IsNullOrWhiteSpace(firstNameTB.Text) ||
            String.IsNullOrWhiteSpace(secondNameTB.Text)) 
            //PhonemaskedTB.MaskCompleted)
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }
            //Заполнение данных о новом пользователе
            Users users = new Users();
            users.ID = 0;
            users.Login = loginTB.Text;
            users.Password = passTB.Text;
            users.Email = emailTB.Text;
            users.Phone = PhonemaskedTB.Text;
            users.First_Name = firstNameTB.Text;
            users.Second_Name = secondNameTB.Text;
            users.RoleID = (int)roleIDComboBox.SelectedValue;
            users.Gender = maleRadioButton.Checked ? "Мужской" : "Женский";
            try
            {
                //сохранение данных в БД
                model.Users.Add(users);
                model.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            MessageBox.Show("Данные добавленны!");
            Close();

        }

        private void ButtonBack_Click(object sender, EventArgs e)
        {
                Close();
        }

        private void bindingSourceRole_CurrentChanged(object sender, EventArgs e)
        {

        }
    }
}
