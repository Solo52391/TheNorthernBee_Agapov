using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AgapovPM.Forms;
using AgapovPM.Models;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace AgapovPM.UserControllss
{
    public partial class UserControlHotelcs : UserControl
    {
        private Guest _guest;
        public UserControlHotelcs(Guest guest)
        {
            InitializeComponent();
            _guest = guest;
            SetLabeTextlValues();
        }

        private void SetLabeTextlValues()
        {
            fullName.Text =$"ФИО: { _guest.FullName}";
            birthday.Text =$"Дата рождения: {_guest.Birthday.ToShortDateString()}";
            gender.Text =$"Пол: { _guest.Gender.GenderName}";
            status.Text = $"Статус: {_guest.Status.StatusName}";
            visitCount.Text = $"Сколько раз останавливался: {_guest.History.Count()}";
        }

        private void buttonHistory_Click(object sender, EventArgs e)
        {
            HistoryForm historyForm = new HistoryForm(_guest);
            historyForm.ShowDialog();
        }

        private void UserControlHotelcs_Click(object sender, EventArgs e)
        {
            CreateUpdateGuestForm createUpdateGuestForm = new CreateUpdateGuestForm(_guest);
            DialogResult guestSaved = createUpdateGuestForm.ShowDialog();


            if (guestSaved == DialogResult.OK)
            {
                MainForm mainForm = this.FindForm() as MainForm;

                if (mainForm != null)
                {
                    mainForm.RefreshGuest();
                }
            }
        }

        private void UserControlHotelcs_Load(object sender, EventArgs e)
        {

        }
    }
}
