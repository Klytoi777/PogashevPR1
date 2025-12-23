using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using ShumeykoPR1.Model;

namespace ShumeykoPR1.View
{
    public partial class g : UserControl
    {
        public g()
        {
            InitializeComponent();
        }


        public void Fill(Table_Motorbike motorbike)
        {
            labelIDData.Text          = motorbike.id.ToString();
            labelModelData.Text       = motorbike.Model;
            labelBrandData.Text       = motorbike.Brand;  
            labelPriceData.Text       = motorbike.Price.ToString();
            labelHorsepowerData.Text  = motorbike.Horsepower.ToString();
            labelMileageData.Text     = motorbike.Mileage.ToString();
            pictureBoxMotorbike.Image = Image.FromFile($@"Pictures\{motorbike.Picture}");
        }

       
    }
}
