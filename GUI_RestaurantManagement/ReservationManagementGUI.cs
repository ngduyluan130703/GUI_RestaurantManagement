using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DAL_RestaurantManagement;

namespace GUI_RestaurantManagement
{
    public partial class ReservationManagementGUI : Form
    {
        Buffet_Restaurant_ManagementDataContext db = new Buffet_Restaurant_ManagementDataContext();
        ReservationDAL reservationDAL = new ReservationDAL();

        DataUtil util = new DataUtil();
        MainMenu_ForAdminGUI forAdminGUI;
        MainMenuGUI forEmployeeGUI;
        int rowIndex = -1;

        public ReservationManagementGUI(MainMenu_ForAdminGUI form)
        {
            InitializeComponent();
            forAdminGUI = form;
            loadAllReservations();
            dgvAccount.AllowUserToAddRows = false;
            dgvAccount.ReadOnly = true;
            comboBox1.SelectedItem = 0;
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        public ReservationManagementGUI(MainMenuGUI form)
        {
            InitializeComponent();
            forEmployeeGUI = form;
            loadAllReservations();
            setUpController();
            dgvAccount.AllowUserToAddRows = false;
            dgvAccount.ReadOnly = true;
            comboBox1.SelectedItem = 0;
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        void setUpController()
        {
            btnAdd.Enabled = false;
            btnDelete.Enabled = false;
        }

        void loadAllReservations()
        {
            DataTable data = util.ConvertToDataTable(reservationDAL.getAllReservations());
            data.Columns[0].ColumnName = "Mã đặt bàn";
            data.Columns[1].ColumnName = "Số điện thoại";
            data.Columns[2].ColumnName = "Số lượng khách";
            data.Columns[3].ColumnName = "Yêu cầu";
            data.Columns[4].ColumnName = "Thời gian check-in";
            data.Columns[5].ColumnName = "Ngày gửi phiếu đặt";
            data.Columns[6].ColumnName = "Trạng thái";
            dgvAccount.DataSource = data;

        }

        void loadWaitingReservations()
        {
            DataTable data = util.ConvertToDataTable(reservationDAL.getWaitingReservations());
            data.Columns[0].ColumnName = "Mã đặt bàn";
            data.Columns[1].ColumnName = "Số điện thoại";
            data.Columns[2].ColumnName = "Số lượng khách";
            data.Columns[3].ColumnName = "Yêu cầu";
            data.Columns[4].ColumnName = "Thời gian check-in";
            data.Columns[5].ColumnName = "Ngày gửi phiếu đặt";
            data.Columns[6].ColumnName = "Trạng thái";
            dgvAccount.DataSource = data;

        }
        void loadConfirmedReservations()
        {
            DataTable data = util.ConvertToDataTable(reservationDAL.getConfirmedReservations());
            data.Columns[0].ColumnName = "Mã đặt bàn";
            data.Columns[1].ColumnName = "Số điện thoại";
            data.Columns[2].ColumnName = "Số lượng khách";
            data.Columns[3].ColumnName = "Yêu cầu";
            data.Columns[4].ColumnName = "Thời gian check-in";
            data.Columns[5].ColumnName = "Ngày gửi phiếu đặt";
            data.Columns[6].ColumnName = "Trạng thái";
            dgvAccount.DataSource = data;

        }
        void loadCanceledReservations()
        {
            DataTable data = util.ConvertToDataTable(reservationDAL.getCanceledReservations());
            data.Columns[0].ColumnName = "Mã đặt bàn";
            data.Columns[1].ColumnName = "Số điện thoại";
            data.Columns[2].ColumnName = "Số lượng khách";
            data.Columns[3].ColumnName = "Yêu cầu";
            data.Columns[4].ColumnName = "Thời gian check-in";
            data.Columns[5].ColumnName = "Ngày gửi phiếu đặt";
            data.Columns[6].ColumnName = "Trạng thái";
            dgvAccount.DataSource = data;

        }
        void loadNoShowReservations()
        {
            DataTable data = util.ConvertToDataTable(reservationDAL.getNoShowReservations());
            data.Columns[0].ColumnName = "Mã đặt bàn";
            data.Columns[1].ColumnName = "Số điện thoại";
            data.Columns[2].ColumnName = "Số lượng khách";
            data.Columns[3].ColumnName = "Yêu cầu";
            data.Columns[4].ColumnName = "Thời gian check-in";
            data.Columns[5].ColumnName = "Ngày gửi phiếu đặt";
            data.Columns[6].ColumnName = "Trạng thái";
            dgvAccount.DataSource = data;

        }
        void loadShowedUpReservations()
        {
            DataTable data = util.ConvertToDataTable(reservationDAL.getShowedUpReservations());
            data.Columns[0].ColumnName = "Mã đặt bàn";
            data.Columns[1].ColumnName = "Số điện thoại";
            data.Columns[2].ColumnName = "Số lượng khách";
            data.Columns[3].ColumnName = "Yêu cầu";
            data.Columns[4].ColumnName = "Thời gian check-in";
            data.Columns[5].ColumnName = "Ngày gửi phiếu đặt";
            data.Columns[6].ColumnName = "Trạng thái";
            dgvAccount.DataSource = data;

        }

        void filterReservations(int i)
        {
            if (i == 0)
            {
                loadAllReservations();
                return;
            }
            if (i == 1)
            {
                loadWaitingReservations();
                return;
            }
            if (i == 2)
            {
                loadConfirmedReservations();
                return;
            }
            if (i == 3)
            {
                loadCanceledReservations();
                return;
            }
            if (i == 4)
            {
                loadNoShowReservations();
                return;
            }
            if (i == 5)
            {
                loadShowedUpReservations();
                return;
            }
            DataTable data = util.ConvertToDataTable(reservationDAL.getAllReservations());
            data.Columns[0].ColumnName = "Mã đặt bàn";
            data.Columns[1].ColumnName = "Số điện thoại";
            data.Columns[2].ColumnName = "Số lượng khách";
            data.Columns[3].ColumnName = "Yêu cầu";
            data.Columns[4].ColumnName = "Thời gian check-in";
            data.Columns[5].ColumnName = "Ngày gửi phiếu đặt";
            data.Columns[6].ColumnName = "Trạng thái";
            dgvAccount.DataSource = data;

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if(rowIndex != -1)
            {
                string idReservation = dgvAccount.Rows[rowIndex].Cells[0].Value.ToString();
                if (reservationDAL.updateReservation("Confirmed", idReservation))
                    MessageBox.Show("Xác nhận lịch thành công!");
            }
        }

        private void dgvAccount_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            rowIndex = e.RowIndex;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (rowIndex != -1)
            {
                string idReservation = dgvAccount.Rows[rowIndex].Cells[0].Value.ToString();
                if (reservationDAL.updateReservation("Canceled", idReservation))
                    MessageBox.Show("Hủy lịch thành công!");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DateTime date = dateTimePicker1.Value;
            string pnumber = textBox1.Text;
            DataTable data = util.ConvertToDataTable(reservationDAL.GetReservationsWithPhoneNumberAndDate(date, pnumber));
            data.Columns[0].ColumnName = "Mã đặt bàn";
            data.Columns[1].ColumnName = "Số điện thoại";
            data.Columns[2].ColumnName = "Số lượng khách";
            data.Columns[3].ColumnName = "Yêu cầu";
            data.Columns[4].ColumnName = "Thời gian check-in";
            data.Columns[5].ColumnName = "Ngày gửi phiếu đặt";
            data.Columns[6].ColumnName = "Trạng thái";
            dgvAccount.DataSource = data;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if(forAdminGUI != null)
            {
                forAdminGUI.Show();
                Close();
            }
            if (forEmployeeGUI != null)
            {
                forEmployeeGUI.Show();
                Close();
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            loadAllReservations();
        }

        private void dgvAccount_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            string pnumber = dgvAccount.Rows[rowIndex].Cells[1].Value.ToString();
            string message = "Các bàn đã đặt: \n";
            List<_Table> list = reservationDAL.getReservationsTableList(pnumber);
            if(list != null)
            {
                foreach (_Table table in list)
                {
                    message += table.id_table + "\n";
                }
                MessageBox.Show(message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if(rowIndex != -1)
            {
                string resId = dgvAccount.Rows[rowIndex].Cells[0].Value.ToString();
                reservationDAL.updateReservation("NoShow", resId);
                loadAllReservations();
            }
            else
                MessageBox.Show("Vui lòng chọn lịch để cập nhật");
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int i = comboBox1.SelectedIndex;
            filterReservations(i);
        }
    }
}
