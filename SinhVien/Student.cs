using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;

namespace SinhVien
{
  
    public class Student
    {
        public string MSSV { get; set; }
        public string HoTenLot { get; set; }
        public string Ten {  get; set; }
        public string Lop { get; set; }
        public DateTime NgaySinh { get; set; }
        public int CMND { get; set; }
        public int SDT { get; set; }
        public string Email { get; set; }
        public List<string> MonHocDK { get; set; } = new List<string>();


        public Student()
        {
            MSSV = "";
            HoTenLot = "";
            Ten = "";
            Lop = "";
            NgaySinh = DateTime.Now;
            CMND = 0;
            SDT = 0;
            Email = "";
            MonHocDK = new List<string>();
        }

        public Student(string mssv, string hoten, string ten, string lop, DateTime ngaySinh, int cmnd, int sdt, string email, List<string> monHocDK)
        {
            MSSV = mssv;
            HoTenLot = hoten;
            Ten = ten;
            Lop = lop;
            NgaySinh = ngaySinh;
            CMND = cmnd;
            SDT = sdt;
            Email = email;
            MonHocDK = monHocDK ?? new List<string>();
        }

      
        public string ToDongFile()
        {
            return $"{MSSV}|{HoTenLot}|{Ten}|{Lop}|{NgaySinh:dd/MM/yyyy}|{CMND}|{SDT}|{Email}|{string.Join(",",MonHocDK)}";
        }

        
        public static Student TuDongFile(string line)
        {
            try
            {
                string[] parts = line.Split('|');
                if (parts.Length >= 9)
                {
                    return new Student(
                        parts[0].Trim(),
                        parts[1].Trim(),
                        parts[2].Trim(),
                        parts[3].Trim(),
                        DateTime.ParseExact(parts[4], "dd/MM/yyyy", CultureInfo.InvariantCulture),
                        int.Parse(parts[5]),
                        int.Parse(parts[6]),
                        parts[7].Trim(),
                        parts[8].Split(',').ToList()
                    ); 
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi đọc dữ liệu sinh viên: {ex.Message}");
            }
            return null;
        }

        
        public bool HopLe()
        {
            return !string.IsNullOrWhiteSpace(MSSV) && 
                   !string.IsNullOrWhiteSpace(Ten) && 
                   !string.IsNullOrWhiteSpace(Lop);
        }
    }
}
