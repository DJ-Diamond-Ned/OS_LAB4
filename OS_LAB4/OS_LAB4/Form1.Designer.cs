namespace OS_LAB4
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
            btnStart = new Button();
            btnPause = new Button();
            btnResume = new Button();
            btnStop = new Button();
            btnClone = new Button();
            lblCounter = new Label();
            cmbPriority = new ComboBox();
            SuspendLayout();
            // 
            // btnStart
            // 
            btnStart.Location = new Point(120, 115);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(75, 23);
            btnStart.TabIndex = 0;
            btnStart.Text = "Пуск";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // btnPause
            // 
            btnPause.Location = new Point(225, 115);
            btnPause.Name = "btnPause";
            btnPause.Size = new Size(75, 23);
            btnPause.TabIndex = 1;
            btnPause.Text = "Пауза";
            btnPause.UseVisualStyleBackColor = true;
            btnPause.Click += btnPause_Click;
            // 
            // btnResume
            // 
            btnResume.Location = new Point(324, 115);
            btnResume.Name = "btnResume";
            btnResume.Size = new Size(96, 23);
            btnResume.TabIndex = 2;
            btnResume.Text = "Продолжить";
            btnResume.UseVisualStyleBackColor = true;
            btnResume.Click += btnResume_Click;
            // 
            // btnStop
            // 
            btnStop.Location = new Point(468, 115);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(75, 23);
            btnStop.TabIndex = 3;
            btnStop.Text = "Стоп";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click;
            // 
            // btnClone
            // 
            btnClone.Location = new Point(565, 108);
            btnClone.Name = "btnClone";
            btnClone.Size = new Size(127, 36);
            btnClone.TabIndex = 4;
            btnClone.Text = "Клонировать";
            btnClone.UseVisualStyleBackColor = true;
            btnClone.Click += btnClone_Click;
            // 
            // lblCounter
            // 
            lblCounter.AutoSize = true;
            lblCounter.Location = new Point(92, 51);
            lblCounter.Name = "lblCounter";
            lblCounter.Size = new Size(53, 15);
            lblCounter.TabIndex = 5;
            lblCounter.Text = "Счетчик";
            // 
            // cmbPriority
            // 
            cmbPriority.FormattingEnabled = true;
            cmbPriority.Items.AddRange(new object[] { "Lowest", "BelowNormal", "Normal", "AboveNormal", "Highest" });
            cmbPriority.Location = new Point(324, 234);
            cmbPriority.Name = "cmbPriority";
            cmbPriority.Size = new Size(148, 23);
            cmbPriority.TabIndex = 6;
            cmbPriority.Text = "Приоретет потока";
            cmbPriority.Click += cmbPriority_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cmbPriority);
            Controls.Add(lblCounter);
            Controls.Add(btnClone);
            Controls.Add(btnStop);
            Controls.Add(btnResume);
            Controls.Add(btnPause);
            Controls.Add(btnStart);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnStart;
        private Button btnPause;
        private Button btnResume;
        private Button btnStop;
        private Button btnClone;
        private Label lblCounter;
        private ComboBox cmbPriority;
    }
}
