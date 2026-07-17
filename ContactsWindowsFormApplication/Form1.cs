using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ContactsBusinessLayer;
using System.Windows.Forms;


using ContactsBusinessLayer;

namespace ContactsWindowsFormApplication
{
    public partial class frmListContacts : Form
    {
        public frmListContacts()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {


        }

        private void _RefreshContactList()
        {
            dgvAllContacts.DataSource = clsContact.GetAllContacts();

        }

        private void frmListContacts_Load(object sender, EventArgs e)
        {
            _RefreshContactList();
        }

        private void btnAddNewContact_Click(object sender, EventArgs e)
        {

            frmAddEdit_Contact frm = new frmAddEdit_Contact(-1);
            frm.ShowDialog();

            _RefreshContactList();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frmAddEdit_Contact frm = new frmAddEdit_Contact((int)dgvAllContacts.CurrentRow.Cells[0].Value);
            frm.ShowDialog();

            _RefreshContactList();


        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Are you sure you want to  delete this contact[" + dgvAllContacts.CurrentRow.Cells[0].Value + "]","Confirm Delete",MessageBoxButtons.OKCancel)==DialogResult.OK)
            {

                if (clsContact.DeleteContact((int)dgvAllContacts.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("Contact Deleted Successfully.");
                    _RefreshContactList();
                }

                else
                    MessageBox.Show("Contact is not deleted.");
            }


        }
    }
}
