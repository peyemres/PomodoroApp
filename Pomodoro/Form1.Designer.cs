namespace Pomodoro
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
            timer1 = new System.Windows.Forms.Timer(components);
            labelTime = new Label();
            textBoxTask = new TextBox();
            buttonStart = new Button();
            buttonReset = new Button();
            listBoxHistory = new ListBox();
            numericDuration = new NumericUpDown();
            labelDakika = new Label();
            label1 = new Label();
            buttonStop = new Button();
            label2 = new Label();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)numericDuration).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // labelTime
            // 
            labelTime.AutoSize = true;
            labelTime.BackColor = Color.Transparent;
            labelTime.Cursor = Cursors.UpArrow;
            labelTime.Font = new Font("Impact", 72F, FontStyle.Regular, GraphicsUnit.Point, 162);
            labelTime.ForeColor = Color.FromArgb(255, 192, 192);
            labelTime.Location = new Point(136, 111);
            labelTime.Name = "labelTime";
            labelTime.Size = new Size(490, 145);
            labelTime.TabIndex = 0;
            labelTime.Text = "00:25:00";
            // 
            // textBoxTask
            // 
            textBoxTask.BackColor = Color.FromArgb(255, 192, 192);
            textBoxTask.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            textBoxTask.Location = new Point(325, 26);
            textBoxTask.Name = "textBoxTask";
            textBoxTask.Size = new Size(158, 34);
            textBoxTask.TabIndex = 1;
            // 
            // buttonStart
            // 
            buttonStart.BackColor = Color.FromArgb(255, 192, 192);
            buttonStart.Location = new Point(219, 323);
            buttonStart.Name = "buttonStart";
            buttonStart.Size = new Size(127, 46);
            buttonStart.TabIndex = 2;
            buttonStart.Text = "Start";
            buttonStart.UseVisualStyleBackColor = false;
            buttonStart.Click += buttonStart_Click;
            // 
            // buttonReset
            // 
            buttonReset.BackColor = Color.FromArgb(255, 192, 192);
            buttonReset.Location = new Point(377, 323);
            buttonReset.Name = "buttonReset";
            buttonReset.Size = new Size(127, 46);
            buttonReset.TabIndex = 3;
            buttonReset.Text = "Reset";
            buttonReset.UseVisualStyleBackColor = false;
            buttonReset.Click += buttonReset_Click;
            // 
            // listBoxHistory
            // 
            listBoxHistory.BackColor = Color.FromArgb(255, 192, 192);
            listBoxHistory.FormattingEnabled = true;
            listBoxHistory.Location = new Point(592, 243);
            listBoxHistory.Name = "listBoxHistory";
            listBoxHistory.Size = new Size(186, 184);
            listBoxHistory.TabIndex = 4;
            listBoxHistory.MouseDoubleClick += listBoxHistory_MouseDoubleClick;
            // 
            // numericDuration
            // 
            numericDuration.BackColor = Color.FromArgb(255, 192, 192);
            numericDuration.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            numericDuration.Location = new Point(325, 66);
            numericDuration.Maximum = new decimal(new int[] { 1440, 0, 0, 0 });
            numericDuration.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericDuration.Name = "numericDuration";
            numericDuration.Size = new Size(158, 34);
            numericDuration.TabIndex = 6;
            numericDuration.Value = new decimal(new int[] { 25, 0, 0, 0 });
            numericDuration.ValueChanged += numericDuration_ValueChanged;
            // 
            // labelDakika
            // 
            labelDakika.AutoSize = true;
            labelDakika.BackColor = Color.Transparent;
            labelDakika.Font = new Font("Impact", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            labelDakika.ForeColor = Color.FromArgb(255, 192, 192);
            labelDakika.Location = new Point(244, 71);
            labelDakika.Name = "labelDakika";
            labelDakika.Size = new Size(55, 25);
            labelDakika.TabIndex = 7;
            labelDakika.Text = "Time:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Impact", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.FromArgb(255, 192, 192);
            label1.Location = new Point(244, 33);
            label1.Name = "label1";
            label1.Size = new Size(59, 25);
            label1.TabIndex = 8;
            label1.Text = "Event:";
            // 
            // buttonStop
            // 
            buttonStop.BackColor = Color.FromArgb(255, 192, 192);
            buttonStop.Location = new Point(299, 265);
            buttonStop.Name = "buttonStop";
            buttonStop.Size = new Size(127, 46);
            buttonStop.TabIndex = 9;
            buttonStop.Text = "Pause/Resume";
            buttonStop.UseVisualStyleBackColor = false;
            buttonStop.Click += buttonStop_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Impact", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label2.ForeColor = Color.FromArgb(255, 192, 192);
            label2.Location = new Point(588, 215);
            label2.Name = "label2";
            label2.Size = new Size(83, 25);
            label2.TabIndex = 10;
            label2.Text = "Records:";
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(label2);
            panel1.Controls.Add(buttonStop);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(labelDakika);
            panel1.Controls.Add(numericDuration);
            panel1.Controls.Add(listBoxHistory);
            panel1.Controls.Add(buttonReset);
            panel1.Controls.Add(buttonStart);
            panel1.Controls.Add(textBoxTask);
            panel1.Controls.Add(labelTime);
            panel1.Location = new Point(10, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(789, 437);
            panel1.TabIndex = 11;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            BackgroundImage = Properties.Resources.Untitled;
            ClientSize = new Size(811, 468);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Pomodoro.exe";
            Load += Form1_Load;
            Resize += Form1_Resize;
            ((System.ComponentModel.ISupportInitialize)numericDuration).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private System.Windows.Forms.Timer timer1;
        private Label labelTime;
        private TextBox textBoxTask;
        private Button buttonStart;
        private Button buttonReset;
        private ListBox listBoxHistory;
        private NumericUpDown numericDuration;
        private Label labelDakika;
        private Label label1;
        private Button buttonStop;
        private Label label2;
        private Panel panel1;
    }
}
