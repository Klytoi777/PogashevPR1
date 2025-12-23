using ShumeykoPR1.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ShumeykoPR1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public static ModeldDB DB = new ModeldDB(); 
        List<Table_Motorbike> motorbikes = DB.Table_Motorbike.ToList();
        int AccNumber = 0;  
        
        private void Form1_Load(object sender, EventArgs e)
        {
            Loading();
        }

        private void Loading()
        {
            usercontrol11.Fill(motorbikes[AccNumber]);
            usercontrol22.Fill(motorbikes[AccNumber + 1]);
        }

        private void Loading(bool Incr)
        {
            if (Incr == true && motorbikes.Count > AccNumber + 2)
            {
                AccNumber++;
            }
            else if (Incr == false && 0 <= AccNumber - 1) 
            {
                AccNumber--; 
            }
            else 
            {
                return; 
            }
            Loading();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Loading(false);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Loading(true);
        }
    }
}
