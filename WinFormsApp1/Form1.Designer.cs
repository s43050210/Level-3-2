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
            components = new System.ComponentModel.Container();
            lblStatus = new Label();
            picTarget = new PictureBox();
            btnStart = new Button();
            timerWait = new System.Windows.Forms.Timer(components);
            btnAgain = new Button();
            ((System.ComponentModel.ISupportInitialize)picTarget).BeginInit();
            SuspendLayout();
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Microsoft JhengHei UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 136);
            lblStatus.Location = new Point(357, 9);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(109, 30);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "尚未開始";
            lblStatus.Click += lblStatus_Click;
            // 
            // picTarget
            // 
            picTarget.Location = new Point(265, 96);
            picTarget.Name = "picTarget";
            picTarget.Size = new Size(322, 111);
            picTarget.TabIndex = 1;
            picTarget.TabStop = false;
            picTarget.Click += picTarget_Click;
            // 
            // btnStart
            // 
            btnStart.Location = new Point(181, 230);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(225, 95);
            btnStart.TabIndex = 2;
            btnStart.Text = "開始";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // timerWait
            // 
            timerWait.Interval = 10;
            timerWait.Tick += timerWait_Tick;
            // 
            // btnAgain
            // 
            btnAgain.Enabled = false;
            btnAgain.Location = new Point(446, 230);
            btnAgain.Name = "btnAgain";
            btnAgain.Size = new Size(262, 95);
            btnAgain.TabIndex = 3;
            btnAgain.Text = "再測一次";
            btnAgain.UseVisualStyleBackColor = true;
            btnAgain.Click += btnAgain_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAgain);
            Controls.Add(btnStart);
            Controls.Add(picTarget);
            Controls.Add(lblStatus);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)picTarget).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblStatus;
        private PictureBox picTarget;
        private Button btnStart;
        private System.Windows.Forms.Timer timerWait;
        private Button btnAgain;
    }
}
