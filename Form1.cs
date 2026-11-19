using ContactsBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Contacts_Project
{
    public partial class Form1 : Form
    {
      
       
        public Form1()
        {
            InitializeComponent();
        }
        private void _RefreshContactsList()
        {
            dgvListContacts.DataSource = clsContact.GetAllContacts();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            _RefreshContactsList();
        }

      
        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (clsContact.DeleteContact((int)dgvListContacts.CurrentRow.Cells[0].Value))
            {
                MessageBox.Show("Contact Delete Successfilly");
                _RefreshContactsList();
            }
            else
                MessageBox.Show("Contact is not Delete");

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Form2 frm = new Form2(-1);
            frm.ShowDialog();
            _RefreshContactsList();
        }

        private void edetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 frm = new Form2((int)dgvListContacts.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _RefreshContactsList();
        }

    }
}
