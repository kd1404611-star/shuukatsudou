using System.ComponentModel;

namespace shuukatsudou
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            this.BackgroundImage = Image.FromFile("homescreenbg.png");
            this.BackgroundImageLayout = ImageLayout.Stretch;

            this.FormBorderStyle = FormBorderStyle.None;

            InitializeComponent();

            comboBox1.Items.Add("Japanese/日本語");
            comboBox1.Items.Add("English/英語");
            comboBox1.SelectedIndex = 0;

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.ControlBox = false;


            this.WindowState = FormWindowState.Maximized;

            calendar.Size = new Size(475, 150);
            calendar.Location = new Point(5, 1030);
            calendar.FlatStyle = FlatStyle.Flat;
            calendar.FlatAppearance.BorderSize = 1;
            calendar.FlatAppearance.BorderColor = Color.Black;
            calendar.BackColor = Color.LightCyan;
            calendar.FlatAppearance.MouseOverBackColor = Color.LightBlue;
            calendar.FlatAppearance.MouseDownBackColor = Color.SkyBlue;



            todolist.Size = new Size(475, 150);
            todolist.Location = new Point(480, 1030);
            todolist.FlatStyle = FlatStyle.Flat;
            todolist.FlatAppearance.BorderSize = 2;
            todolist.FlatAppearance.BorderColor = Color.Black;
            todolist.BackColor = Color.LightCyan;
            todolist.FlatAppearance.MouseDownBackColor = Color.SkyBlue;
            todolist.FlatAppearance.MouseDownBackColor = Color.LightBlue;



            memo.Size = new Size(475, 150);
            memo.Location = new Point(955, 1030);
            memo.FlatStyle = FlatStyle.Flat;
            memo.FlatAppearance.BorderSize = 2;
            memo.FlatAppearance.BorderColor = Color.Black;
            memo.BackColor = Color.LightCyan;
            memo.FlatAppearance.MouseOverBackColor = Color.LightBlue;
            memo.FlatAppearance.MouseDownBackColor = Color.SkyBlue;


            kaishalist.Size = new Size(475, 150);
            kaishalist.Location = new Point(1430, 1030);
            kaishalist.FlatStyle = FlatStyle.Flat;
            kaishalist.FlatAppearance.BorderSize = 2;
            kaishalist.FlatAppearance.BorderColor = Color.Black;
            kaishalist.BackColor = Color.LightCyan;
            kaishalist.FlatAppearance.MouseOverBackColor = Color.LightBlue;
            kaishalist.FlatAppearance.MouseDownBackColor = Color.SkyBlue;

            end.Size = new Size(150, 150);
            end.Location = new Point(1750, 10);
            end.FlatStyle = FlatStyle.Flat;
            end.FlatAppearance.BorderSize = 2;
            end.FlatAppearance.BorderColor = Color.Black;
            end.BackColor = Color.LightCyan;
            end.FlatAppearance.MouseOverBackColor = Color.LightBlue;
            end.FlatAppearance.MouseDownBackColor = Color.SkyBlue;

        }

        private void end_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem.ToString() == "Japanese/日本語")
            {
                calendar.Text = "カレンダー";
                todolist.Text = "予定リスト";
                memo.Text = "メモ";
                kaishalist.Text = "会社リスト";
                end.Text = "終了";
            }
            else
            {
                calendar.Text = "Calendar";
                todolist.Text = "ToD0 List";
                memo.Text = "Memo";
                kaishalist.Text = "Company List";
                end.Text = "Exit";
            }

        }

        private void calendar_Click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2();
            f2.ShowDialog();
        }
    }
}
