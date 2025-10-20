namespace shuukatsudou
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
            calendar = new Button();
            todolist = new Button();
            memo = new Button();
            kaishalist = new Button();
            end = new Button();
            comboBox1 = new ComboBox();
            SuspendLayout();
            // 
            // calendar
            // 
            calendar.BackColor = Color.LightBlue;
            calendar.Font = new Font("UD デジタル 教科書体 NK", 18F);
            calendar.Location = new Point(3, 384);
            calendar.Name = "calendar";
            calendar.Size = new Size(199, 65);
            calendar.TabIndex = 0;
            calendar.Text = "button1";
            calendar.UseVisualStyleBackColor = false;
            calendar.Click += calendar_Click;
            // 
            // todolist
            // 
            todolist.Font = new Font("UD デジタル 教科書体 NK", 18F);
            todolist.Location = new Point(199, 384);
            todolist.Name = "todolist";
            todolist.Size = new Size(199, 65);
            todolist.TabIndex = 1;
            todolist.Text = "button2";
            todolist.UseVisualStyleBackColor = true;
            // 
            // memo
            // 
            memo.Font = new Font("UD デジタル 教科書体 NK", 18F);
            memo.Location = new Point(395, 384);
            memo.Name = "memo";
            memo.Size = new Size(199, 65);
            memo.TabIndex = 2;
            memo.Text = "button3";
            memo.UseVisualStyleBackColor = true;
            // 
            // kaishalist
            // 
            kaishalist.Font = new Font("UD デジタル 教科書体 NK", 18F);
            kaishalist.Location = new Point(589, 384);
            kaishalist.Name = "kaishalist";
            kaishalist.Size = new Size(199, 65);
            kaishalist.TabIndex = 3;
            kaishalist.Text = "button4";
            kaishalist.UseVisualStyleBackColor = true;
            // 
            // end
            // 
            end.Font = new Font("UD デジタル 教科書体 NK", 18F);
            end.Location = new Point(718, 3);
            end.Name = "end";
            end.Size = new Size(79, 73);
            end.TabIndex = 4;
            end.Text = "button4";
            end.UseVisualStyleBackColor = true;
            end.Click += end_Click;
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Yu Gothic UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 128);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(12, 24);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(263, 46);
            comboBox1.TabIndex = 5;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(comboBox1);
            Controls.Add(end);
            Controls.Add(kaishalist);
            Controls.Add(memo);
            Controls.Add(todolist);
            Controls.Add(calendar);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button calendar;
        private Button todolist;
        private Button memo;
        private Button kaishalist;
        private Button end;
        private ComboBox comboBox1;
    }
}
