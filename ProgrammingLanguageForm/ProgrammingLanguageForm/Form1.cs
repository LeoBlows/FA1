namespace ProgrammingLanguageForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string language = textLanguage.Text.Trim();
            if (string.IsNullOrEmpty(language))
            {
                MessageBox.Show("Please enter a programming language");
                return;
            }

            lstLanguages.Items.Add(language);
            lblDateTime.Text = "Added on: " + DateTime.Now.ToString();
            textLanguage.Clear();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lstLanguages.SelectedItem == null)
            {
                MessageBox.Show("Please select a language to remove. ");
                return;
            }

            lstLanguages.Items.Remove(lstLanguages.SelectedItem);
        }
    }
}
