using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp2;

namespace WindowsFormsApp2
{
    public partial class AggObject : Form
    {
        public Address Address { get; set; }

        public AggObject()
        {
            InitializeComponent();
        }
        private void textBoxCountry_KeyPress(object sender, KeyPressEventArgs e)
        {
           /* if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }*/
        }

        private void textBoxCity_KeyPress(object sender, KeyPressEventArgs e)
        {
           /* if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }*/
        }

        private void textBoxDistrict_KeyPress(object sender, KeyPressEventArgs e)
        {
           /* if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }*/
        }

        private void textBoxStreet_KeyPress(object sender, KeyPressEventArgs e)
        {
           /* if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }*/
        }

        private void textBoxApartmentNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        private void textBoxHouse_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBoxBuilding_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        private void ButtonAdd_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear(); 

            Address address = new Address
            {
                Country = textBoxCountry.Text,
                City = textBoxCity.Text,
                District = textBoxDistrict.Text,
                Street = textBoxStreet.Text,
                House = textBoxHouse.Text,
                Building = textBoxBuilding.Text,
                ApartmentNumber = textBoxApartmentNumber.Text
            };

            var validationContext = new ValidationContext(address, null, null);
            var validationResults = new List<ValidationResult>();

            bool isValid = Validator.TryValidateObject(address, validationContext, validationResults, true);

            if (!isValid)
            {
                foreach (var validationResult in validationResults)
                {
                    string propertyName = validationResult.MemberNames.FirstOrDefault();
                    if (propertyName != null)
                    {
                        var control = this.Controls.Find($"textBox{propertyName}", true).FirstOrDefault();
                        if (control != null)
                        {
                            errorProvider1.SetError(control, validationResult.ErrorMessage);
                        }
                    }
                }
            }
            else
            {

                Address = address;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
