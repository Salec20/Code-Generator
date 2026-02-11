using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Code_Generator_Buisness;

namespace Code_Generator
{
    public partial class frmWinFomsGenerator : Form
    {
        private enum enGenerationMode { WinForms = 1, SQLServer = 2, ThreeTierArchitecture = 3 };

       enGenerationMode _Mode = enGenerationMode.WinForms;
        public frmWinFomsGenerator()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ValidateEmptyTextBox(object sender, CancelEventArgs e)
        {
            // First: set AutoValidate property of your Form to EnableAllowFocusChange in designer 
            TextBox Temp = ((TextBox)sender);
            if (string.IsNullOrEmpty(Temp.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(Temp, "This field is required!");
            }
            else
            {
                //e.Cancel = false;
                errorProvider1.SetError(Temp, null);
            }
        }

        private void txtProjectName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtProjectName.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtProjectName, "This field is required!");
                return;
            }
            else
            {
                errorProvider1.SetError(txtProjectName, null);
            }

            //Make sure the Project Name is not used by another Project
            //i will Create Function Validation
        }

        private void btnHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This Feature Is Not Implemented Yet!", "Not Ready!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        private void btnGenerateProject_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSavePath.Text.Trim()))
            {
                MessageBox.Show("The Path is Requirde!", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (clsCodeGenerator.CodeGenerator(txtProjectName.Text.Trim(), txtSavePath.Text.Trim()))
            {
                MessageBox.Show("create Project ", "Added File", MessageBoxButtons.OK);

            }
            else
            {
                MessageBox.Show("Error ", "Error", MessageBoxButtons.OK);

            }
        }

    }
}
