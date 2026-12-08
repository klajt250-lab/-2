namespace Student_info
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
            label1 = new Label();
            label3 = new Label();
            label4 = new Label();
            checkBox1 = new CheckBox();
            comboBox1 = new ComboBox();
            openFileDialog1 = new OpenFileDialog();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            checkBox2 = new CheckBox();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            dateTimePicker1 = new DateTimePicker();
            label6 = new Label();
            panel1 = new Panel();
            save = new Button();
            dataGridView1 = new DataGridView();
            btn_Reoad = new Button();
            bnt_Find = new Button();
            label2 = new Label();
            label5 = new Label();
            textBox3 = new TextBox();
            sear = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Control;
            label1.FlatStyle = FlatStyle.Flat;
            label1.Font = new Font("Segoe UI Historic", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(29, 25);
            label1.Name = "label1";
            label1.Size = new Size(34, 32);
            label1.TabIndex = 0;
            label1.Text = "id";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label3.Location = new Point(29, 98);
            label3.Name = "label3";
            label3.Size = new Size(92, 32);
            label3.TabIndex = 2;
            label3.Text = "Gender";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label4.Location = new Point(22, 142);
            label4.Name = "label4";
            label4.Size = new Size(99, 32);
            label4.TabIndex = 3;
            label4.Text = "Country";
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(154, 111);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(62, 19);
            checkBox1.TabIndex = 5;
            checkBox1.Text = "female";
            checkBox1.TextAlign = ContentAlignment.MiddleCenter;
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(147, 151);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(155, 23);
            comboBox1.TabIndex = 6;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // textBox1
            // 
            textBox1.Cursor = Cursors.IBeam;
            textBox1.Location = new Point(147, 34);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(159, 23);
            textBox1.TabIndex = 8;
            // 
            // textBox2
            // 
            textBox2.Cursor = Cursors.IBeam;
            textBox2.Location = new Point(147, 72);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(159, 23);
            textBox2.TabIndex = 9;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Location = new Point(247, 111);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(52, 19);
            checkBox2.TabIndex = 10;
            checkBox2.Text = "male";
            checkBox2.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button2.Location = new Point(226, 87);
            button2.Name = "button2";
            button2.Size = new Size(87, 53);
            button2.TabIndex = 12;
            button2.Text = "Delete";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button3.Location = new Point(11, 87);
            button3.Name = "button3";
            button3.Size = new Size(87, 53);
            button3.TabIndex = 13;
            button3.Text = "New";
            button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.BackColor = Color.Silver;
            button4.Location = new Point(215, 22);
            button4.Name = "button4";
            button4.Size = new Size(34, 42);
            button4.TabIndex = 14;
            button4.Text = ">";
            button4.UseVisualStyleBackColor = false;
            // 
            // button5
            // 
            button5.BackColor = Color.Silver;
            button5.Location = new Point(267, 22);
            button5.Name = "button5";
            button5.Size = new Size(34, 42);
            button5.TabIndex = 15;
            button5.Text = ">>";
            button5.UseVisualStyleBackColor = false;
            // 
            // button6
            // 
            button6.Location = new Point(69, 22);
            button6.Name = "button6";
            button6.Size = new Size(34, 42);
            button6.TabIndex = 16;
            button6.Text = "<";
            button6.UseVisualStyleBackColor = true;
            // 
            // button7
            // 
            button7.Location = new Point(18, 22);
            button7.Name = "button7";
            button7.Size = new Size(34, 42);
            button7.TabIndex = 17;
            button7.Text = "<<";
            button7.UseVisualStyleBackColor = true;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(147, 194);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(159, 23);
            dateTimePicker1.TabIndex = 19;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BorderStyle = BorderStyle.FixedSingle;
            label6.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label6.Location = new Point(124, 32);
            label6.Name = "label6";
            label6.Size = new Size(74, 32);
            label6.TabIndex = 20;
            label6.Text = "1 of 5 ";
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightGray;
            panel1.Controls.Add(save);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button7);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button6);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(button5);
            panel1.Location = new Point(11, 243);
            panel1.Name = "panel1";
            panel1.Size = new Size(330, 152);
            panel1.TabIndex = 24;
            // 
            // save
            // 
            save.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            save.Location = new Point(118, 87);
            save.Name = "save";
            save.Size = new Size(87, 53);
            save.TabIndex = 22;
            save.Text = "Save";
            save.UseVisualStyleBackColor = true;
            save.Click += save_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToOrderColumns = true;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(347, 54);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(284, 341);
            dataGridView1.TabIndex = 25;
            // 
            // btn_Reoad
            // 
            btn_Reoad.Location = new Point(574, 14);
            btn_Reoad.Name = "btn_Reoad";
            btn_Reoad.Size = new Size(58, 28);
            btn_Reoad.TabIndex = 26;
            btn_Reoad.Text = "Refresh";
            btn_Reoad.UseVisualStyleBackColor = true;
            btn_Reoad.Click += btn_Reoad_Click;
            // 
            // bnt_Find
            // 
            bnt_Find.Location = new Point(514, 13);
            bnt_Find.Name = "bnt_Find";
            bnt_Find.Size = new Size(54, 31);
            bnt_Find.TabIndex = 27;
            bnt_Find.Text = "Find";
            bnt_Find.UseVisualStyleBackColor = true;
            bnt_Find.Click += bnt_Find_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.Location = new Point(29, 63);
            label2.Name = "label2";
            label2.Size = new Size(78, 32);
            label2.TabIndex = 28;
            label2.Text = "Name";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label5.Location = new Point(22, 185);
            label5.Name = "label5";
            label5.Size = new Size(113, 32);
            label5.TabIndex = 29;
            label5.Text = "BirthData";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(385, 19);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(123, 23);
            textBox3.TabIndex = 31;
            // 
            // sear
            // 
            sear.AutoSize = true;
            sear.Location = new Point(347, 25);
            sear.Name = "sear";
            sear.Size = new Size(32, 15);
            sear.TabIndex = 33;
            sear.Text = "Sear:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(645, 410);
            Controls.Add(sear);
            Controls.Add(textBox3);
            Controls.Add(label5);
            Controls.Add(label2);
            Controls.Add(bnt_Find);
            Controls.Add(btn_Reoad);
            Controls.Add(dataGridView1);
            Controls.Add(dateTimePicker1);
            Controls.Add(checkBox2);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(comboBox1);
            Controls.Add(checkBox1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Student info";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label3;
        private Label label4;
        private CheckBox checkBox1;
        private ComboBox comboBox1;
        private OpenFileDialog openFileDialog1;
        private TextBox textBox1;
        private TextBox textBox2;
        private CheckBox checkBox2;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private DateTimePicker dateTimePicker1;
        private Label label6;
        private Panel panel1;
        private DataGridView dataGridView1;
        private Button btn_Reoad;
        private Button bnt_Find;
        private Label label2;
        private Label label5;
        private Button save;
        private TextBox textBox3;
        private Label sear;
    }
}
