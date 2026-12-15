namespace Demo_Bất_đồng_bộ_và_Đồng_bộ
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
            label1 = new Label();
            btnBatDongBo_Click = new Button();
            button3 = new Button();
            lblTrangThai = new Label();
            btnDongBo_Click = new Button();
            lblDem = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(302, 62);
            label1.Name = "label1";
            label1.Size = new Size(219, 20);
            label1.TabIndex = 0;
            label1.Text = "Demo Bất đồng bộ và Đồng bộ";
            // 
            // btnBatDongBo_Click
            // 
            btnBatDongBo_Click.Location = new Point(458, 135);
            btnBatDongBo_Click.Name = "btnBatDongBo_Click";
            btnBatDongBo_Click.Size = new Size(248, 68);
            btnBatDongBo_Click.TabIndex = 2;
            btnBatDongBo_Click.Text = "Tải dữ liệu(Bất đồng bộ)";
            btnBatDongBo_Click.UseVisualStyleBackColor = true;
            btnBatDongBo_Click.Click += btnBatDongBo_Click_Click;
            // 
            // button3
            // 
            button3.Location = new Point(302, 327);
            button3.Name = "button3";
            button3.Size = new Size(205, 65);
            button3.TabIndex = 3;
            button3.Text = "Click thử(xem form)";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // lblTrangThai
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.Location = new Point(358, 248);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(0, 20);
            lblTrangThai.TabIndex = 5;
            // 
            // btnDongBo_Click
            // 
            btnDongBo_Click.Location = new Point(121, 135);
            btnDongBo_Click.Name = "btnDongBo_Click";
            btnDongBo_Click.Size = new Size(248, 68);
            btnDongBo_Click.TabIndex = 2;
            btnDongBo_Click.Text = "Tải dữ liệu(Đồng bộ)";
            btnDongBo_Click.UseVisualStyleBackColor = true;
            btnDongBo_Click.Click += btnDongBo_Click_Click;
            // 
            // lblDem
            // 
            lblDem.AutoSize = true;
            lblDem.Location = new Point(383, 421);
            lblDem.Name = "lblDem";
            lblDem.Size = new Size(50, 20);
            lblDem.TabIndex = 6;
            lblDem.Text = "label2";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblDem);
            Controls.Add(lblTrangThai);
            Controls.Add(button3);
            Controls.Add(btnDongBo_Click);
            Controls.Add(btnBatDongBo_Click);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;

    

        private Button button1;
        private Button btnBatDongBo_Click;
        private Button button3;
        private Label lblTrangThai;
        private Button btnDongBo_Click;
        private Label lblDem;
    }
}
