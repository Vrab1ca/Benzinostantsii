namespace Benzinostantsii
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();

           
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();

         
            this.btnLoad1 = new System.Windows.Forms.Button();
            this.btnLoad2 = new System.Windows.Forms.Button();
            this.btnLoad3 = new System.Windows.Forms.Button();

        
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.timer3 = new System.Windows.Forms.Timer(this.components);

        
            this.groupBox1.Text = "Колонка 1";
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Size = new System.Drawing.Size(200, 260);

            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.pictureBox1.Location = new System.Drawing.Point(10, 20);
            this.pictureBox1.Size = new System.Drawing.Size(180, 200);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();

            this.btnLoad1.Text = "Зареди";
            this.btnLoad1.Location = new System.Drawing.Point(50, 225);
            this.btnLoad1.Size = new System.Drawing.Size(100, 28);
            this.btnLoad1.Click += new System.EventHandler(this.btnLoad1_Click);

            this.groupBox1.Controls.Add(this.pictureBox1);
            this.groupBox1.Controls.Add(this.btnLoad1);


            this.groupBox2.Text = "Колонка 2";
            this.groupBox2.Location = new System.Drawing.Point(230, 12);
            this.groupBox2.Size = new System.Drawing.Size(200, 260);

            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.pictureBox2.Location = new System.Drawing.Point(10, 20);
            this.pictureBox2.Size = new System.Drawing.Size(180, 200);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();

            this.btnLoad2.Text = "Зареди";
            this.btnLoad2.Location = new System.Drawing.Point(50, 225);
            this.btnLoad2.Size = new System.Drawing.Size(100, 28);
            this.btnLoad2.Click += new System.EventHandler(this.btnLoad2_Click);

            this.groupBox2.Controls.Add(this.pictureBox2);
            this.groupBox2.Controls.Add(this.btnLoad2);

       
            this.groupBox3.Text = "Колонка 3";
            this.groupBox3.Location = new System.Drawing.Point(448, 12);
            this.groupBox3.Size = new System.Drawing.Size(200, 260);

            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.pictureBox3.Location = new System.Drawing.Point(10, 20);
            this.pictureBox3.Size = new System.Drawing.Size(180, 200);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();

            this.btnLoad3.Text = "Зареди";
            this.btnLoad3.Location = new System.Drawing.Point(50, 225);
            this.btnLoad3.Size = new System.Drawing.Size(100, 28);
            this.btnLoad3.Click += new System.EventHandler(this.btnLoad3_Click);

            this.groupBox3.Controls.Add(this.pictureBox3);
            this.groupBox3.Controls.Add(this.btnLoad3);

       
            this.Text = "Бензиностанция";
            this.ClientSize = new System.Drawing.Size(668, 300);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox3);
        }

   
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.Button btnLoad1;
        private System.Windows.Forms.Button btnLoad2;
        private System.Windows.Forms.Button btnLoad3;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.Timer timer3;
    }
}


