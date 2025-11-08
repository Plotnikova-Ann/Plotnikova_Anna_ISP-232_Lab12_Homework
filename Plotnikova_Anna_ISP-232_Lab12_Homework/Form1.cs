namespace Plotnikova_Anna_ISP_232_Lab12_Homework
{
    public partial class Form1 : Form
    {
        private int timeLeft = 10;
        private int clickCount = 0;
        private void UpdateLabels()
        {
            labelTime.Text = $"Время: {timeLeft}";
            labelClicks.Text = $"Нажатий: {clickCount}";
        }
        public Form1()
        {
            InitializeComponent();
            UpdateLabels();
        }

        private void buttonClick_Click(object sender, EventArgs e)
        {
            if (timeLeft > 0)
            {
                clickCount++;
                UpdateLabels();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (timeLeft > 0)
            {
                timeLeft--;
                UpdateLabels();
            }
            else
            {
                timer1.Stop();
                buttonClick.Enabled = false;
                MessageBox.Show($"Игра окончена! Ваш результат: {clickCount} кликов.");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }
    }
}
