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

namespace AgapovPM.Forms
{
    public partial class HistoryForm : Form
    {
        private Guest _guest;
        public HistoryForm(Guest guest)
        {
            InitializeComponent();
            _guest = guest;
            if (_guest != null)
            {
                // Выводим имя в заголовок (Label) на форме
                headerLabel.Text = $"История посещений: {_guest.FullName}";
            }
            LoadHistoryData();
          
        }

        private void historyBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.historyBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.bD_EkzAgapovDataSet);

        }

        private void HistoryForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "bD_EkzAgapovDataSet.Guest". При необходимости она может быть перемещена или удалена.
            this.guestTableAdapter.Fill(this.bD_EkzAgapovDataSet.Guest);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "bD_EkzAgapovDataSet.Hotel". При необходимости она может быть перемещена или удалена.
            this.hotelTableAdapter.Fill(this.bD_EkzAgapovDataSet.Hotel);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "bD_EkzAgapovDataSet.History". При необходимости она может быть перемещена или удалена.
            this.historyTableAdapter.Fill(this.bD_EkzAgapovDataSet.History);

        }

        private void LoadHistoryData()
        {
            // Если гость не передан, прерываем выполнение метода
            if (_guest == null) return;

            using (var db = new Modelka())
            {
                var historyList = db.History
                    // Фильтруем записи истории только для открытого гостя
                    .Where(h => h.GuestId == _guest.IdGuest)

                    // Сортируем поездки по убыванию даты заезда (свежие будут сверху)
                    .OrderByDescending(h => h.CheckIn)

                    // Формируем список свойств для отображения в таблице DataGridView
                    .Select(h => new
                    {
                        // Имя свойства изменено на FullName для точного совпадения с привязкой DataGridView
                        GuestId = h.Guest.FullName,

                        // Название отеля текстом из третьей связанной таблицы
                        HotelName = h.Room.Hotel.HotelName,

                        // Номер, даты и комментарий
                        RoomId = h.RoomId,
                        CheckIn = h.CheckIn,
                        CheckOut = h.CheckOut,
                        Comment = h.Comment
                    }).ToList();

                // Отдаем отфильтрованный и связанный список в таблицу на форме
                historyDataGridView.DataSource = historyList;
            }
        }
    }
    }
    

