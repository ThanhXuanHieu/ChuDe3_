using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace SinhVien
{
    public partial class Form1 : Form
    {
        private StudentManager qlSinhVien;
        private List<Student> currentStudents;
        private bool isEditing = false;
        private string currentMSSV = "";
        private ContextMenuStrip ctxMon;
        private ContextMenuStrip ctxGrid;

        public Form1()
        {
            InitializeComponent();
            InitializeStudentManager();
            LoadData();
            SetupEventHandlers();
            KhoiTaoContextMenus();
            ThemCotChonChoGrid();
        }

        private void InitializeStudentManager()
        {
            try
            {
                // Đọc file từ thư mục project (có thể chỉnh sửa trong Solution Explorer)
                string projectPath = Path.GetDirectoryName(Application.StartupPath);
                string parentPath = Path.GetDirectoryName(projectPath);
                string dataPath = Path.Combine(parentPath, "students.txt");
                
                qlSinhVien = new StudentManager(dataPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khởi tạo StudentManager: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadData()
        {
            try
            {
                currentStudents = qlSinhVien.LayTatCa();
                RefreshDataGridView();
                LoadClassComboBox();
                LoadMonHocComboBox(); // Thêm dòng này để tạo sẵn 8 môn học
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMonHocComboBox()
        {
            // Xóa tất cả checkbox hiện tại
            XoaTatCaCheckbox();
            
            // Danh sách 8 môn học cố định
            List<string> tatCaMonHoc = new List<string>
            {
                "Mạng máy tính",
                "Hệ điều hành", 
                "Lập trình CSDL",
                "Lập trình mạng",
                "Đồ án cơ sở",
                "Phương trình NCKH",
                "Lập trình trên thiết bị di động",
                "An toàn và bảo mật thông tin hệ thống"
            };
            
            // Tạo checkbox cho tất cả môn học (chưa tick)
            foreach (string monHoc in tatCaMonHoc)
            {
                ThemMon(monHoc, false); // false = chưa tick
            }
        }

        private void LoadClassComboBox()
        {
            cboLop.Items.Clear();
            cboLop.Items.AddRange(new string[] { "K21-CNTT1", "K21-CNTT2", "K21-CNTT3", "K21-CNTT4", "K21-CNTT5", "K21-CNTT6" });
            
            // Đặt ComboBox có thể nhập text tự do
            cboLop.DropDownStyle = ComboBoxStyle.DropDown;
        }

        private void SetupEventHandlers()
        {
           
            btnTimKiem.Click += BtnTimKiem_Click; 
            btnThemMoi.Click += BtnThemMoi_Click; 
            btnCapNhat.Click += BtnCapNhat_Click; 
            btnThoat.Click += BtnThoat_Click;
            
            btnXoa.Click += BtnXoa_Click;
            btnLoadFile.Click += BtnLoadFile_Click;
            cboFileType.SelectedIndexChanged += CboFileType_SelectedIndexChanged;
            

            dataGridView1.SelectionChanged += DataGridView1_SelectionChanged;
            dataGridView1.CellDoubleClick += DataGridView1_CellDoubleClick;
            dataGridView1.MultiSelect = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            this.Load += Form_Load;
        }

        private void KhoiTaoContextMenus()
        {
            // Context menu for subjects panel
            ctxMon = new ContextMenuStrip();
            var mnuThemMon = new ToolStripMenuItem("Thêm môn...");
            var mnuXoaMonDaChon = new ToolStripMenuItem("Xóa môn đã chọn");
            mnuThemMon.Click += (s, e) => ThemMonQuaDialog();
            mnuXoaMonDaChon.Click += (s, e) => XoaMonDaChon();
            ctxMon.Items.AddRange(new ToolStripItem[] { mnuThemMon, mnuXoaMonDaChon });
            panel1.ContextMenuStrip = ctxMon;

            // Context menu for students grid
            ctxGrid = new ContextMenuStrip();
            var mnuXoaHangDangChon = new ToolStripMenuItem("Xóa hàng đang chọn");
            var mnuXoaSinhVienTick = new ToolStripMenuItem("Xóa các SV đã tick");
            mnuXoaHangDangChon.Click += (s, e) => XoaSinhVienDangChon();
            mnuXoaSinhVienTick.Click += (s, e) => XoaSinhVienDaTick();
            ctxGrid.Items.AddRange(new ToolStripItem[] { mnuXoaHangDangChon, mnuXoaSinhVienTick });
            dataGridView1.ContextMenuStrip = ctxGrid;
        }

        private void ThemCotChonChoGrid()
        {
            // Add checkbox column if not exists
            const string colName = "ColumnChon";
            if (!dataGridView1.Columns.Contains(colName))
            {
                var col = new DataGridViewCheckBoxColumn();
                col.Name = colName;
                col.HeaderText = "Chọn";
                col.Width = 50;
                dataGridView1.Columns.Insert(0, col);
            }
        }

        private void Form_Load(object sender, EventArgs e)
        {
            RefreshDataGridView();
        }

        private void RefreshDataGridView()
        {
            try
            {
                dataGridView1.Rows.Clear();
                foreach (Student student in currentStudents)
                {
                    bool hasCheckCol = dataGridView1.Columns.Count > 0 && dataGridView1.Columns[0].Name == "ColumnChon";
                    if (hasCheckCol)
                    {
                        dataGridView1.Rows.Add(
                            false,
                            student.MSSV,
                            student.HoTenLot,
                            student.Ten,
                            student.NgaySinh.ToString("dd/MM/yyyy"),
                            student.Lop,
                            student.CMND,
                            student.SDT,
                            student.Email
                        ); 
                    }
                    else
                    {
                        dataGridView1.Rows.Add(
                            student.MSSV,
                            student.HoTenLot,
                            student.Ten.Split(' ').LastOrDefault() ?? "",
                            student.NgaySinh.ToString("dd/MM/yyyy"),
                            student.Lop,
                            student.CMND,
                            student.SDT,
                            student.Email
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật DataGridView: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            txtMSSV.Clear();
            txtHoTenLot.Clear();
            txtTen.Clear();
            txtCMND.Clear();
            txtDiaChi.Clear();
            mtxtSDT.Clear();
            dateTimePicker1.Value = DateTime.Now;
            cboLop.SelectedIndex = -1;
            rdNam.Checked = true;
            
            // Clear checkboxes
            cbMangMayTinh.Checked = false;
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            checkBox5.Checked = false;
            checkBox6.Checked = false;
            checkBox7.Checked = false;

            isEditing = false;
            currentMSSV = "";
        }

        private void BtnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                using (var frm = new SearchForm())
                {
                    if (frm.ShowDialog(this) != DialogResult.OK)
                    {
                        return;
                    }

                    // Kiểm tra thông tin tối thiểu để thêm mới
                    if (string.IsNullOrWhiteSpace(frm.MSSV) ||
                        string.IsNullOrWhiteSpace(frm.Ten) ||
                        string.IsNullOrWhiteSpace(frm.Lop))
                    {
                        MessageBox.Show(
                            "Vui lòng nhập đầy đủ MSSV, Tên và Lớp để thêm mới!",
                            "Thiếu thông tin",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    // Tạo sinh viên mới từ thông tin trong SearchForm
                    var newStudent = new Student(
                        frm.MSSV,
                        frm.HoTenLot,
                        frm.Ten,
                        frm.Lop,
                        DateTime.Now,
                        0,
                        0,
                        string.Empty,
                        new List<string>()
                    );

                    // Thêm vào file hiện đang được chọn thông qua StudentManager hiện tại
                    if (qlSinhVien.Them(newStudent))
                    {
                        MessageBox.Show("Đã thêm sinh viên mới vào file đang chọn!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm sinh viên từ biểu mẫu tìm kiếm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                
                MessageBox.Show("Chức năng tìm kiếm sẽ được thêm sau khi tạo các control trong Designer!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tìm kiếm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnShowAll_Click(object sender, EventArgs e)
        {
            try
            {
                

                currentStudents = qlSinhVien.LayTatCa();
                RefreshDataGridView();
                MessageBox.Show($"Hiển thị tất cả {currentStudents.Count} sinh viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi hiển thị tất cả sinh viên: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void BtnThemMoi_Click(object sender, EventArgs e)
        {
            try
            {
                if (isEditing)
                {
                    MessageBox.Show("Đang ở chế độ chỉnh sửa. Vui lòng nhấn 'Cập nhật' hoặc 'Hủy'!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!ValidateInput())
                    return;

                Student newStudent = CreateStudentFromForm();
                
                if (qlSinhVien.Them(newStudent))
                {
                    MessageBox.Show("Thêm sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm sinh viên: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCapNhat_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra có sinh viên nào được chọn không
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn sinh viên cần cập nhật từ danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Lấy MSSV của sinh viên đang chọn
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                string mssv = selectedRow.Cells["ColumnMSSV"].Value?.ToString();
                
                if (string.IsNullOrEmpty(mssv))
                {
                    MessageBox.Show("Không thể xác định sinh viên cần cập nhật!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!ValidateInput())
                    return;

                Student updatedStudent = CreateStudentFromForm();
                
                if (qlSinhVien.CapNhat(mssv, updatedStudent))
                {
                    MessageBox.Show("Cập nhật sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    isEditing = false;
                    currentMSSV = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật sinh viên: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnThoat_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Bạn có chắc chắn muốn thoát chương trình?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn sinh viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                string mssv = selectedRow.Cells["ColumnMSSV"].Value?.ToString();
                string ten = selectedRow.Cells["ColumnTen"].Value?.ToString();

                if (string.IsNullOrEmpty(mssv))
                {
                    MessageBox.Show("Không thể xác định sinh viên cần xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa sinh viên {mssv} - {ten}?", 
                    "Xác nhận xóa", 
                    MessageBoxButtons.YesNo, 
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    if (qlSinhVien.Xoa(mssv))
                    {
                        MessageBox.Show("Xóa sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xóa sinh viên: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLoadFile_Click(object sender, EventArgs e)
        {
            try
            {
                string selectedFile = cboFileType.SelectedItem?.ToString();
                if (string.IsNullOrEmpty(selectedFile))
                {
                    MessageBox.Show("Vui lòng chọn loại file!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Đọc file từ thư mục project
                string projectPath = Path.GetDirectoryName(Application.StartupPath);
                string parentPath = Path.GetDirectoryName(projectPath);
                string dataPath = Path.Combine(parentPath, selectedFile);

                // Tạo StudentManager mới với file được chọn
                qlSinhVien = new StudentManager(dataPath);
                LoadData();
                
                MessageBox.Show($"Đã tải thành công file {selectedFile}!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải file: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CboFileType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string selectedFile = cboFileType.SelectedItem?.ToString();
                if (!string.IsNullOrEmpty(selectedFile))
                {
                    // Đọc file từ thư mục project
                    string projectPath = Path.GetDirectoryName(Application.StartupPath);
                    string parentPath = Path.GetDirectoryName(projectPath);
                    string dataPath = Path.Combine(parentPath, selectedFile);

                    // Tự động load file khi chọn từ ComboBox
                    qlSinhVien = new StudentManager(dataPath);
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải file: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                string mssv = selectedRow.Cells["ColumnMSSV"].Value?.ToString();
                
                if (!string.IsNullOrEmpty(mssv))
                {
                    LoadStudentToForm(mssv);
                }
            }
        }

        private void DataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                string mssv = row.Cells["ColumnMSSV"].Value?.ToString();
                
                if (!string.IsNullOrEmpty(mssv))
                {
                    LoadStudentToForm(mssv);
                    isEditing = true;
                    currentMSSV = mssv;
                }
            }
        }

        private void LoadStudentToForm(string mssv)
        {
            try
            {
                Student student = qlSinhVien.TimTheoMSSV(mssv);
                if (student != null)
                {
                    txtMSSV.Text = student.MSSV;
                    
                    txtHoTenLot.Text = student.HoTenLot;
                    txtTen.Text = student.Ten;
                    
                    txtDiaChi.Text = student.Email;
                    dateTimePicker1.Value = student.NgaySinh;
                    cboLop.Text = student.Lop;
                    txtCMND.Text = student.CMND.ToString();
                    mtxtSDT.Text = student.SDT.ToString("0000000000"); // Format với số 0 đầu
                    
                    HienThiMonHocDaDangKy(student.MonHocDK);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải thông tin sinh viên: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtMSSV.Text))
            {
                MessageBox.Show("Vui lòng nhập MSSV!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMSSV.Focus();
                return false;
            }

            
            string mssv = txtMSSV.Text.Trim();
            if (mssv.Length != 7 || !mssv.All(char.IsDigit))
            {
                MessageBox.Show("MSSV phải gồm 7 chữ số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMSSV.Focus();
                return false;
            }

            // Ràng buộc định dạng: AABBCCC với BB = 10, AA từ năm nhập học dựa vào Lớp
            string lop = cboLop.Text.Trim();
            string nam2ChuSo = LayNamNhapHocTuLop(lop);
            if (string.IsNullOrEmpty(nam2ChuSo))
            {
                MessageBox.Show("Không xác định được năm nhập học từ Lớp. Vui lòng nhập Lớp có chứa 2 chữ số năm (ví dụ: K21-CNTT1).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboLop.Focus();
                return false;
            }

            string aa = mssv.Substring(0, 2);
            string bb = mssv.Substring(2, 2);
            if (aa != nam2ChuSo || bb != "10")
            {
                MessageBox.Show($"MSSV không đúng định dạng AABBCCC. Yêu cầu: AA={nam2ChuSo} (năm từ Lớp), BB=10.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMSSV.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtHoTenLot.Text))
            {
                MessageBox.Show("Vui lòng nhập họ và tên lót!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTenLot.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTen.Text))
            {
                MessageBox.Show("Vui lòng nhập tên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTen.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(cboLop.Text))
            {
                MessageBox.Show("Vui lòng chọn lớp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboLop.Focus();
                return false;
            }

            // CMND: yêu cầu 9 chữ số
            string cmnd = txtCMND.Text.Trim();
            if (string.IsNullOrWhiteSpace(cmnd) || cmnd.Length != 9 || !cmnd.All(char.IsDigit))
            {
                MessageBox.Show("Số CMND phải gồm 9 chữ số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCMND.Focus();
                return false;
            }

            string sdtDigits = new string(mtxtSDT.Text.Where(char.IsDigit).ToArray());
            if (string.IsNullOrWhiteSpace(sdtDigits) || sdtDigits.Length != 10)
            {
                MessageBox.Show("Số điện thoại phải gồm 10 chữ số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                mtxtSDT.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDiaChi.Text))
            {
                MessageBox.Show("Vui lòng nhập địa chỉ liên lạc!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiaChi.Focus();
                return false;
            }

            return true;
        }

        private string LayNamNhapHocTuLop(string lop)
        {
            if (string.IsNullOrWhiteSpace(lop)) return null;
            
            string digits = new string(lop.Where(char.IsDigit).ToArray());
            if (digits.Length >= 2)
            {
                return digits.Substring(0, 2);
            }
            return null;
        }

        private Student CreateStudentFromForm()
        {
            string fullName = txtHoTenLot.Text.Trim() + " " + txtTen.Text.Trim();
            if (string.IsNullOrWhiteSpace(txtHoTenLot.Text))
                fullName = txtTen.Text.Trim();

            // Lấy danh sách môn học đã tick
            List<string> monHocDK = LayMonHocDaTick();

            // Lấy số điện thoại từ MaskedTextBox và loại bỏ ký tự mask
            string sdtText = mtxtSDT.Text.Trim();
            string sdtDigits = new string(sdtText.Where(char.IsDigit).ToArray());

            return new Student(
                txtMSSV.Text.Trim(),
                txtHoTenLot.Text.Trim(), // Sửa: sử dụng HoTenLot trực tiếp
                txtTen.Text.Trim(),
                cboLop.Text.Trim(),
                dateTimePicker1.Value,
                int.Parse(txtCMND.Text.Trim()),
                int.Parse(sdtDigits), 
                txtDiaChi.Text.Trim(),
                monHocDK
            );
        }

        private List<string> LayMonHocDaTick()
        {
            var monHocDK = new List<string>();
            foreach (CheckBox cb in panel1.Controls.OfType<CheckBox>())
            {
                if (cb.Checked && !string.IsNullOrWhiteSpace(cb.Text))
                {
                    monHocDK.Add(cb.Text.Trim());
                }
            }
            return monHocDK;
        }

        private void ThemMonQuaDialog()
        {
            string mon = HienThiNhap("Nhập tên môn học:");
            if (!string.IsNullOrWhiteSpace(mon))
            {
                ThemMon(mon.Trim());
            }
        }

        private void HienThiMonHocDaDangKy(List<string> monHocDK)
        {
            
            foreach (CheckBox cb in panel1.Controls.OfType<CheckBox>())
            {
                if (!string.IsNullOrWhiteSpace(cb.Text))
                {
                    cb.Checked = monHocDK.Contains(cb.Text.Trim());
                }
            }
        }

        private void XoaTatCaCheckbox()
        {
            var toRemove = panel1.Controls.OfType<CheckBox>().ToList();
            foreach (var cb in toRemove)
            {
                panel1.Controls.Remove(cb);
                cb.Dispose();
            }
        }

        private void ThemMon(string tenMon, bool daTick = false)
        {
            var cb = new CheckBox();
            cb.AutoSize = true;
            cb.Text = tenMon;
            cb.Checked = daTick;
            
            
            int checkboxCount = panel1.Controls.OfType<CheckBox>().Count();
            int colWidth = panel1.Width / 2; 
            int rowHeight = 25; 
            
            if (checkboxCount < 4) 
            {
                cb.Left = 6;
                cb.Top = 4 + (checkboxCount * rowHeight);
            }
            else 
            {
                cb.Left = colWidth + 6;
                cb.Top = 4 + ((checkboxCount - 4) * rowHeight);
            }
            
            panel1.Controls.Add(cb);
        }

        private void XoaMonDaChon()
        {
            var toRemove = panel1.Controls.OfType<CheckBox>().Where(c => c.Checked).ToList();
            foreach (var cb in toRemove)
            {
                panel1.Controls.Remove(cb);
                cb.Dispose();
            }
        }

        private void XoaSinhVienDangChon()
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một sinh viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Xóa các sinh viên đang chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                foreach (DataGridViewRow row in dataGridView1.SelectedRows)
                {
                    string mssv = row.Cells["ColumnMSSV"].Value?.ToString();
                    if (!string.IsNullOrWhiteSpace(mssv))
                    {
                        qlSinhVien.Xoa(mssv);
                    }
                }
                LoadData();
            }
        }

        private void XoaSinhVienDaTick()
        {
            const string colName = "ColumnChon";
            if (!dataGridView1.Columns.Contains(colName))
            {
                return;
            }
            var mssvs = new List<string>();
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                bool tick = false;
                var cell = row.Cells[colName] as DataGridViewCheckBoxCell;
                if (cell != null && cell.Value is bool b && b)
                {
                    tick = true;
                }
                if (tick)
                {
                    string mssv = row.Cells["ColumnMSSV"].Value?.ToString();
                    if (!string.IsNullOrWhiteSpace(mssv))
                    {
                        mssvs.Add(mssv);
                    }
                }
            }
            if (mssvs.Count == 0)
            {
                MessageBox.Show("Chưa tick sinh viên nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show($"Xóa {mssvs.Count} sinh viên đã tick?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                foreach (var id in mssvs)
                {
                    qlSinhVien.Xoa(id);
                }
                LoadData();
            }
        }

        private string HienThiNhap(string title)
        {
            using (var form = new Form())
            using (var txt = new TextBox())
            using (var btnOk = new Button())
            using (var btnCancel = new Button())
            using (var lbl = new Label())
            {
                form.Text = title;
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.StartPosition = FormStartPosition.CenterParent;
                form.MinimizeBox = false;
                form.MaximizeBox = false;
                form.ClientSize = new Size(350, 120);

                lbl.Text = title;
                lbl.AutoSize = true;
                lbl.Location = new Point(12, 12);

                txt.Location = new Point(15, 35);
                txt.Width = 320;

                btnOk.Text = "OK";
                btnOk.DialogResult = DialogResult.OK;
                btnOk.Location = new Point(179, 75);
                btnCancel.Text = "Hủy";
                btnCancel.DialogResult = DialogResult.Cancel;
                btnCancel.Location = new Point(260, 75);

                form.Controls.Add(lbl);
                form.Controls.Add(txt);
                form.Controls.Add(btnOk);
                form.Controls.Add(btnCancel);
                form.AcceptButton = btnOk;
                form.CancelButton = btnCancel;

                return form.ShowDialog(this) == DialogResult.OK ? txt.Text : null;
            }
        }

        private void btn_TimKiem_Click(object sender, EventArgs e)
        {
            // Tái sử dụng cùng một luồng xử lý với nút Tìm kiếm chính
            BtnTimKiem_Click(sender, e);
        }

        
    }
}
