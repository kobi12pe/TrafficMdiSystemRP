using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MdiTrafficLightApp
{
    public partial class MainForm : Form
    {
       
        public MainForm()
        {
            InitializeComponent();
        }

        private void tsmiOpenTraffic_Click(object sender, EventArgs e)
        {
            Form1 trafficForm = new Form1();
            trafficForm.MdiParent = this;
            trafficForm.Show();
        }
    }
}
