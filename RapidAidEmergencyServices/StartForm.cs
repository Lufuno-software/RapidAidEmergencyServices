using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RapidAidEmergencyServices
{
    public partial class StartForm : Form
    {
        public StartForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string operatorName = txtName.Text.Trim();
            if (operatorName == "")
            {
                MessageBox.Show("Please enter your name.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool validName = true;
            for (int i = 0; i < operatorName.Length; i++)
            {
                if (!char.IsLetter(operatorName[i]) && operatorName[i] != ' ')
                {
                    validName = false;
                    break;
                }
            }
            if (validName == false)
            {
                MessageBox.Show("Invalid name. Please use letters and spaces only.", "Invalid Name", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtName.Clear();
                txtName.Focus();
                return;
            }

            MessageBox.Show("Welcome, " + operatorName + "!", "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information);
            MainForm mainForm = new MainForm(operatorName);
            mainForm.Show();

            this.Hide();
        }
    }
}
