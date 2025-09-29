using System;
using System.Windows.Forms;

namespace SinhVien
{
    public partial class SearchForm : Form
    {
        public string MSSV { get { return txtMSSV.Text.Trim(); } }
        public string Ten { get { return txtTen.Text.Trim(); } }
        public string HoTenLot { get { return txtHoTenLot.Text.Trim(); } }
        public string Lop { get { return cboLop.Text.Trim(); } }

        public SearchForm()
        {
            InitializeComponent();
        }
    }
}



