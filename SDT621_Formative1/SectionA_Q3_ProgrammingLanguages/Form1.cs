using System;
using System.Windows.Forms;
using System.Drawing;

namespace SectionA_Q3_ProgrammingLanguages
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Text = "Favourite Programming Languages";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string language = txtLanguage.Text.Trim();

            if (string.IsNullOrEmpty(language))
            {
                lblStatus.Text = "Please enter a language name.";
                lblStatus.ForeColor = Color.Red;
                return;
            }

            foreach (var item in lstLanguages.Items)
            {
                if (item.ToString().ToLower() == language.ToLower())
                {
                    lblStatus.Text = "'" + language + "' is already in the list.";
                    lblStatus.ForeColor = Color.Orange;
                    return;
                }
            }

            lstLanguages.Items.Add(language);
            lblStatus.Text = "Added '" + language + "' at " + DateTime.Now.ToString("dd MMM yyyy HH:mm:ss");
            lblStatus.ForeColor = Color.Green;
            txtLanguage.Clear();
            txtLanguage.Focus();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lstLanguages.SelectedItem == null)
            {
                lblStatus.Text = "Please select a language to remove.";
                lblStatus.ForeColor = Color.Red;
                return;
            }

            string removedLanguage = lstLanguages.SelectedItem.ToString();
            lstLanguages.Items.Remove(lstLanguages.SelectedItem);
            lblStatus.Text = "Removed '" + removedLanguage + "' at " + DateTime.Now.ToString("dd MMM yyyy HH:mm:ss");
            lblStatus.ForeColor = Color.Gray;
        }
    }
}