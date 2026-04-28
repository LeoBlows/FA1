using System.Xml.Linq;

namespace HomeAffairSystem
{
    public partial class Form1 : Form
    {
        private CitizenProfile currentProfile;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnValidate_Click(object sender, EventArgs e)
        {
            string name = textName.Text.Trim();
            string id = textID.Text.Trim();
            string status = cmbStatus.Text;

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(id) || string.IsNullOrEmpty(status))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }
            currentProfile = new CitizenProfile(name, id, status);
            string result = currentProfile.ValidateID();
            textResult.Text = "Validation Result:\r\n" + result;
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (currentProfile == null)
            {
                MessageBox.Show("Please validate the ID first.");
                return;
            }

            string summary = string.Join("\r\n", new[]
            {
                 "----- Citizen Profile -----",
                 $"Full Name: {currentProfile.FullName}",
                 $"ID Number: {currentProfile.IDNumber}",
                 $"Age: {currentProfile.Age}",
                 $"Citizenship Status: {currentProfile.CitizenshipStatus}",
                 $"Validation: {currentProfile.ValidateID()}",
                $"Processed At: {DateTime.Now}"
            });

            textResult.Text = summary;
        }
    }
}
   
