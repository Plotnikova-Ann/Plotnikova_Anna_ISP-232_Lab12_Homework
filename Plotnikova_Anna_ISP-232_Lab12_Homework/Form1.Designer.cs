namespace Plotnikova_Anna_ISP_232_Lab12_Homework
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
            components = new System.ComponentModel.Container();
            labelTime = new Label();
            labelClicks = new Label();
            buttonClick = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // labelTime
            // 
            labelTime.AutoSize = true;
            labelTime.Font = new Font("Microsoft Sans Serif", 8.25F);
            labelTime.Location = new Point(50, 20);
            labelTime.Name = "labelTime";
            labelTime.Size = new Size(74, 17);
            labelTime.TabIndex = 0;
            labelTime.Text = "Время: 10";
            labelTime.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelClicks
            // 
            labelClicks.AutoSize = true;
            labelClicks.Font = new Font("Microsoft Sans Serif", 8.25F);
            labelClicks.Location = new Point(50, 60);
            labelClicks.Name = "labelClicks";
            labelClicks.Size = new Size(82, 17);
            labelClicks.TabIndex = 1;
            labelClicks.Text = "Нажатий: 0";
            labelClicks.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // buttonClick
            // 
            buttonClick.Font = new Font("Microsoft Sans Serif", 8.25F);
            buttonClick.Location = new Point(100, 110);
            buttonClick.Name = "buttonClick";
            buttonClick.Size = new Size(100, 40);
            buttonClick.TabIndex = 2;
            buttonClick.Text = "Клик!";
            buttonClick.UseVisualStyleBackColor = true;
            buttonClick.Click += buttonClick_Click;
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(282, 153);
            Controls.Add(buttonClick);
            Controls.Add(labelClicks);
            Controls.Add(labelTime);
            Name = "Form1";
            Text = "Кликер";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTime;
        private Label labelClicks;
        private Button buttonClick;
        private System.Windows.Forms.Timer timer1;
    }
}
