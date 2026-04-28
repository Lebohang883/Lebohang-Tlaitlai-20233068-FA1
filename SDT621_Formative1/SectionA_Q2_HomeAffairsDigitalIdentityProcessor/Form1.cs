using System;
using System.Windows.Forms;
using System.Xml.Linq;

namespace HomeAffairsDigitalIdentityProcessor
{
    public partial class Form1 : Form
    {
        // Store the profile so Generate Profile can access it later
        private CitizenProfile _profile;

        public Form1()
        {
            InitializeComponent();
        }

        // VALIDATE ID BUTTON 
        private void btnValidate_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string idNumber = txtID.Text.Trim();
            string citizenship = cmbCitizen.Text;

            // Basic input check
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(idNumber) || string.IsNullOrEmpty(citizenship))
            {
                MessageBox.Show("Please fill in all fields and select citizenship.", "Missing Input");
                return;
            }

            // Create the CitizenProfile object
            _profile = new CitizenProfile(name, idNumber, citizenship);

            // Display validation result
            txtValidation.Text = _profile.ValidateID();
        }

        //  GENERATE PROFILE BUTTON 
        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (_profile == null)
            {
                MessageBox.Show("Please validate the ID first.", "No Profile");
                return;
            }

            string validationResult = _profile.ValidateID();
            string timestamp = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");

            //  profile summary
            string profileSummary =
                "==== DIGITAL CITIZEN SUMMARY ====\n" +
                $"Name: {_profile.FullName}\n" +
                $"ID Number: {_profile.IDNumber}\n" +
                $"Age: {_profile.Age}\n" +
                $"Citizenship: {_profile.CitizenshipStatus}\n" +
                $"Validation: {validationResult}\n" +
                $"Processed at: Home Affairs Digital Desk\n" +
                $"Timestamp: {timestamp}";

            txtProfile.Text = profileSummary;
        }

        private void cmbCitizen_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}