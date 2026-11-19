using ContactsBusinessLayer;
using System.Data;
using System.Windows.Forms;

namespace Contacts_Project
{
    public partial class Form2 : Form
    {
        public enum enMode
        {
            AddNew = 0, Update = 1
        }
        private enMode _Mode;
        int _ContactID;
        clsContact _Contact;

        public Form2()
        {
            InitializeComponent();
        }
        public Form2(int ID)
        {
            InitializeComponent();

            _ContactID = ID;

            if (_ContactID == -1)
            {
                _Mode = enMode.AddNew;
            }
            else
                _Mode = enMode.Update;

        }
        private void _FillCountryInComoboBox()
        {
            DataTable dtCountry = clsCountry.ListCountry();
            foreach (DataRow row in dtCountry.Rows)
            {
                cbCountry.Items.Add(row["CountryName"]);
            }
        }

        private void _LodeData()
        {
            _FillCountryInComoboBox();
            cbCountry.SelectedIndex = 0;

            if (_Mode == enMode.AddNew)
            {
                lblTitel.Text = "Add New Countact";
                _Contact = new clsContact();
                return;
            }

            _Contact = clsContact.Find(_ContactID);
            if (_Contact == null)
            {
                MessageBox.Show("This form will be closed");
                this.Close();
                return;
            }
            lblTitel.Text = "Edit Countact ID = " + _ContactID;
            lblID.Text = _ContactID.ToString();
            txtFirstName.Text = _Contact.FirstName;
            txtLastName.Text = _Contact.LastName;
            txtEmail.Text = _Contact.Email;
            txtPhone.Text = _Contact.Phone;
            txtAddress.Text = _Contact.Address;
            dtpDataOfBirth.Value = _Contact.DateOfBirth;

            if (!string.IsNullOrWhiteSpace(_Contact.ImagePath) &&
                 _Contact.ImagePath != "Null" &&
                 System.IO.File.Exists(_Contact.ImagePath))
            {
                pictureBox1.Load(_Contact.ImagePath);
            }
            else
            {
                pictureBox1.Image = null;
            }

            llRemove.Visible = (pictureBox1.Image != null);
            llRemove.Visible = (_Contact.ImagePath != "");
            cbCountry.SelectedIndex = cbCountry.FindString(clsCountry.FindCountryID(_Contact.CountryID).CountryName);
        }

        private void Form2_Load(object sender, System.EventArgs e)
        {
            _LodeData();
        }

        private void btnSave_Click(object sender, System.EventArgs e)
        {
            int CountryID = clsCountry.FindCountryName(cbCountry.Text).CountryID;

            _Contact.FirstName = txtFirstName.Text;
            _Contact.LastName = txtLastName.Text;
            _Contact.Email = txtEmail.Text;
            _Contact.Phone = txtPhone.Text;
            _Contact.Address = txtAddress.Text;
            _Contact.DateOfBirth = dtpDataOfBirth.Value;
            _Contact.CountryID = CountryID;
            if (pictureBox1.ImageLocation != null)
            {
                _Contact.ImagePath = pictureBox1.ImageLocation;
            }
            else
                _Contact.ImagePath = "";

            if (_Contact.Save())
            {
                MessageBox.Show("Data Save Successfully");
            }
            else
                MessageBox.Show("Error: Data is not Saved Successfully");

            _Mode = enMode.Update;
            lblTitel.Text = "Edit Contact ID =" + _Contact.ID;
            lblID.Text = _Contact.ID.ToString();

        }

        private void btnClose_Click(object sender, System.EventArgs e)
        {
            this.Close();
        }

        private void llRemove_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pictureBox1.ImageLocation = null;
            llRemove.Visible = false;
        }

        private void llSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string selectedFilePath = openFileDialog1.FileName;
                pictureBox1.Load(selectedFilePath);
            }
        }

    }
}
