using Code_Generator.Database;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Code_Generator.Generator
{
    public partial class frmCodeGenerator : Form
    {
        enum enGeneratorType { None = 1, WinForms = 2, Database =3, ThreeTier = 4 };

        private enGeneratorType _GeneratorSelected = enGeneratorType.None;
        public frmCodeGenerator()
        {
            InitializeComponent();
        }

        void SelectedCard(enGeneratorType Type)
        {
            _GeneratorSelected = Type;
        }

        private void _ResetAllCards()
        {
            PanelcardWinForms.BackColor = Color.FromArgb(21, 28, 61);
            PanelCardDatabase.BackColor = Color.FromArgb(21, 28, 61);
        }

        private void cardWinForms_Click(object sender, EventArgs e)
        {
            SelectedCard(enGeneratorType.WinForms);
        }

        private void cardDatabase_Click(object sender, EventArgs e)
        {
            SelectedCard(enGeneratorType.Database);

            //MessageBox.Show("This Feature Is Not Implemented Yet!", "Not Ready!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

        }

        private void cardWinForms_MouseEnter(object sender, EventArgs e)
        {
            ((Panel)sender).BackColor = Color.FromArgb(40, 50, 90);
        }

        private void cardWinForms_MouseLeave(object sender, EventArgs e)
        {
            _ResetAllCards();
        }

        private void cardDatabase_MouseEnter(object sender, EventArgs e)
        {
            ((Panel)sender).BackColor = Color.FromArgb(40, 50, 90);

        }

        private void cardDatabase_MouseLeave(object sender, EventArgs e)
        {
            _ResetAllCards();
        }

        private void cardWinForms_DoubleClick(object sender, EventArgs e)
        {
            Form frm = new frmWinFomsGenerator();
            frm.ShowDialog();

            //to make theinitial value none
            _GeneratorSelected = enGeneratorType.None;
        }

        private void cardDatabase_DoubleClick(object sender, EventArgs e)
        {
            Form frm = new frmDatabaseGenerator();
            frm.ShowDialog();

            //to make theinitial value none
            _GeneratorSelected = enGeneratorType.None;

        }

        private void btnGetStarted_Click(object sender, EventArgs e)
        {
            switch (_GeneratorSelected)
            {
                case enGeneratorType.WinForms:
                    {
                        Form frm = new frmWinFomsGenerator();
                        frm.ShowDialog();
                        break;
                    }
                case enGeneratorType.Database:
                    {
                        Form frm = new frmDatabaseGenerator();
                        frm.ShowDialog();
                        break;
                    }
                default:
                    {
                        MessageBox.Show("Select an option first", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        break;
                    }
            }

            _GeneratorSelected = enGeneratorType.None;

        }
    }
}
