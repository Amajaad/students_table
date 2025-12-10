using StudentsLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace studentstable
{
    public partial class StudentForm : Form
    {
        public Student Student { get; private set; }
        public StudentForm(Student existing = null)
        {
            InitializeComponent();
            if (existing != null)
            {
                txtId.Text = existing.Id.ToString();
                txtId.Enabled = false;
                Name.Text = existing.FullName;
                numAge.Value = existing.Age;
                txtDepartment.Text = existing.Department;
                Student = existing;
            }
        }

        private void StudentForm_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (Student == null)
                Student = new Student();

            Student.Id = int.Parse(txtId.Text);
            Student.FullName = txtName.Text;
            Student.Age = (int)numAge.Value;
            Student.Department = txtDepartment.Text;

            DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
