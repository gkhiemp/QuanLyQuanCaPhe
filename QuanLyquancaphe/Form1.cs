using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyquancaphe
{
    public partial class Form1 : Form
    {
        private int maMonDangChon = -1; // Lưu mã món đang chọn
        private string locDanhMuc = "Tất cả"; // Lưu danh mục đang lọc
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadDanhMuc();
            LoadDanhSachMon();
            CapNhatThongKe();
        }
        // Load danh mục vào ComboBox
        private void LoadDanhMuc()
        {
            try
            {
                SqlConnection con = DatabaseHelper.GetConnection();
                con.Open();
                string query = @"SELECT CategoryID, CategoryName 
                                 FROM DanhMuc"; // ← thêm CategoryID
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cboDanhMuc.DataSource = dt;
                cboDanhMuc.DisplayMember = "CategoryName";
                cboDanhMuc.ValueMember = "CategoryID"; // ← thêm dòng này
                cboDanhMuc.SelectedIndex = -1;
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load danh mục: " + ex.Message);
            }
        }

        // Load danh sách món vào panel trái
        private void LoadDanhSachMon()
        {
            try
            {
                pnlDanhSach.Controls.Clear();
                SqlConnection con = DatabaseHelper.GetConnection();
                con.Open();

                string query = @"SELECT mn.MenuItemID, mn.ItemName, mn.UnitPrice, d.CategoryName, mn.ItemStatus 
                        FROM Menu mn 
                        JOIN DanhMuc d ON mn.CategoryID = d.CategoryID";

                if (locDanhMuc != "Tất cả")
                    query += " WHERE d.CategoryName = N'" + locDanhMuc + "'";

                if (!string.IsNullOrEmpty(txtTimKiem.Text.Trim()))
                    query += (locDanhMuc != "Tất cả" ? " AND" : " WHERE") +
                             " mn.ItemName LIKE N'%" + txtTimKiem.Text.Trim() + "%'";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                con.Close();

                int y = 5;
                foreach (DataRow row in dt.Rows)
                {
                    Panel card = new Panel();
                    card.Size = new Size(pnlDanhSach.Width - 20, 60);
                    card.Location = new Point(5, y);
                    card.BorderStyle = BorderStyle.FixedSingle;
                    card.Tag = row["MenuItemID"];
                    card.Cursor = Cursors.Hand;

                    Label lblTen = new Label();
                    lblTen.Text = row["ItemName"].ToString();
                    lblTen.Location = new Point(5, 5);
                    lblTen.AutoSize = true;
                    lblTen.Font = new Font("Arial", 10, FontStyle.Bold);
                    lblTen.Tag = row["MenuItemID"];

                    Label lblDanhMuc = new Label();
                    lblDanhMuc.Text = row["CategoryName"].ToString();
                    lblDanhMuc.Location = new Point(5, 30);
                    lblDanhMuc.AutoSize = true;
                    lblDanhMuc.ForeColor = Color.Gray;
                    lblDanhMuc.Tag = row["MenuItemID"];

                    Label lblGia = new Label();
                    lblGia.Text = string.Format("{0:N0}đ", row["UnitPrice"]);
                    lblGia.Location = new Point(pnlDanhSach.Width - 100, 20);
                    lblGia.AutoSize = true;
                    lblGia.Tag = row["MenuItemID"];

                    card.Controls.Add(lblTen);
                    card.Controls.Add(lblDanhMuc);
                    card.Controls.Add(lblGia);

                    // Sự kiện click vào card
                    card.Click += Card_Click;
                    lblTen.Click += Card_Click;
                    lblDanhMuc.Click += Card_Click;
                    lblGia.Click += Card_Click;

                    pnlDanhSach.Controls.Add(card);
                    y += 65;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load danh sách: " + ex.Message);
            }
        }

        // Cập nhật số đếm còn bán / hết hàng
        private void CapNhatThongKe()
        {
            try
            {
                SqlConnection con = DatabaseHelper.GetConnection();
                con.Open();

                string q1 = "SELECT COUNT(*) FROM Menu WHERE ItemStatus = N'Còn bán'";
                SqlCommand cmd1 = new SqlCommand(q1, con);
                lblConBan.Text = cmd1.ExecuteScalar().ToString();

                string q2 = "SELECT COUNT(*) FROM Menu WHERE ItemStatus = N'Hết hàng'";
                SqlCommand cmd2 = new SqlCommand(q2, con);
                lblHetHang.Text = cmd2.ExecuteScalar().ToString();

                string q3 = "SELECT COUNT(*) FROM Menu";
                SqlCommand cmd3 = new SqlCommand(q3, con);
                lblTongCong.Text = "Tổng cộng: " + cmd3.ExecuteScalar().ToString();

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thống kê: " + ex.Message);
            }
        }
        private void Card_Click(object sender, EventArgs e)
        {
            // Lấy MaMon từ Tag
            Control ctrl = sender as Control;
            if (ctrl == null) return;

            int maMon = 0;
            if (ctrl is Panel)
                maMon = (int)ctrl.Tag;
            else
                maMon = (int)ctrl.Tag;

            maMonDangChon = maMon;

            // Load thông tin món lên form bên phải
            try
            {
                SqlConnection con = DatabaseHelper.GetConnection();
                con.Open();

                string query = @"SELECT mn.ItemName, mn.UnitPrice, mn.ItemDescription, mn.ItemStatus, 
                                d.CategoryName
                         FROM Menu mn 
                         JOIN DanhMuc d ON mn.CategoryID = d.CategoryID
                         WHERE mn.MenuItemID = " + maMon;

                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    txtTenMon.Text = dr["ItemName"].ToString();
                    txtGiaBan.Text = dr["UnitPrice"].ToString();
                    txtMoTa.Text = dr["ItemDescription"].ToString();
                    cboDanhMuc.Text = dr["CategoryName"].ToString();
                }

                dr.Close();
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load món: " + ex.Message);
            }
        }
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void panel7_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        

        private void btnThemMon_Click(object sender, EventArgs e)
        {
            // Validate
            if (string.IsNullOrEmpty(txtTenMon.Text))
            {
                MessageBox.Show("Vui lòng nhập tên món!");
                return;
            }
            if (string.IsNullOrEmpty(txtGiaBan.Text))
            {
                MessageBox.Show("Vui lòng nhập giá bán!");
                return;
            }
            if (cboDanhMuc.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn danh mục!");
                return;
            }

            try
            {
                SqlConnection con = DatabaseHelper.GetConnection();
                con.Open();
                string query = @"INSERT INTO Menu (ItemName, UnitPrice, CategoryID, ItemDescription, ItemStatus) 
                        VALUES (@ten, @gia, @dm, @mota, N'Còn bán')";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ten", txtTenMon.Text.Trim());
                cmd.Parameters.AddWithValue("@gia", decimal.Parse(txtGiaBan.Text));
                cmd.Parameters.AddWithValue("@dm", cboDanhMuc.SelectedValue);
                cmd.Parameters.AddWithValue("@mota", txtMoTa.Text.Trim());
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Thêm món thành công!");
                LamMoiForm();
                LoadDanhSachMon();
                CapNhatThongKe();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnXoaMon_Click(object sender, EventArgs e)
        {
            if (maMonDangChon == -1)
            {
                MessageBox.Show("Vui lòng chọn món cần xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa món này?", "Xác nhận",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    SqlConnection con = DatabaseHelper.GetConnection();
                    con.Open();
                    string query = "DELETE FROM Menu WHERE MenuItemID = @ma";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@ma", maMonDangChon);
                    cmd.ExecuteNonQuery();
                    con.Close();

                    MessageBox.Show("Xóa món thành công!");
                    LamMoiForm();
                    LoadDanhSachMon();
                    CapNhatThongKe();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        private void LamMoiForm()
        {
            txtTenMon.Text = "";
            txtGiaBan.Text = "";
            txtMoTa.Text = "";
            cboDanhMuc.SelectedIndex = -1;
            maMonDangChon = -1;
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            LoadDanhSachMon();
        }

        private void btnTatCa_Click(object sender, EventArgs e)
        {
            locDanhMuc = "Tất cả";
            LoadDanhSachMon();
        }

        private void btnCaPhe_Click(object sender, EventArgs e)
        {
            locDanhMuc = "Cà phê";
            LoadDanhSachMon();
        }

        private void btnTra_Click(object sender, EventArgs e)
        {
            locDanhMuc = "Trà";
            LoadDanhSachMon();
        }

        private void btnNuocEp_Click(object sender, EventArgs e)
        {
            locDanhMuc = "Nước ép";
            LoadDanhSachMon();
        }

        private void btnConBan_Click(object sender, EventArgs e)
        {
            CapNhatTrangThai("Còn bán");
        }

        private void btnHetHang_Click(object sender, EventArgs e)
        {
            CapNhatTrangThai("Hết hàng");
        }

        private void CapNhatTrangThai(string trangThai)
        {
            if (maMonDangChon == -1)
            {
                MessageBox.Show("Vui lòng chọn món!");
                return;
            }
            try
            {
                SqlConnection con = DatabaseHelper.GetConnection();
                con.Open();
                string query = "UPDATE Menu SET ItemStatus = @tt WHERE MenuItemID = @ma";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@tt", trangThai);
                cmd.Parameters.AddWithValue("@ma", maMonDangChon);
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Cập nhật thành công!");
                LoadDanhSachMon();
                CapNhatThongKe();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void label27_Click(object sender, EventArgs e)
        {

        }
    }
}
