using System;
using System.Drawing;
using System.Windows.Forms;

namespace shuukatsudou
{
    public partial class Form2 : Form
    {
        private int currentYear;
        private int currentMonth;
        private ComboBox cmbYear;
        private Label lblMonth; // ← 追加
        private DateTime today = DateTime.Today;
        private Button[] monthButtons = new Button[12];
        private string[] monthNames =
            { "Jan", "Feb", "Mar", "Apr", "May", "Jun",
              "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };
        private string[] fullMonthNames =
            { "January", "February", "March", "April", "May", "June",
              "July", "August", "September", "October", "November", "December" };

        private FlowLayoutPanel calendarPanel;

        public Form2()
        {
            InitializeComponent();
            InitializeForm();
            CreateYearComboBox();
            CreateMonthButtons();
            CreateMonthLabel();


            //   this.Load += Form2_Load; // ← フォームロード後に作成
        }

        private void InitializeForm()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.LightGray;
            this.StartPosition = FormStartPosition.CenterScreen;

            this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                    Application.Exit();
            };

            today = DateTime.Today;
            currentYear = today.Year;   // ← 今日の年に設定
            currentMonth = today.Month; // ← 今日の月に設定
        }
        private void CreateMonthLabel()
        {
            lblMonth = new Label();
            lblMonth.Font = new Font("Meiryo", 20, FontStyle.Bold);
            lblMonth.ForeColor = Color.DarkSlateGray;
            lblMonth.BackColor = Color.Transparent;
            lblMonth.AutoSize = false;
            lblMonth.TextAlign = ContentAlignment.MiddleLeft;
            lblMonth.Size = new Size(800, 60);
            lblMonth.Location = new Point(200, 100); // ← 表示位置（調整可能）
            lblMonth.Text = "01 January"; // 初期表示
            this.Controls.Add(lblMonth);
        }


        private void CreateYearComboBox()
        {
            cmbYear = new ComboBox();
            cmbYear.Font = new Font("Meiryo", 16, FontStyle.Bold);
            cmbYear.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbYear.Size = new Size(250, 100);
            cmbYear.Location = new Point(5, 130);
            cmbYear.BackColor = Color.LightCyan;
            cmbYear.FlatStyle = FlatStyle.Flat;

            for (int y = 2025; y <= 2100; y++)
                cmbYear.Items.Add(y);

            cmbYear.SelectedItem = 2025;
            cmbYear.SelectedIndexChanged += (s, e) =>
            {
                currentYear = (int)cmbYear.SelectedItem;
                UpdateCalendar();
            };

            this.Controls.Add(cmbYear);
        }

        private void CreateMonthButtons()
        {
            int buttonWidth = 200;
            int buttonHeight = 79;
            int startX = this.ClientSize.Width - buttonWidth + 959;
            int startY = 230;
            Button prevButton = null;

            for (int i = 0; i < 12; i++)
            {
                Button monthButton = new Button();
                monthButton.Text = monthNames[i];
                monthButton.Font = new Font("Meiryo", 12, FontStyle.Bold);
                monthButton.Size = new Size(buttonWidth, buttonHeight);
                monthButton.FlatStyle = FlatStyle.Flat;
                monthButton.FlatAppearance.BorderSize = 1;
                monthButton.FlatAppearance.BorderColor = Color.Black;
                monthButton.BackColor = Color.WhiteSmoke;
                monthButton.FlatAppearance.MouseOverBackColor = Color.LightBlue;
                monthButton.FlatAppearance.MouseDownBackColor = Color.SkyBlue;

                if (prevButton == null)
                    monthButton.Location = new Point(startX, startY);
                else
                    monthButton.Location = new Point(startX, prevButton.Bottom);

                int month = i + 1;
                monthButton.Click += (s, e) =>
                {
                    currentMonth = month;
                    UpdateCalendar();
                };

                this.Controls.Add(monthButton);
                prevButton = monthButton;
            }
        }

