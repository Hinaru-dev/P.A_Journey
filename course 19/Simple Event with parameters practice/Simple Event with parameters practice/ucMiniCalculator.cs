using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Simple_Event_with_parameters_practice
{
    public partial class ucMiniCalculator : UserControl
    {
        public event Action<int> OnCalculationCompleted;

        protected virtual void CalculationCompleted(int result)
        {
            // copies the event for thread safety - prevent race condition threat
            Action<int> handler = OnCalculationCompleted;

            if (handler != null)
            {
                handler.Invoke(result);
            }
        }

        public ucMiniCalculator()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int result = Convert.ToInt32(maskedTextBox1.Text)
                + Convert.ToInt32(maskedTextBox2.Text);

            tbResult.Text = result.ToString();
                
            CalculationCompleted(result);
        }
    }
}
