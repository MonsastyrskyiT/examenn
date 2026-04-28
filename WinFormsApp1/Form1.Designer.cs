namespace WinFormsApp1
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
            bttStart = new Button();
            textBoxInput = new TextBox();
            label1 = new Label();
            ButtnAdBadworlds = new Button();
            path2 = new TextBox();
            label2 = new Label();
            progressBarCurrent = new ProgressBar();
            progressBarOverall = new ProgressBar();
            labelStatus = new Label();
            labelProgress = new Label();
            SuspendLayout();
            // 
            // bttStart
            // 
            bttStart.BackColor = Color.Red;
            bttStart.Location = new Point(12, 328);
            bttStart.Name = "bttStart";
            bttStart.Size = new Size(776, 90);
            bttStart.TabIndex = 0;
            bttStart.Text = "Start";
            bttStart.UseVisualStyleBackColor = false;
            bttStart.Click += bttStart_Click;
            // 
            // textBoxInput
            // 
            textBoxInput.BackColor = SystemColors.ActiveCaption;
            textBoxInput.Location = new Point(12, 47);
            textBoxInput.Name = "textBoxInput";
            textBoxInput.Size = new Size(300, 23);
            textBoxInput.TabIndex = 1;
            textBoxInput.TextChanged += PrintWorlds_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 29);
            label1.Name = "label1";
            label1.Size = new Size(90, 15);
            label1.TabIndex = 2;
            label1.Text = "print bad words";
            // 
            // ButtnAdBadworlds
            // 
            ButtnAdBadworlds.Location = new Point(12, 85);
            ButtnAdBadworlds.Name = "ButtnAdBadworlds";
            ButtnAdBadworlds.Size = new Size(203, 42);
            ButtnAdBadworlds.TabIndex = 3;
            ButtnAdBadworlds.Text = "add bad worlds";
            ButtnAdBadworlds.UseVisualStyleBackColor = true;
            ButtnAdBadworlds.Click += ButtnAdBadworlds_Click;
            // 
            // path2
            // 
            path2.BackColor = Color.Gray;
            path2.Location = new Point(390, 47);
            path2.Name = "path2";
            path2.Size = new Size(329, 23);
            path2.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(390, 29);
            label2.Name = "label2";
            label2.Size = new Size(59, 15);
            label2.TabIndex = 5;
            label2.Text = "print path";
            // 
            // progressBarCurrent
            // 
            progressBarCurrent.Location = new Point(12, 177);
            progressBarCurrent.Name = "progressBarCurrent";
            progressBarCurrent.Size = new Size(776, 23);
            progressBarCurrent.TabIndex = 7;
            // 
            // progressBarOverall
            // 
            progressBarOverall.Location = new Point(12, 237);
            progressBarOverall.Name = "progressBarOverall";
            progressBarOverall.Size = new Size(776, 23);
            progressBarOverall.TabIndex = 9;
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.Location = new Point(12, 272);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(0, 15);
            labelStatus.TabIndex = 10;
            // 
            // labelProgress
            // 
            labelProgress.AutoSize = true;
            labelProgress.Location = new Point(12, 296);
            labelProgress.Name = "labelProgress";
            labelProgress.Size = new Size(0, 15);
            labelProgress.TabIndex = 11;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 64, 64);
            ClientSize = new Size(800, 450);
            Controls.Add(labelProgress);
            Controls.Add(labelStatus);
            Controls.Add(progressBarOverall);
            Controls.Add(progressBarCurrent);
            Controls.Add(label2);
            Controls.Add(path2);
            Controls.Add(ButtnAdBadworlds);
            Controls.Add(label1);
            Controls.Add(textBoxInput);
            Controls.Add(bttStart);
            Name = "Form1";
            Text = "program";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button bttStart;
        private TextBox textBoxInput;
        private Label label1;
        private Button ButtnAdBadworlds;
        private TextBox path2;
        private Label label2;
        private ProgressBar progressBarCurrent;
        private ProgressBar progressBarOverall;
        private Label labelStatus;
        private Label labelProgress;
    }
}
