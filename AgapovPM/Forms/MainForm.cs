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
using AgapovPM.UserControllss;

namespace AgapovPM.Forms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            ShowGuest();
        }

        private void ShowGuest()
        {
            List<Guest>guests = Program.context.Guest.OrderBy(p =>p.FullName).ToList();

            foreach (Guest guest in guests)
            {
                flowLayoutPanel1.Controls.Add(new UserControlHotelcs(guest));
            } 
        }

        private void buttonNewGuest_Click(object sender, EventArgs e)
        {
            CreateUpdateGuestForm createUpdateGuestForm = new CreateUpdateGuestForm();
            DialogResult guestSaved = createUpdateGuestForm.ShowDialog();

            if (guestSaved == DialogResult.OK)
            {
                RefreshGuest();
            }
        }

        private void ClearPartnerList()
        {
            flowLayoutPanel1.Controls.Clear();
        }
        public void RefreshGuest()
        {
            ClearPartnerList();
            ShowGuest();
        }
    }
}
