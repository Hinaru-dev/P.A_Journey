using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sending_Data_Back_from_SubFrom_to_form
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 frm2 = new Form2();

            // subscribe to event to get data back once frm2 is closed
            frm2.DataBack += HandleFrm2BackData;

            frm2.ShowDialog();
        }

        void HandleFrm2BackData(object sender, int PersonID)
        {
            // showing the result data on the label
            label1.Text = PersonID.ToString();
        }

    }
}
