using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ACADEMY_PROGRAM
{
    public partial class frmCareers24Programme : Form
    {
        public frmCareers24Programme()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void frmCareers24Programme_Load(object sender, EventArgs e)
        {
            grpEngineering.Hide();
            grpHealth.Hide();
            grpIT.Hide();
            grpAcc.Hide();
            
        }

        private void cmbCareer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCareer.SelectedIndex == 0)
            {
                grpIT.Show();
                //grpEngineering.Hide();
                //grpHealth.Hide();
                //grpAcc.Hide();
                cmbIT.Items.Add("Dip ICT : AppDev");
                cmbIT.Items.Add("Dip ICT : BA");
                cmbIT.Items.Add("Dip ICT : AppDev Advanced");
            }
            else if (cmbCareer.SelectedIndex == 1)
            {
                grpHealth.Show();
                //grpEngineering.Hide();
                ////grpHealth.Hide();
                //grpIT.Hide();
                //grpAcc.Hide();
                cmbHealthCareers.Items.Add("Dental Technology");
                cmbHealthCareers.Items.Add("Radiography");
                cmbHealthCareers.Items.Add("Forensics");
                cmbHealthCareers.Items.Add("Homeopathy");

            }
            else if(cmbCareer.SelectedIndex == 2)
            {
                grpEngineering.Show();
                //grpEngineering.Hide();
                //grpHealth.Hide();
                //grpIT.Hide();
                //grpAcc.Hide();
                cmbENGCareers.Items.Add("Mechanical Eng");
                cmbENGCareers.Items.Add("Chemical Eng");
                cmbENGCareers.Items.Add("Civil Eng");
                cmbENGCareers.Items.Add("Electrical Eng");
                cmbENGCareers.Items.Add("Electronic Eng");
            }
            else if (cmbCareer.SelectedIndex == 3)
            {
                grpAcc.Show();
                //grpEngineering.Hide();
                //grpHealth.Hide();
                //grpIT.Hide();
                ////grpAcc.Hide();
                cmbAcc.Items.Add("Dip : Financial Accounting");
                cmbAcc.Items.Add("Dip : Internal Auditing");
                cmbAcc.Items.Add("Dip : Opearation Management");
                cmbAcc.Items.Add("Dip : Financial Accounting Foundation");
            }
            
            
            

        }
    }
}
