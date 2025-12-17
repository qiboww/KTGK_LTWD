using QLTH_DAL.Models;
using QLTH_BUS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace QLTH_GUI
{
    public partial class Form1 : Form
    {
        private DPService dp = new DPService();
        private TTService tt = new TTService();

        private List<TrangThai> AllTrangThai;

        private bool isAscending = false;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            var listDiaPhuong = dp.GetAll();
            AllTrangThai = tt.GetAll();

            FillTTCombobox(AllTrangThai);
            BindGrid(listDiaPhuong, AllTrangThai);
        }

        private void BindGrid(List<DiaPhuong> listDiaPhuong, List<TrangThai> listTrangThai)
        {
            dgvDiaPhuong.Rows.Clear();

            var trangThaiMap = listTrangThai.ToDictionary(t => t.MaTT, t => t.TenTT);

            foreach (var item in listDiaPhuong)
            {
                int index = dgvDiaPhuong.Rows.Add();
                dgvDiaPhuong.Rows[index].Cells[0].Value = item.MaDP;
                dgvDiaPhuong.Rows[index].Cells[1].Value = item.TenDP;
                dgvDiaPhuong.Rows[index].Cells[2].Value = item.SoCaNhiemMoi;

                if (item.MaTT != 0 && trangThaiMap.ContainsKey(item.MaTT))
                {
                    dgvDiaPhuong.Rows[index].Cells[3].Value = trangThaiMap[item.MaTT];
                }
                else
                {
                    dgvDiaPhuong.Rows[index].Cells[3].Value = "Chưa xác định";
                }
            }
        }

        private void FillTTCombobox(List<TrangThai> listTrangThai)
        {
            this.cmbTrangThai.DataSource = listTrangThai;
            this.cmbTrangThai.DisplayMember = "TenTT";
            this.cmbTrangThai.ValueMember = "MaTT";

            if (cmbTrangThai.Items.Count > 0)
            {
                cmbTrangThai.SelectedIndex = 0;
            }
        }


        private void dgvDiaPhuong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvDiaPhuong.Rows.Count - 1)
            {
                DataGridViewRow row = dgvDiaPhuong.Rows[e.RowIndex];

                txtMDP.Text = row.Cells[0].Value?.ToString() ?? "";
                txtTDP.Text = row.Cells[1].Value?.ToString() ?? "";
                txtSCN.Text = row.Cells[2].Value?.ToString() ?? "0";

                string tenTT = row.Cells[3].Value?.ToString();

                if (!string.IsNullOrEmpty(tenTT))
                {
                    int index = cmbTrangThai.FindStringExact(tenTT);
                    if (index != -1)
                    {
                        cmbTrangThai.SelectedIndex = index;
                    }
                }
                else
                {
                    cmbTrangThai.SelectedIndex = 0;
                }
            }
        }

        private bool ValidateInputForAdd()
        {
            if (string.IsNullOrWhiteSpace(txtMDP.Text) ||
                string.IsNullOrWhiteSpace(txtTDP.Text) ||
                string.IsNullOrWhiteSpace(txtSCN.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (txtMDP.Text.Trim().Length != 3)
            {
                MessageBox.Show("Mã ĐP phải là 3 kí tự.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtSCN.Text, out int soCaNhiem) || soCaNhiem < 0)
            {
                MessageBox.Show("Số ca nhiễm phải là số nguyên không âm (≥ 0).", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!ValidateInputForAdd())
            {
                return;
            }

            string maDP = txtMDP.Text.Trim();
            string tenDP = txtTDP.Text.Trim();
            int soCaNhiem = int.Parse(txtSCN.Text);

            string maTTDuocChonString = cmbTrangThai.SelectedValue?.ToString();

            if (dp.GetDiaPhuongById(maDP) != null)
            {
                MessageBox.Show("Mã Địa Phương này đã tồn tại trong hệ thống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                if (maTTDuocChonString != null && int.TryParse(maTTDuocChonString, out int maTT))
                {
                    DiaPhuong newDP = new DiaPhuong
                    {
                        MaDP = maDP,
                        TenDP = tenDP,
                        SoCaNhiemMoi = soCaNhiem,
                        MaTT = maTT,
                    };

                    dp.Add(newDP);

                    MessageBox.Show("Thêm mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    ResetControls();
                }
                else
                {
                    MessageBox.Show("Lỗi: Không lấy được Mã Trạng Thái hợp lệ.", "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm dữ liệu: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadData()
        {
            var listDiaPhuong = dp.GetAll();
            BindGrid(listDiaPhuong, AllTrangThai);
        }

        private void ResetControls()
        {
            txtMDP.Text = "";
            txtTDP.Text = "";
            txtSCN.Text = "0";

            if (cmbTrangThai.Items.Count > 0)
            {
                cmbTrangThai.SelectedIndex = 0;
            }

            txtMDP.Focus();
        }

        private void btnCapnhat_Click(object sender, EventArgs e)
        {
            string maDP = txtMDP.Text.Trim();

            DiaPhuong dpHienTai = dp.GetDiaPhuongById(maDP);

            if (dpHienTai == null)
            {
                MessageBox.Show("Không tìm thấy thông tin địa phương!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(txtSCN.Text, out int soCaNhiem) || soCaNhiem < 0)
            {
                MessageBox.Show("Số ca nhiễm không hợp lệ.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maTTCuString = dpHienTai.MaTT.ToString();
            string maTTMoiString = cmbTrangThai.SelectedValue?.ToString();

            if (maTTMoiString == null || !int.TryParse(maTTMoiString, out int maTTMoiInt))
            {
                MessageBox.Show("Lỗi: Không lấy được Mã Trạng Thái mới hợp lệ.", "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string tenTTMoi = cmbTrangThai.Text;
            string tenTTCu = tt.GetTenTTByMaTT(maTTCuString);

            bool allowUpdate = true;

            if (maTTCuString != maTTMoiString)
            {
                string message = $"Địa phương có sự thay đổi từ [{tenTTCu}] -> [{tenTTMoi}]?";
                DialogResult result = MessageBox.Show(message, "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    allowUpdate = false;
                }
            }

            if (allowUpdate)
            {
                try
                {
                    dpHienTai.TenDP = txtTDP.Text.Trim();
                    dpHienTai.SoCaNhiemMoi = soCaNhiem;

                    dpHienTai.MaTT = maTTMoiInt;

                    dp.Update(dpHienTai);

                    MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadData();
                    ResetControls();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi cập nhật dữ liệu: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void sắpXếpTheoSốCaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            isAscending = !isAscending;

            var listDiaPhuong = dp.GetAll();

            if (isAscending)
            {
                listDiaPhuong = listDiaPhuong.OrderBy(dp => dp.SoCaNhiemMoi).ToList();
            }
            else
            {
                listDiaPhuong = listDiaPhuong.OrderByDescending(dp => dp.SoCaNhiemMoi).ToList();
            }

            BindGrid(listDiaPhuong, AllTrangThai);
        }

        private void cácĐịaPhươngNhómNguyCơToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}