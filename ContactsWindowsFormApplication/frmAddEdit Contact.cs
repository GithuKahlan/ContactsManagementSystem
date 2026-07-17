using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ContactsBusinessLayer;

namespace ContactsWindowsFormApplication
{
    public partial class frmAddEdit_Contact : Form
    {
        public enum enMode { AddNew=0,Update=1};
        private enMode _Mode;
        int _ContactID;
        clsContact _Contact;

        public frmAddEdit_Contact(int ContactID)
        {
            InitializeComponent();

            _ContactID = ContactID;

            if (_ContactID == -1)
                _Mode = enMode.AddNew;
            
            else
                _Mode = enMode.Update;
        }


        private void _FillCountriesInComoboBox()
        {

            DataTable dtCountries = clsCountry.GetAllCountries();

            foreach(DataRow row in dtCountries.Rows)
            {
               // cbCountry.Items.Add(row["CountryName"]);
              cbCountry.Items.Add(new CountryItem((string)row["CountryName"], (int)row["CountryID"]));
            }

            cbCountry.DisplayMember = "Text";// the name in the Constructer of the structre defined below

        }


        private void _LoadData()
        {
            _FillCountriesInComoboBox();

            cbCountry.SelectedIndex = 0;

            if(_Mode==enMode.AddNew)
            {

                lblMode.Text = "Add new Contact";
                _Contact=new clsContact();
                return;
            }

            _Contact = clsContact.Find(_ContactID);

            if (_Contact == null)
            {
                MessageBox.Show("This form will be closed since there is no contact with this ID");
                this.Close();
                return;
            }

            lblMode.Text = "Edit Contact with ID:" + _ContactID;
            lblContactID.Text = _ContactID.ToString();

            txtBoxFirstName.Text = _Contact.FirstName;
            txtBoxLastName.Text = _Contact.LastName;
            txtBoxEmail.Text = _Contact.Email;
            txtBoxPhone.Text = _Contact.Phone;
            txtBoxAddress.Text = _Contact.Address;
            dtDateOfBirth.Value= _Contact.DateOfBirth;

            if(_Contact.ImagePath!="")
            {

                pictureBox1.Load(_Contact.ImagePath);

            }

            linkRemoveImage.Visible = (_Contact.ImagePath != "");


            cbCountry.SelectedIndex = cbCountry.FindString(clsCountry.Find(_Contact.CountryID).CountryName);



        }
        private void frmAddEdit_Contact_Load(object sender, EventArgs e)
        {
            _LoadData();

            
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            int CountryID = ((CountryItem)cbCountry.SelectedItem).Value;

            _Contact.FirstName= txtBoxFirstName.Text;
            _Contact.LastName= txtBoxLastName.Text;
            _Contact.Email= txtBoxEmail.Text;
            _Contact.Phone= txtBoxPhone.Text;
            _Contact.Address= txtBoxAddress.Text;
            _Contact.DateOfBirth= dtDateOfBirth.Value;
            _Contact.CountryID= CountryID;

            if (pictureBox1.ImageLocation != null)
                _Contact.ImagePath = pictureBox1.ImageLocation;
            else
                _Contact.ImagePath = "";



            if (_Contact.Save())
                MessageBox.Show("Data Saved Successfully");

            else
                MessageBox.Show("Error: Data is not saved Successfully");


            _Mode = enMode.Update;
            lblMode.Text = "Edit Contact ID:" + _Contact.ID;

            lblContactID.Text= _Contact.ID.ToString();


        }

        struct CountryItem
        {
            public string Text { get; set; }
            public int Value { get; set; }

            public CountryItem(string Text, int Value)
            {

                this.Text = Text;
                this.Value = Value;
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void linkSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {


            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // Process the selected file
                string selectedFilePath = openFileDialog1.FileName;
                //MessageBox.Show("Selected Image is:" + selectedFilePath);

                pictureBox1.Load(selectedFilePath);
                // ...
            } 

        }
        private void linkRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pictureBox1.ImageLocation = null;
            linkRemoveImage.Visible = false;

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

       
    }
}
