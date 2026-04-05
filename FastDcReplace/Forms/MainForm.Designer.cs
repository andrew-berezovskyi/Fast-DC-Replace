namespace FastDcReplace.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
                _stopwatch?.Stop();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            btnSelectInputFolder = new Button();
            txtInputFolderPath = new TextBox();
            chkStatistics = new CheckBox();
            chkNoOutputFolder = new CheckBox();
            lblElapsedText = new Label();
            lblAlgorithmText = new Label();
            lblPercentText = new Label();
            progressBarMain = new FastDcReplace.UI.SmoothProgressBar();
            btnCancel = new Button();
            btnExecute = new Button();
            timerExecution = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // btnSelectInputFolder
            // 
            btnSelectInputFolder.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            btnSelectInputFolder.Location = new Point(18, 28);
            btnSelectInputFolder.Name = "btnSelectInputFolder";
            btnSelectInputFolder.Size = new Size(168, 44);
            btnSelectInputFolder.TabIndex = 0;
            btnSelectInputFolder.Text = "Папка “CD-out”";
            btnSelectInputFolder.UseVisualStyleBackColor = true;
            btnSelectInputFolder.Click += btnSelectInputFolder_Click;
            // 
            // txtInputFolderPath
            // 
            txtInputFolderPath.Font = new Font("Times New Roman", 12F);
            txtInputFolderPath.Location = new Point(192, 34);
            txtInputFolderPath.Name = "txtInputFolderPath";
            txtInputFolderPath.ReadOnly = true;
            txtInputFolderPath.Size = new Size(667, 30);
            txtInputFolderPath.TabIndex = 1;
            // 
            // chkStatistics
            // 
            chkStatistics.AutoSize = true;
            chkStatistics.Font = new Font("Times New Roman", 12F);
            chkStatistics.Location = new Point(615, 115);
            chkStatistics.Name = "chkStatistics";
            chkStatistics.Size = new Size(130, 26);
            chkStatistics.TabIndex = 2;
            chkStatistics.Text = "Статистика";
            chkStatistics.UseVisualStyleBackColor = true;
            // 
            // chkNoOutputFolder
            // 
            chkNoOutputFolder.AutoSize = true;
            chkNoOutputFolder.Font = new Font("Times New Roman", 12F);
            chkNoOutputFolder.Location = new Point(615, 145);
            chkNoOutputFolder.Name = "chkNoOutputFolder";
            chkNoOutputFolder.Size = new Size(198, 26);
            chkNoOutputFolder.TabIndex = 3;
            chkNoOutputFolder.Text = "Без папки “DC-out”";
            chkNoOutputFolder.UseVisualStyleBackColor = true;
            // 
            // lblElapsedText
            // 
            lblElapsedText.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            lblElapsedText.Location = new Point(18, 287);
            lblElapsedText.Name = "lblElapsedText";
            lblElapsedText.Size = new Size(240, 25);
            lblElapsedText.TabIndex = 4;
            lblElapsedText.Text = "00.00.00 мин/сек/мсек";
            lblElapsedText.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblAlgorithmText
            // 
            lblAlgorithmText.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            lblAlgorithmText.Location = new Point(344, 287);
            lblAlgorithmText.Name = "lblAlgorithmText";
            lblAlgorithmText.Size = new Size(220, 25);
            lblAlgorithmText.TabIndex = 5;
            lblAlgorithmText.Text = "00.00.00 алгоритм";
            lblAlgorithmText.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPercentText
            // 
            lblPercentText.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            lblPercentText.Location = new Point(789, 287);
            lblPercentText.Name = "lblPercentText";
            lblPercentText.Size = new Size(70, 25);
            lblPercentText.TabIndex = 6;
            lblPercentText.Text = "%";
            lblPercentText.TextAlign = ContentAlignment.MiddleRight;
            // 
            // progressBarMain
            // 
            progressBarMain.BackColor = Color.WhiteSmoke;
            progressBarMain.Font = new Font("Times New Roman", 12F);
            progressBarMain.ForeColor = Color.LightGreen;
            progressBarMain.Location = new Point(18, 317);
            progressBarMain.Name = "progressBarMain";
            progressBarMain.Size = new Size(841, 45);
            progressBarMain.TabIndex = 7;
            progressBarMain.Value = 0;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Times New Roman", 14F, FontStyle.Bold);
            btnCancel.Location = new Point(18, 390);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(421, 57);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "Отменить";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnExecute
            // 
            btnExecute.Font = new Font("Times New Roman", 14F, FontStyle.Bold);
            btnExecute.Location = new Point(454, 390);
            btnExecute.Name = "btnExecute";
            btnExecute.Size = new Size(405, 57);
            btnExecute.TabIndex = 9;
            btnExecute.Text = "Выполнить";
            btnExecute.UseVisualStyleBackColor = true;
            btnExecute.Click += btnExecute_Click;
            // 
            // timerExecution
            // 
            timerExecution.Interval = 50;
            timerExecution.Tick += timerExecution_Tick;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(878, 470);
            Controls.Add(btnExecute);
            Controls.Add(btnCancel);
            Controls.Add(progressBarMain);
            Controls.Add(lblPercentText);
            Controls.Add(lblAlgorithmText);
            Controls.Add(lblElapsedText);
            Controls.Add(chkNoOutputFolder);
            Controls.Add(chkStatistics);
            Controls.Add(txtInputFolderPath);
            Controls.Add(btnSelectInputFolder);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DC-Замена";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btnSelectInputFolder;
        private System.Windows.Forms.TextBox txtInputFolderPath;
        private System.Windows.Forms.CheckBox chkStatistics;
        private System.Windows.Forms.CheckBox chkNoOutputFolder;
        private System.Windows.Forms.Label lblElapsedText;
        private System.Windows.Forms.Label lblAlgorithmText;
        private System.Windows.Forms.Label lblPercentText;
        private UI.SmoothProgressBar progressBarMain;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnExecute;
        private System.Windows.Forms.Timer timerExecution;
    }
}