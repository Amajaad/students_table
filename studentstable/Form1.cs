using StudentLibrary;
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

namespace studentstable
{
    public partial class Form1 : Form
    {
        private StudentList Studentlist = new StudentList();
        public Form1()
        {
            InitializeComponent();
            RefreshGrid();
        }
        private void RefreshGrid()
        {
            dgvstudents.DataSource = null;
            dgvstudents.DataSource = Studentlist.GetAll().ToList();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            if (int.TryParse(searchbox.Text, out int id))
            {
                var s = Studentlist.Search(id);
                if (s != null)
                {
                    MessageBox.Show($"Found:\n{s.FullName}, Age: {s.Age}, Dept: {s.Department}");
                }
                else
                {
                    MessageBox.Show("Student not found.");
                }
            }
        }

        private void dgvstudents_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Addbtn_Click(object sender, EventArgs e)
        {
            var frm = new StudentForm();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                Studentlist.add(frm.Student);
                RefreshGrid();
            }
        }

        private void updatebtn_Click(object sender, EventArgs e)
        {
            if (dgvstudents.CurrentRow == null) return;
            var selected = (Student)dgvstudents.CurrentRow.DataBoundItem;

            var frm = new StudentForm(selected);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                Studentlist.Update(frm.Student);
                RefreshGrid();
            }
        }

        private void removebtn_Click(object sender, EventArgs e)
        {
            if (dgvstudents.CurrentRow == null) return;
            var selected = (Student)dgvstudents.CurrentRow.DataBoundItem;
            Studentlist.delete(selected.Id);
            RefreshGrid();
        }
    }
}