        private void CreateCalendarPanel()
        {
            calendarPanel = new FlowLayoutPanel();
            calendarPanel.Size = new Size(1750, 950);  // パネル固定サイズ
            calendarPanel.Location = new Point(5, 230);
            calendarPanel.BackColor = Color.White;
            calendarPanel.AutoScroll = false;  // ← スクロール禁止
            calendarPanel.BorderStyle = BorderStyle.FixedSingle;
            calendarPanel.FlowDirection = FlowDirection.LeftToRight;
            calendarPanel.WrapContents = true;

            this.Controls.Add(calendarPanel);
            UpdateCalendar();
        }

        private void UpdateCalendar()
        {
            if (calendarPanel == null) return;


            if (lblMonth != null)         // ---- 現在の年月をラベルに表示 ----
            {
                lblMonth.Text = $"{currentMonth:00} {fullMonthNames[currentMonth - 1]}";
            }

            calendarPanel.Controls.Clear();

            string[] weekdays = { "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" };

            int panelWidth = calendarPanel.ClientSize.Width;
            int panelHeight = calendarPanel.ClientSize.Height - 50; // ヘッダー分除外

            // --- 月情報 ---
            DateTime firstDay = new DateTime(currentYear, currentMonth, 1);
            int daysInMonth = DateTime.DaysInMonth(currentYear, currentMonth);
            int startDayOfWeek = (int)firstDay.DayOfWeek;

            // --- ボタンサイズを自動調整 ---
            int btnW = panelWidth / 7; // 7列固定
            int rows = (int)Math.Ceiling((startDayOfWeek + daysInMonth) / 7.0);
            int btnH = panelHeight / rows;

            // --- 曜日ヘッダー ---
            foreach (string day in weekdays)
            {
                Label lbl = new Label();
                lbl.Text = day;
                lbl.TextAlign = ContentAlignment.MiddleCenter;
                lbl.Font = new Font("Meiryo", 12, FontStyle.Bold);
                lbl.Size = new Size(btnW, 50);
                lbl.BackColor = (day == "Sun") ? Color.MistyRose :
                                (day == "Sat") ? Color.LightCyan : Color.WhiteSmoke;
                lbl.Margin = new Padding(0);
                calendarPanel.Controls.Add(lbl);
            }

            // --- 空白（前月分） ---
            for (int i = 0; i < startDayOfWeek; i++)
            {
                Label empty = new Label();
                empty.Size = new Size(btnW, btnH);
                empty.Margin = new Padding(0);
                calendarPanel.Controls.Add(empty);
            }

            // --- 日ボタン追加 ---
            for (int day = 1; day <= daysInMonth; day++)
            {
                Button dayButton = new Button();
                dayButton.Text = day.ToString();
                dayButton.Size = new Size(btnW, btnH);
                dayButton.Font = new Font("Meiryo", 14, FontStyle.Bold);
                dayButton.FlatStyle = FlatStyle.Flat;
                dayButton.FlatAppearance.BorderSize = 1;
                dayButton.Margin = new Padding(0);

                DateTime thisDate = new DateTime(currentYear, currentMonth, day);


                // --- 背景色設定 ---
                if (thisDate == today)
                {
                    // 今日の日付：強調色
                    dayButton.BackColor = Color.LightGreen;
                }
                else if (thisDate.DayOfWeek == DayOfWeek.Sunday)
                {
                    dayButton.BackColor = Color.MistyRose;
                }
                else if (thisDate.DayOfWeek == DayOfWeek.Saturday)
                {
                    dayButton.BackColor = Color.LightCyan;
                }
                else
                {
                    dayButton.BackColor = Color.White;
                }
                /* if (thisDate.DayOfWeek == DayOfWeek.Sunday)
                     dayButton.BackColor = Color.MistyRose;
                 else if (thisDate.DayOfWeek == DayOfWeek.Saturday)
                     dayButton.BackColor = Color.LightCyan;
                 else
                     dayButton.BackColor = Color.White;*/

                int d = day;
                dayButton.Click += (s, e) =>
                {
                    MessageBox.Show($"{currentYear}年{currentMonth}月{d}日 がクリックされました。");
                };

                calendarPanel.Controls.Add(dayButton);
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {

            CreateCalendarPanel();
        }

        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {

        }
    }
}
