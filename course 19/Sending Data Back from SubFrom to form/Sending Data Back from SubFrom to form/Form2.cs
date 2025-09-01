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
    public partial class Form2 : Form
    {
        // declare a delegate
        internal delegate void DataBackEventHandler(object sender, int PersonID);

        // declare an event using that delegate
        internal event DataBackEventHandler DataBack;

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (DataBack != null)
                DataBack.Invoke(this, Convert.ToInt32(maskedTextBox1.Text));
            
            // or (in modern c#) use the following shorthand 
            // DataBack?.Invoke(this, Convert.ToInt32(maskedTextBox1.Text));
        }
    }
}
