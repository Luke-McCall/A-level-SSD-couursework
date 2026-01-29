using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace A2_Coursework_Simpsons_Department_Store
{
    public partial class Select_Screen : Form
    {
        public Select_Screen()
        {
            InitializeComponent();
            CenterToScreen();
            button1.Enabled= false;
            button2.Enabled= false;
            button3.Enabled= false;
            button4.Enabled= false;
            button6.Enabled= false;
            
        }

        private void toolTip1_Popup(object sender, PopupEventArgs e)
        {

        }
    }
}
