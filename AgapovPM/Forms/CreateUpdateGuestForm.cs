using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AgapovPM.Models;
using AgapovPM.Exceptions;
using System.Text.RegularExpressions;

namespace AgapovPM.Forms
{
    public partial class CreateUpdateGuestForm : Form
    {
        private Guest _guest;

        public CreateUpdateGuestForm()
        {
            InitializeComponent();
            _guest = new Guest();
        }

        public CreateUpdateGuestForm(Guest guest)
        {
            InitializeComponent();
            _guest = guest;
        }

        /// <summary>
        /// PKGH
        /// Проверка введенной пользователем информации. Если допущена ошибка,
        /// сообщить, в каком поле это случилось, и что можно вводить.
        /// </summary>
        private void ValidateGeneral(string userInputText, string field, string messageAboutAllowedSymbols = "поле не должно быть пустым.", string pattern = @"^.+$")
        {
            Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
            bool isValid = regex.IsMatch(userInputText.Trim());
            if (!isValid)
            {
                throw new ValidationException($"{field}: {messageAboutAllowedSymbols}");
            }
        }

        private void CreateUpdateGuestForm_Load(object sender, EventArgs e)
        {

            this.statusTableAdapter.Fill(this.bD_EkzAgapovDataSet.Status);
            this.genderTableAdapter.Fill(this.bD_EkzAgapovDataSet.Gender);


            birthdayDateTimePicker.MaxDate = DateTime.Today;


            if (!_guest.isNew())
            {
                guestBindingSource.DataSource = _guest;

                comboBoxGender.SelectedValue = _guest.GenderId;
                comboBoxStatus.SelectedValue = _guest.StatusId;
            }
            else
            {
                // Если гость новый: делаем комбобоксы изначально пустыми
                comboBoxGender.SelectedIndex = -1;
                comboBoxStatus.SelectedIndex = -1;
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                Validate();
            }
            catch (ValidationException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            FillModelFields();

            if (_guest.isNew())
            {
                Program.context.Guest.Add(_guest);
            }

            DialogResult toBeSaved = MessageBox.Show("Сохранить ?", "Запрос подтверждения",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (toBeSaved == DialogResult.No)
            {
                return;
            }

            try
            {
                Program.context.SaveChanges();
                MessageBox.Show("Данные сохранены", "Успех", MessageBoxButtons.OK,
                MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Validate()
        {
            ValidateGuestName();
            ValidateGender();
            ValidateStatus();
        }

        private void FillModelFields()
        {
            _guest.FullName = fullNameTextBox.Text.Trim();
            _guest.Birthday = birthdayDateTimePicker.Value;
            _guest.GenderId = (int)this.comboBoxGender.SelectedValue;
            _guest.StatusId = (int)this.comboBoxStatus.SelectedValue;
        }

        private void ValidateGuestName()
        {
            ValidateGeneral(fullNameTextBox.Text, "ФИО");
        }

        private void ValidateGender()
        {

            if (comboBoxGender.SelectedIndex == -1)
            {
                throw new ValidationException("Пол: поле не должно быть пустым.");
            }
            ValidateGeneral(comboBoxGender.Text, "Пол");
        }

        private void ValidateStatus()
        {
            if (comboBoxStatus.SelectedIndex == -1)
            {
                throw new ValidationException("Статус: поле не должно быть пустым.");
            }
            ValidateGeneral(comboBoxStatus.Text, "Статус");
        }
    }
}
