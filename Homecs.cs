using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LAB
{
    public partial class Homecs : Form
    {
        public Homecs()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {
           

        }
        private void Homecs_Load(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddEquipmentForm addEquipmentForm = new AddEquipmentForm(); 
            addEquipmentForm.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ViewEquipmentForm viewEquipmentForm = new ViewEquipmentForm();      
            viewEquipmentForm.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            IssueEquipmentForm issueEquipmentForm = new IssueEquipmentForm();   
            issueEquipmentForm.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ReturnEquipmentForm returnEquipmentForm = new ReturnEquipmentForm();
            returnEquipmentForm.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ReportsForm reportsForm = new ReportsForm();
            reportsForm.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.ShowDialog();
        }

        private void Homecs_Load_1(object sender, EventArgs e)
        {

        }
    }
}
