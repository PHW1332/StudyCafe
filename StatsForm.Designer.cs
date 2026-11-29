namespace TaskMain
{
    partial class StatsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.graphPanel = new TaskMain.StudyGraphPanel();
            this.subjectBars = new TaskMain.SubjectBarsPanel();
            this.SuspendLayout();
            // 
            // graphPanel
            // 
            this.graphPanel.AccentColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(93)))), ((int)(((byte)(80)))));
            this.graphPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.graphPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.graphPanel.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.graphPanel.Location = new System.Drawing.Point(0, 0);
            this.graphPanel.Name = "graphPanel";
            this.graphPanel.PastColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(160)))), ((int)(((byte)(150)))));
            this.graphPanel.Size = new System.Drawing.Size(384, 300);
            this.graphPanel.TabIndex = 0;
            this.graphPanel.Text = "studyGraphPanel1";
            this.graphPanel.TodayColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(122)))), ((int)(((byte)(61)))));
            // 
            // subjectBars
            // 
            this.subjectBars.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.subjectBars.Dock = System.Windows.Forms.DockStyle.Fill;
            this.subjectBars.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.subjectBars.Location = new System.Drawing.Point(0, 300);
            this.subjectBars.Name = "subjectBars";
            this.subjectBars.Size = new System.Drawing.Size(384, 261);
            this.subjectBars.TabIndex = 2;
            this.subjectBars.Text = "subjectBarsPanel1";
            // 
            // StatsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(384, 561);
            this.Controls.Add(this.subjectBars);
            this.Controls.Add(this.graphPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "StatsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "이번 주 통계";
            this.Load += new System.EventHandler(this.StatsForm_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private StudyGraphPanel graphPanel;
        private SubjectBarsPanel subjectBars;
    }
}