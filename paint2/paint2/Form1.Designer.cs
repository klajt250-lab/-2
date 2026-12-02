namespace paint2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            trackBar1 = new TrackBar();
            btn_clear = new Button();
            btn_save = new Button();
            color_picker = new PictureBox();
            btn_line = new Button();
            btn_rect = new Button();
            btn_ellipse = new Button();
            btn_eraser = new Button();
            btn_color = new Button();
            btn_pencil = new Button();
            bnt_fill = new Button();
            pic_color = new Button();
            panel2 = new Panel();
            pic = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBar1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)color_picker).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pic).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Silver;
            panel1.Controls.Add(trackBar1);
            panel1.Controls.Add(btn_clear);
            panel1.Controls.Add(btn_save);
            panel1.Controls.Add(color_picker);
            panel1.Controls.Add(btn_line);
            panel1.Controls.Add(btn_rect);
            panel1.Controls.Add(btn_ellipse);
            panel1.Controls.Add(btn_eraser);
            panel1.Controls.Add(btn_color);
            panel1.Controls.Add(btn_pencil);
            panel1.Controls.Add(bnt_fill);
            panel1.Controls.Add(pic_color);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(972, 124);
            panel1.TabIndex = 0;
            // 
            // trackBar1
            // 
            trackBar1.Location = new Point(293, 76);
            trackBar1.Name = "trackBar1";
            trackBar1.Size = new Size(143, 45);
            trackBar1.TabIndex = 13;
            trackBar1.ValueChanged += trackBar1_ValueChanged;
            // 
            // btn_clear
            // 
            btn_clear.BackColor = Color.Silver;
            btn_clear.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 192, 192);
            btn_clear.FlatAppearance.MouseOverBackColor = Color.MistyRose;
            btn_clear.ForeColor = Color.Gray;
            btn_clear.Location = new Point(830, 82);
            btn_clear.Name = "btn_clear";
            btn_clear.Size = new Size(108, 39);
            btn_clear.TabIndex = 12;
            btn_clear.Text = "Clear";
            btn_clear.UseVisualStyleBackColor = false;
            btn_clear.Click += btn_clear_Click;
            // 
            // btn_save
            // 
            btn_save.BackColor = Color.Silver;
            btn_save.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 192, 192);
            btn_save.FlatAppearance.MouseOverBackColor = Color.MistyRose;
            btn_save.ForeColor = Color.Gray;
            btn_save.Location = new Point(706, 82);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(108, 39);
            btn_save.TabIndex = 11;
            btn_save.Text = "Save";
            btn_save.UseVisualStyleBackColor = false;
            btn_save.Click += btn_save_Click;
            // 
            // color_picker
            // 
            color_picker.Cursor = Cursors.Hand;
            color_picker.Image = Properties.Resources.images__1_;
            color_picker.Location = new Point(0, 3);
            color_picker.Name = "color_picker";
            color_picker.Size = new Size(287, 118);
            color_picker.SizeMode = PictureBoxSizeMode.StretchImage;
            color_picker.TabIndex = 10;
            color_picker.TabStop = false;
            color_picker.MouseClick += color_picker_MouseClick;
            // 
            // btn_line
            // 
            btn_line.BackColor = Color.Silver;
            btn_line.Cursor = Cursors.Hand;
            btn_line.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 192, 192);
            btn_line.FlatAppearance.MouseOverBackColor = Color.MistyRose;
            btn_line.ForeColor = Color.Gray;
            btn_line.Image = Properties.Resources.line2;
            btn_line.Location = new Point(872, 7);
            btn_line.Name = "btn_line";
            btn_line.Size = new Size(66, 69);
            btn_line.TabIndex = 9;
            btn_line.Text = "Line";
            btn_line.TextAlign = ContentAlignment.BottomCenter;
            btn_line.UseVisualStyleBackColor = false;
            btn_line.Click += btn_line_Click;
            // 
            // btn_rect
            // 
            btn_rect.BackColor = Color.Silver;
            btn_rect.Cursor = Cursors.Hand;
            btn_rect.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 192, 192);
            btn_rect.FlatAppearance.MouseOverBackColor = Color.MistyRose;
            btn_rect.ForeColor = Color.Gray;
            btn_rect.Image = Properties.Resources.square_stroked6;
            btn_rect.Location = new Point(789, 7);
            btn_rect.Name = "btn_rect";
            btn_rect.Size = new Size(66, 69);
            btn_rect.TabIndex = 8;
            btn_rect.Text = "Rectangle";
            btn_rect.TextAlign = ContentAlignment.BottomCenter;
            btn_rect.UseVisualStyleBackColor = false;
            btn_rect.Click += btn_rect_Click;
            // 
            // btn_ellipse
            // 
            btn_ellipse.BackColor = Color.Silver;
            btn_ellipse.Cursor = Cursors.Hand;
            btn_ellipse.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 192, 192);
            btn_ellipse.FlatAppearance.MouseOverBackColor = Color.MistyRose;
            btn_ellipse.ForeColor = Color.Gray;
            btn_ellipse.Image = Properties.Resources._4733703;
            btn_ellipse.Location = new Point(706, 7);
            btn_ellipse.Name = "btn_ellipse";
            btn_ellipse.Size = new Size(66, 69);
            btn_ellipse.TabIndex = 7;
            btn_ellipse.Text = "Ellipse";
            btn_ellipse.TextAlign = ContentAlignment.BottomCenter;
            btn_ellipse.UseVisualStyleBackColor = false;
            btn_ellipse.Click += btn_ellipse_Click;
            // 
            // btn_eraser
            // 
            btn_eraser.BackColor = Color.Silver;
            btn_eraser.Cursor = Cursors.Hand;
            btn_eraser.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 192, 192);
            btn_eraser.FlatAppearance.MouseOverBackColor = Color.MistyRose;
            btn_eraser.ForeColor = Color.Gray;
            btn_eraser.Image = Properties.Resources._2661173;
            btn_eraser.Location = new Point(623, 7);
            btn_eraser.Name = "btn_eraser";
            btn_eraser.Size = new Size(66, 69);
            btn_eraser.TabIndex = 6;
            btn_eraser.Text = "Eraser";
            btn_eraser.TextAlign = ContentAlignment.BottomCenter;
            btn_eraser.UseVisualStyleBackColor = false;
            btn_eraser.Click += btn_eraser_Click;
            // 
            // btn_color
            // 
            btn_color.BackColor = Color.Silver;
            btn_color.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 192, 192);
            btn_color.FlatAppearance.MouseOverBackColor = Color.MistyRose;
            btn_color.ForeColor = Color.Gray;
            btn_color.Image = Properties.Resources.images7;
            btn_color.Location = new Point(374, 7);
            btn_color.Name = "btn_color";
            btn_color.Size = new Size(66, 69);
            btn_color.TabIndex = 5;
            btn_color.Text = "Color";
            btn_color.TextAlign = ContentAlignment.BottomCenter;
            btn_color.UseVisualStyleBackColor = false;
            btn_color.Click += btn_color_Click;
            // 
            // btn_pencil
            // 
            btn_pencil.BackColor = Color.Silver;
            btn_pencil.Cursor = Cursors.Hand;
            btn_pencil.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 192, 192);
            btn_pencil.FlatAppearance.MouseOverBackColor = Color.MistyRose;
            btn_pencil.ForeColor = Color.Gray;
            btn_pencil.Image = Properties.Resources._164307;
            btn_pencil.Location = new Point(540, 7);
            btn_pencil.Name = "btn_pencil";
            btn_pencil.Size = new Size(66, 69);
            btn_pencil.TabIndex = 3;
            btn_pencil.Text = "Pencil";
            btn_pencil.TextAlign = ContentAlignment.BottomCenter;
            btn_pencil.UseVisualStyleBackColor = false;
            btn_pencil.Click += btn_pencil_Click;
            // 
            // bnt_fill
            // 
            bnt_fill.BackColor = Color.Silver;
            bnt_fill.Cursor = Cursors.Hand;
            bnt_fill.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 192, 192);
            bnt_fill.FlatAppearance.MouseOverBackColor = Color.MistyRose;
            bnt_fill.ForeColor = Color.Gray;
            bnt_fill.Image = Properties.Resources._27083701;
            bnt_fill.Location = new Point(457, 7);
            bnt_fill.Name = "bnt_fill";
            bnt_fill.Size = new Size(66, 69);
            bnt_fill.TabIndex = 2;
            bnt_fill.Text = "Fill";
            bnt_fill.TextAlign = ContentAlignment.BottomCenter;
            bnt_fill.UseVisualStyleBackColor = false;
            bnt_fill.Click += bnt_fill_Click;
            // 
            // pic_color
            // 
            pic_color.BackColor = Color.White;
            pic_color.Location = new Point(293, 7);
            pic_color.Name = "pic_color";
            pic_color.Size = new Size(75, 69);
            pic_color.TabIndex = 0;
            pic_color.UseVisualStyleBackColor = false;
            pic_color.Click += pic_color_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Silver;
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 635);
            panel2.Name = "panel2";
            panel2.Size = new Size(972, 26);
            panel2.TabIndex = 1;
            // 
            // pic
            // 
            pic.BackColor = Color.White;
            pic.Dock = DockStyle.Fill;
            pic.Location = new Point(0, 0);
            pic.Name = "pic";
            pic.Size = new Size(972, 661);
            pic.TabIndex = 2;
            pic.TabStop = false;
            pic.Paint += pic_Paint;
            pic.MouseClick += pic_MouseClick;
            pic.MouseDown += pic_MouseDown;
            pic.MouseMove += pic_MouseMove;
            pic.MouseUp += pic_MouseUp;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(972, 661);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(pic);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackBar1).EndInit();
            ((System.ComponentModel.ISupportInitialize)color_picker).EndInit();
            ((System.ComponentModel.ISupportInitialize)pic).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private PictureBox pic;
        private Button pic_color;
        private Button bnt_color;
        private Button bnt_fill;
        private Button btn_pensil;
        private Button btn_pencil;
        private Button btn_color;
        private Button btn_rect;
        private Button btn_ellipse;
        private Button btn_eraser;
        private Button btn_line;
        private PictureBox color_picker;
        private Button btn_clear;
        private Button btn_save;
        private TrackBar trackBar1;
    }
}
