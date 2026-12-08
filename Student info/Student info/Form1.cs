using System;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.VisualBasic.ApplicationServices;
using System.Data;

namespace Student_info
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //(Select * from students)

        DataOperation _clsdo = new DataOperation();
        private void frmStudentsData_Load(object sender, EventArgs e)
        {
            dgvStudents.DataSource = _clsdo.GetData("Select * from Students");
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btn_Reoad_Click(object sender, EventArgs e)
        {
            dgvStudent.DataSourse = _clsDataOper.GetData("Select * from Students");
        }

        private void bnt_Find_Click(object sender, EventArgs e)
        {
            dgvStudent.DataSourse = _clsDataOper.GetData("Select * from Students where Name Like",
                "'%+txtFind.Text+%'");
        }

        private void save_Click(object sender, EventArgs e)
        {
            _clsdo.SaveAll();
        }

       
    }
}
