using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Benzinostantsii
{
    public partial class Form1 : Form
    {
     
        private double animationPercent1 = 0.05;
        private double animationPercent2 = 0.05;
        private double animationPercent3 = 0.05;

     
        private Image originalPumpImage1 = null;
        private Image originalPumpImage2 = null;
        private Image originalPumpImage3 = null;

        public Form1()
        {
            InitializeComponent();


            originalPumpImage1 = CreatePumpImage(pictureBox1.Width, pictureBox1.Height);
            originalPumpImage2 = CreatePumpImage(pictureBox2.Width, pictureBox2.Height);
            originalPumpImage3 = CreatePumpImage(pictureBox3.Width, pictureBox3.Height);

            pictureBox1.Image = originalPumpImage1;
            pictureBox2.Image = originalPumpImage2;
            pictureBox3.Image = originalPumpImage3;
        }

    
        private Image CreatePumpImage(int width, int height)
        {
            Bitmap bmp = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                Color pumpColor = Color.FromArgb(51, 51, 51);
                Brush brush = new SolidBrush(pumpColor);

                float scaleX = width / 100f;
                float scaleY = height / 120f;

              
                g.FillRectangle(brush, 10 * scaleX, 20 * scaleY, 55 * scaleX, 85 * scaleY);

                
                g.FillRectangle(new SolidBrush(Color.White), 18 * scaleX, 28 * scaleY, 39 * scaleX, 30 * scaleY);

             
                g.FillRectangle(brush, 18 * scaleX, 65 * scaleY, 39 * scaleX, 25 * scaleY);

              
                g.FillRectangle(brush, 65 * scaleX, 25 * scaleY, 12 * scaleX, 8 * scaleY);

             
                g.FillRectangle(brush, 72 * scaleX, 25 * scaleY, 8 * scaleX, 45 * scaleY);

               
                g.FillRectangle(brush, 60 * scaleX, 65 * scaleY, 22 * scaleX, 10 * scaleY);
                g.FillRectangle(brush, 55 * scaleX, 72 * scaleY, 12 * scaleX, 8 * scaleY);

             
                g.FillRectangle(brush, 5 * scaleX, 105 * scaleY, 65 * scaleX, 10 * scaleY);

                brush.Dispose();
            }
            return bmp;
        }

    
        private Image RecolorImage(PictureBox pictureBox, double percentAnimation)
        {
            Bitmap original = new Bitmap(pictureBox.Image, pictureBox.Width, pictureBox.Height);
            using (Graphics g = Graphics.FromImage(original))
            {
              
                ImageAttributes imageAttributes = CreateRecolorTable();
                Rectangle coloredRectangle = CreateColoredRectangle(pictureBox, percentAnimation);
                Bitmap croppedImage = this.Crop(original, coloredRectangle);

                g.DrawImage(
                    croppedImage,
                    coloredRectangle,     
                    0, 0,                 
                    coloredRectangle.Width, coloredRectangle.Height, 
                    GraphicsUnit.Pixel,
                    imageAttributes
                );
            }
            return original;
        }

      
        private static ImageAttributes CreateRecolorTable()
        {
            ImageAttributes imageAttributes = new ImageAttributes();
            ColorMap colorMap = new ColorMap();
            colorMap.OldColor = Color.FromArgb(51, 51, 51);
            colorMap.NewColor = Color.FromArgb(0, 200, 0);
            ColorMap[] remapTable = { colorMap };
            imageAttributes.SetRemapTable(remapTable, ColorAdjustType.Bitmap);
            return imageAttributes;
        }

       
        private static Rectangle CreateColoredRectangle(PictureBox pictureBox, double percentAnimation)
        {
            int heightAnimation = (int)(percentAnimation * pictureBox.Height);
            Rectangle coloredRectangle = new Rectangle(
                new Point(0, pictureBox.Height - heightAnimation),
                new Size(pictureBox.Width, heightAnimation)
            );
            return coloredRectangle;
        }

     
        private Bitmap Crop(Bitmap original, Rectangle coloredRectangle)
        {
            Bitmap cropped = new Bitmap(coloredRectangle.Width, coloredRectangle.Height);
            using (Graphics g = Graphics.FromImage(cropped))
            {
                g.DrawImage(original, -coloredRectangle.X, -coloredRectangle.Y);
                return cropped;
            }
        }

   
        private void btnLoad1_Click(object sender, EventArgs e)
        {
            animationPercent1 = 0.05;
            pictureBox1.Image = originalPumpImage1;
            timer1.Tick += Timer1_Tick;
            timer1.Interval = 100;
            timer1.Start();
            btnLoad1.Enabled = false;
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            pictureBox1.Image = RecolorImage(pictureBox1, animationPercent1);

            if (animationPercent1 >= 1)
            {
                timer1.Stop();
                timer1.Tick -= Timer1_Tick;
                animationPercent1 = 0.05;
                pictureBox1.Image = originalPumpImage1;
                btnLoad1.Enabled = true;
                MessageBox.Show("Готово - Колонка 1!", "Зареждане завършено",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            animationPercent1 += 0.05;
        }

       
        private void btnLoad2_Click(object sender, EventArgs e)
        {
            animationPercent2 = 0.05;
            pictureBox2.Image = originalPumpImage2;
            timer2.Tick += Timer2_Tick;
            timer2.Interval = 100;
            timer2.Start();
            btnLoad2.Enabled = false;
        }

        private void Timer2_Tick(object sender, EventArgs e)
        {
            pictureBox2.Image = RecolorImage(pictureBox2, animationPercent2);

            if (animationPercent2 >= 1)
            {
                timer2.Stop();
                timer2.Tick -= Timer2_Tick;
                animationPercent2 = 0.05;
                pictureBox2.Image = originalPumpImage2;
                btnLoad2.Enabled = true;
                MessageBox.Show("Готово - Колонка 2!", "Зареждане завършено",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            animationPercent2 += 0.05;
        }

       
        private void btnLoad3_Click(object sender, EventArgs e)
        {
            animationPercent3 = 0.05;
            pictureBox3.Image = originalPumpImage3;
            timer3.Tick += Timer3_Tick;
            timer3.Interval = 100;
            timer3.Start();
            btnLoad3.Enabled = false;
        }

        private void Timer3_Tick(object sender, EventArgs e)
        {
            pictureBox3.Image = RecolorImage(pictureBox3, animationPercent3);

            if (animationPercent3 >= 1)
            {
                timer3.Stop();
                timer3.Tick -= Timer3_Tick;
                animationPercent3 = 0.05;
                pictureBox3.Image = originalPumpImage3;
                btnLoad3.Enabled = true;
                MessageBox.Show("Готово - Колонка 3!", "Зареждане завършено",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            animationPercent3 += 0.05;
        }
    }
}

