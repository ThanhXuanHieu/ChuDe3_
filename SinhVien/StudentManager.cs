using System;
using System.Collections.Generic;
using System.Linq;

namespace SinhVien
{
    /// <summary>
    /// Lớp quản lý sinh viên (QLSinhVien) với các chức năng CRUD
    /// </summary>
    public class StudentManager
    {
        private List<Student> students;
        private FileManager quanLyFile;
        private string duongDanFile;

        public StudentManager(string filePath = "students.txt")
        {
            this.duongDanFile = filePath;
            this.quanLyFile = new FileManager(filePath);
            this.students = new List<Student>();
            TaiDanhSach();
        }

        
        public void TaiDanhSach()
        {
            try
            {
                students = quanLyFile.DocDanhSach();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi tải danh sách sinh viên: {ex.Message}");
            }
        }

       
        public void LuuDanhSach()
        {
            try
            {
                quanLyFile.GhiDanhSach(students);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi lưu danh sách sinh viên: {ex.Message}");
            }
        }

       
        public bool Them(Student student)
        {
            try
            {
                if (student == null || !student.HopLe())
                {
                    return false;
                }

                // Kiểm tra MSSV đã tồn tại chưa
                if (students.Any(s => s.MSSV.Equals(student.MSSV, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new Exception($"MSSV {student.MSSV} đã tồn tại!");
                }

                students.Add(student);
                LuuDanhSach();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi thêm sinh viên: {ex.Message}");
            }
        }

       
        public bool CapNhat(string mssv, Student updatedStudent)
        {
            try
            {
                if (updatedStudent == null || !updatedStudent.HopLe())
                {
                    return false;
                }

                Student existingStudent = students.FirstOrDefault(s => s.MSSV.Equals(mssv, StringComparison.OrdinalIgnoreCase));
                if (existingStudent == null)
                {
                    throw new Exception($"Không tìm thấy sinh viên có MSSV: {mssv}");
                }
                if (!mssv.Equals(updatedStudent.MSSV, StringComparison.OrdinalIgnoreCase))
                {
                    if (students.Any(s => s.MSSV.Equals(updatedStudent.MSSV, StringComparison.OrdinalIgnoreCase) && s != existingStudent))
                    {
                        throw new Exception($"MSSV {updatedStudent.MSSV} đã tồn tại!");
                    }
                }

                // Cập nhật thông tin
                existingStudent.MSSV = updatedStudent.MSSV;
                existingStudent.HoTenLot = updatedStudent.HoTenLot;
                existingStudent.Ten = updatedStudent.Ten;
                existingStudent.Lop = updatedStudent.Lop;
                existingStudent.NgaySinh = updatedStudent.NgaySinh;
                existingStudent.CMND = updatedStudent.CMND;
                existingStudent.SDT = updatedStudent.SDT;
                existingStudent.Email = updatedStudent.Email;

                LuuDanhSach();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi cập nhật sinh viên: {ex.Message}");
            }
        }

        /// <summary>
        /// Xóa sinh viên theo MSSV
        /// </summary>
        /// <param name="mssv">MSSV của sinh viên cần xóa</param>
        /// <returns>True nếu xóa thành công</returns>
        public bool Xoa(string mssv)
        {
            try
            {
                Student student = students.FirstOrDefault(s => s.MSSV.Equals(mssv, StringComparison.OrdinalIgnoreCase));
                if (student == null)
                {
                    throw new Exception($"Không tìm thấy sinh viên có MSSV: {mssv}");
                }

                students.Remove(student);
                LuuDanhSach();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi xóa sinh viên: {ex.Message}");
            }
        }

        /// <summary>
        /// Xóa nhiều sinh viên theo danh sách MSSV
        /// </summary>
        /// <param name="mssvList">Danh sách MSSV cần xóa</param>
        /// <returns>Số lượng sinh viên đã xóa</returns>
        public int XoaNhieu(List<string> mssvList)
        {
            try
            {
                int deletedCount = 0;
                foreach (string mssv in mssvList)
                {
                    if (Xoa(mssv))
                    {
                        deletedCount++;
                    }
                }
                return deletedCount;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi xóa nhiều sinh viên: {ex.Message}");
            }
        }

        /// <summary>
        /// Tìm kiếm sinh viên theo tên
        /// </summary>
        /// <param name="ten">Tên cần tìm</param>
        /// <returns>Danh sách sinh viên tìm được</returns>
        public List<Student> TimTheoTen(string ten)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ten))
                {
                    return new List<Student>();
                }

                return students.Where(s => s.Ten.Contains(ten)).ToList();// StringComparison.OrdinalIgnoreCase)).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi tìm kiếm theo tên: {ex.Message}");
            }
        }

        /// <summary>
        /// Tìm kiếm sinh viên theo lớp
        /// </summary>
        /// <param name="lop">Lớp cần tìm</param>
        /// <returns>Danh sách sinh viên tìm được</returns>
        public List<Student> TimTheoLop(string lop)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(lop))
                {
                    return new List<Student>();
                }

                return students.Where(s => s.Lop.Contains(lop)).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi tìm kiếm theo lớp: {ex.Message}");
            }
        }

        /// <summary>
        /// Tìm kiếm sinh viên theo MSSV
        /// </summary>
        /// <param name="mssv">MSSV cần tìm</param>
        /// <returns>Sinh viên tìm được (null nếu không tìm thấy)</returns>
        public Student TimTheoMSSV(string mssv)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(mssv))
                {
                    return null;
                }

                return students.FirstOrDefault(s => s.MSSV.Equals(mssv, StringComparison.OrdinalIgnoreCase));
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi tìm kiếm theo MSSV: {ex.Message}");
            }
        }

        
        public List<Student> TimKiem(string ten = "", string hotenlot = "", string lop = "", string mssv = "")
        {
            try
            {
                var result = students.AsQueryable();

                if (!string.IsNullOrWhiteSpace(ten))
                {
                    result = result.Where(s => s.Ten.Contains(ten));
                }

                if (!string.IsNullOrWhiteSpace(hotenlot))
                {
                    result = result.Where(s => s.HoTenLot.Contains(hotenlot));
                }

                if (!string.IsNullOrWhiteSpace(lop))
                {
                    result = result.Where(s => s.Lop.Contains(lop));
                }

                if (!string.IsNullOrWhiteSpace(mssv))
                {
                    result = result.Where(s => s.MSSV.Contains(mssv));
                }

                return result.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi tìm kiếm: {ex.Message}");
            }
        }

        
        public List<Student> LayTatCa()
        {
            return new List<Student>(students);
        }

        
        public int DemSoLuong()
        {
            return students.Count;
        }

        
        public bool TonTai(string mssv)
        {
            return students.Any(s => s.MSSV.Equals(mssv, StringComparison.OrdinalIgnoreCase));
        }

        
        public void TaiLai()
        {
            TaiDanhSach();
        }
    }
}
