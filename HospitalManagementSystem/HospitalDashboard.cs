using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HospitalManagementSystem
{
    public partial class HospitalDashboard : Form
    {
        public HospitalDashboard()
        {
            InitializeComponent();
        }

        // ======================================
        // OPENING CHILD FORMS
        // ======================================
        private void openPatientForm()
        {
            PatientForm pf = new PatientForm();
            pf.MdiParent = this;
            pf.Show();
        }

        private void openDoctorForm()
        {
            DoctorForm pf = new DoctorForm();
            pf.MdiParent = this;
            pf.Show();
        }

        private void openBillingForm()
        {
            BillingForm pf = new BillingForm();
            pf.MdiParent = this;
            pf.Show();
        }

        // ======================================
        // TOOL STRIP BUTTONS
        // ======================================
        private void tsbPatientForm_Click(object sender, EventArgs e)
        {
            openPatientForm();
        }

        private void tsbDoctorForm_Click(object sender, EventArgs e)
        {
            openDoctorForm();
        }

        private void tsbBillingForm_Click(object sender, EventArgs e)
        {
            openBillingForm();
        }

        private void tsbExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // ======================================
        // CONTEXT MENU STRIP
        // ======================================
        private void openPatientFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openPatientForm();
        }

        private void openDoctorFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openDoctorForm();
        }

        private void openBillingFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openBillingForm();
        }

        private void closeAllWindowsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                child.Close();
            }
        }

        // ======================================
        // MENU STRIP BUTTONS
        // ======================================
        private void newPatientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openPatientForm();
        }

        private void newDoctorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openDoctorForm();
        }

        private void newBillingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openBillingForm();
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
