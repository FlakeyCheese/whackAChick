namespace whackAChick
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
            GameTimer = new System.Windows.Forms.Timer(components);
            Animate = new System.Windows.Forms.Timer(components);
            lblScore = new Label();
            lblEscaped = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // GameTimer
            // 
            GameTimer.Enabled = true;
            GameTimer.Interval = 1000;
            GameTimer.Tick += NewChick_Tick;
            // 
            // Animate
            // 
            Animate.Enabled = true;
            Animate.Tick += Animate_Tick;
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.Font = new Font("Magneto", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblScore.Location = new Point(12, 9);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(38, 36);
            lblScore.TabIndex = 0;
            lblScore.Text = "0";
            // 
            // lblEscaped
            // 
            lblEscaped.AutoSize = true;
            lblEscaped.Font = new Font("Magneto", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEscaped.Location = new Point(12, 45);
            lblEscaped.Name = "lblEscaped";
            lblEscaped.Size = new Size(38, 36);
            lblEscaped.TabIndex = 0;
            lblEscaped.Text = "0";
            // 
            // button1
            // 
            button1.Location = new Point(23, 413);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 1;
            button1.Text = "Sound Off";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(lblEscaped);
            Controls.Add(lblScore);
            DoubleBuffered = true;
            Name = "Form1";
            Text = "Form1";
            Click += Form1_Click;
            Paint += Form1_Paint;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Timer GameTimer;
        private System.Windows.Forms.Timer Animate;
        private Label lblScore;
        private Label lblEscaped;
        private Button button1;
    }
}
