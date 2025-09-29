using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using System.Web.Script.Serialization;

namespace SinhVien
{
  
    public class FileManager
    {
        private string filePath;

        public FileManager(string filePath)
        {
            this.filePath = filePath;
        }
 
        public List<Student> DocDanhSach()
        {
            List<Student> students = new List<Student>();

            try
            {
                if (!File.Exists(filePath))
                {
                    
                    File.Create(filePath).Close();
                    return students;
                }

                string ext = Path.GetExtension(filePath).ToLowerInvariant();
                if (ext == ".txt")
                {
                    string[] lines = File.ReadAllLines(filePath);
                    foreach (string line in lines)
                    {
                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            Student student = Student.TuDongFile(line);
                            if (student != null)
                            {
                                students.Add(student);
                            }
                        }
                    }
                }
                else if (ext == ".xml")
                {
                    XDocument doc = XDocument.Load(filePath);
                    students = doc.Root.Elements("student").Select(x => new Student(
                        (string)x.Element("mssv") ?? "",
                        (string)x.Element("hotenlot") ?? "",
                        (string)x.Element("ten") ?? "",
                        (string)x.Element("lop") ?? "",
                        DateTime.ParseExact((string)x.Element("ngaysinh") ?? "01/01/2000", "dd/MM/yyyy", null),
                        int.Parse((string)x.Element("cmnd") ?? "0"),
                        int.Parse((string)x.Element("sdt") ?? "0"),
                        (string)x.Element("email") ?? "",
                        ((string)x.Element("monhocdk") ?? "").Split(',').Where(s => !string.IsNullOrWhiteSpace(s)).ToList()
                    )).ToList();
                }
                else if (ext == ".json")
                {
                    string json = File.ReadAllText(filePath);
                    var serializer = new JavaScriptSerializer();
                    var jsonStudents = serializer.Deserialize<List<dynamic>>(json) ?? new List<dynamic>();
                    
                    foreach (var jsonStudent in jsonStudents)
                    {
                        try
                        {
                            var student = new Student(
                                (string)jsonStudent["MSSV"] ?? "",
                                (string)jsonStudent["HoTenLot"] ?? "",
                                (string)jsonStudent["Ten"] ?? "",
                                (string)jsonStudent["Lop"] ?? "",
                                DateTime.ParseExact((string)jsonStudent["NgaySinh"] ?? "01/01/2000", "dd/MM/yyyy", null),
                                (int)jsonStudent["CMND"],
                                (int)jsonStudent["SDT"],
                                (string)jsonStudent["Email"] ?? "",
                                ((string)jsonStudent["MonHocDK"] ?? "").Split(',').Where(s => !string.IsNullOrWhiteSpace(s)).ToList()
                            );
                            students.Add(student);
                        }
                        catch (Exception)
                        {
                            // Bỏ qua sinh viên có lỗi và tiếp tục
                            continue;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi đọc file: {ex.Message}");
            }

            return students;
        }

    
        public void GhiDanhSach(List<Student> students)
        {
            try
            {
                string ext = Path.GetExtension(filePath).ToLowerInvariant();
                if (ext == ".txt")
                {
                    List<string> lines = new List<string>();
                    foreach (Student student in students)
                    {
                        if (student.HopLe())
                        {
                            lines.Add(student.ToDongFile());
                        }
                    }
                    File.WriteAllLines(filePath, lines);
                }
                else if (ext == ".xml")
                {
                    var doc = new XDocument(
                        new XElement("students",
                            students.Select(s => new XElement("student",
                                new XElement("mssv", s.MSSV),
                                new XElement("hotenlot", s.HoTenLot),
                                new XElement("ten", s.Ten),
                                new XElement("lop", s.Lop),
                                new XElement("ngaysinh", s.NgaySinh.ToString("dd/MM/yyyy")),
                                new XElement("cmnd",s.CMND),
                                new XElement("sdt", s.SDT),
                                new XElement("email", s.Email),
                                new XElement("monhocdk", string.Join(",", s.MonHocDK))
                            ))
                        )
                    );
                    doc.Save(filePath);
                }
                else if (ext == ".json")
                {
                    var serializer = new JavaScriptSerializer();
                    string json = serializer.Serialize(students);
                    File.WriteAllText(filePath, json);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi ghi file: {ex.Message}");
            }
        }

        public void ThemSinhVien(Student student)
        {
            try
            {
                if (!student.HopLe()) return;
                string ext = Path.GetExtension(filePath).ToLowerInvariant();
                if (ext == ".txt")
                {
                    File.AppendAllText(filePath, student.ToDongFile() + Environment.NewLine);
                }
                else
                {
                    // Với XML/JSON: đọc danh sách, thêm phần tử, ghi lại
                    var list = DocDanhSach();
                    list.Add(student);
                    GhiDanhSach(list);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi thêm sinh viên vào file: {ex.Message}");
            }
        }


        public bool TonTaiFile()
        {
            return File.Exists(filePath);
        }

       
        public void TaoFile()
        {
            try
            {
                File.Create(filePath).Close();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi tạo file: {ex.Message}");
            }
        }

       
        public void XoaFile()
        {
            try
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi xóa file: {ex.Message}");
            }
        }
    }
}
