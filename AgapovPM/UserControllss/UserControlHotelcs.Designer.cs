namespace AgapovPM.UserControllss
{
    partial class UserControlHotelcs
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.fullName = new System.Windows.Forms.Label();
            this.gender = new System.Windows.Forms.Label();
            this.birthday = new System.Windows.Forms.Label();
            this.visitCount = new System.Windows.Forms.Label();
            this.status = new System.Windows.Forms.Label();
            this.buttonHistory = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // fullName
            // 
            this.fullName.AutoSize = true;
            this.fullName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.fullName.Location = new System.Drawing.Point(20, 23);
            this.fullName.Name = "fullName";
            this.fullName.Size = new System.Drawing.Size(66, 25);
            this.fullName.TabIndex = 0;
            this.fullName.Text = "ФИО:";
            // 
            // gender
            // 
            this.gender.AutoSize = true;
            this.gender.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.gender.Location = new System.Drawing.Point(20, 62);
            this.gender.Name = "gender";
            this.gender.Size = new System.Drawing.Size(55, 25);
            this.gender.TabIndex = 1;
            this.gender.Text = "Пол:";
            // 
            // birthday
            // 
            this.birthday.AutoSize = true;
            this.birthday.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.birthday.Location = new System.Drawing.Point(20, 96);
            this.birthday.Name = "birthday";
            this.birthday.Size = new System.Drawing.Size(167, 25);
            this.birthday.TabIndex = 2;
            this.birthday.Text = "Дата рождения:";
            // 
            // visitCount
            // 
            this.visitCount.AutoSize = true;
            this.visitCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.visitCount.Location = new System.Drawing.Point(20, 137);
            this.visitCount.Name = "visitCount";
            this.visitCount.Size = new System.Drawing.Size(287, 25);
            this.visitCount.TabIndex = 3;
            this.visitCount.Text = "Сколько раз останавливался:";
            // 
            // status
            // 
            this.status.AutoSize = true;
            this.status.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.status.Location = new System.Drawing.Point(436, 23);
            this.status.Name = "status";
            this.status.Size = new System.Drawing.Size(84, 25);
            this.status.TabIndex = 4;
            this.status.Text = "Статус:";
            // 
            // buttonHistory
            // 
            this.buttonHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(100)))), ((int)(((byte)(254)))));
            this.buttonHistory.Location = new System.Drawing.Point(822, 129);
            this.buttonHistory.Name = "buttonHistory";
            this.buttonHistory.Size = new System.Drawing.Size(135, 33);
            this.buttonHistory.TabIndex = 5;
            this.buttonHistory.Text = "История";
            this.buttonHistory.UseVisualStyleBackColor = false;
            this.buttonHistory.Click += new System.EventHandler(this.buttonHistory_Click);
            // 
            // UserControlHotelcs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(254)))), ((int)(((byte)(57)))));
            this.Controls.Add(this.buttonHistory);
            this.Controls.Add(this.status);
            this.Controls.Add(this.visitCount);
            this.Controls.Add(this.birthday);
            this.Controls.Add(this.gender);
            this.Controls.Add(this.fullName);
            this.Name = "UserControlHotelcs";
            this.Size = new System.Drawing.Size(977, 177);
            this.Load += new System.EventHandler(this.UserControlHotelcs_Load);
            this.Click += new System.EventHandler(this.UserControlHotelcs_Click);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label fullName;
        private System.Windows.Forms.Label gender;
        private System.Windows.Forms.Label birthday;
        private System.Windows.Forms.Label visitCount;
        private System.Windows.Forms.Label status;
        private System.Windows.Forms.Button buttonHistory;
    }
}
