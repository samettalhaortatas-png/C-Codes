namespace SinifCalismasi.Formlar
{
    partial class frmKüp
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
            this.label1 = new System.Windows.Forms.Label();
            this.txtAyrıt = new System.Windows.Forms.TextBox();
            this.btnAlan = new System.Windows.Forms.Button();
            this.btnCevre = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblAlan = new System.Windows.Forms.Label();
            this.lblCevre = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblHacim = new System.Windows.Forms.Label();
            this.btnHacim = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(24, 53);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(118, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Bir ayrıt uzunluğu :";
            // 
            // txtAyrıt
            // 
            this.txtAyrıt.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtAyrıt.Location = new System.Drawing.Point(148, 50);
            this.txtAyrıt.Name = "txtAyrıt";
            this.txtAyrıt.Size = new System.Drawing.Size(100, 25);
            this.txtAyrıt.TabIndex = 1;
            // 
            // btnAlan
            // 
            this.btnAlan.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAlan.Location = new System.Drawing.Point(56, 190);
            this.btnAlan.Name = "btnAlan";
            this.btnAlan.Size = new System.Drawing.Size(79, 45);
            this.btnAlan.TabIndex = 2;
            this.btnAlan.Text = "Alan Hesapla";
            this.btnAlan.UseVisualStyleBackColor = true;
            this.btnAlan.Click += new System.EventHandler(this.btnAlan_Click);
            // 
            // btnCevre
            // 
            this.btnCevre.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnCevre.Location = new System.Drawing.Point(159, 190);
            this.btnCevre.Name = "btnCevre";
            this.btnCevre.Size = new System.Drawing.Size(79, 45);
            this.btnCevre.TabIndex = 3;
            this.btnCevre.Text = "Çevre Hesapla";
            this.btnCevre.UseVisualStyleBackColor = true;
            this.btnCevre.Click += new System.EventHandler(this.btnCevre_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(303, 34);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(43, 17);
            this.label2.TabIndex = 4;
            this.label2.Text = "Alan :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(303, 84);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 17);
            this.label3.TabIndex = 5;
            this.label3.Text = "Çevre :";
            // 
            // lblAlan
            // 
            this.lblAlan.AutoSize = true;
            this.lblAlan.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAlan.Location = new System.Drawing.Point(381, 34);
            this.lblAlan.Name = "lblAlan";
            this.lblAlan.Size = new System.Drawing.Size(15, 17);
            this.lblAlan.TabIndex = 6;
            this.lblAlan.Text = "0";
            // 
            // lblCevre
            // 
            this.lblCevre.AutoSize = true;
            this.lblCevre.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblCevre.Location = new System.Drawing.Point(381, 84);
            this.lblCevre.Name = "lblCevre";
            this.lblCevre.Size = new System.Drawing.Size(15, 17);
            this.lblCevre.TabIndex = 7;
            this.lblCevre.Text = "0";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(303, 136);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 17);
            this.label4.TabIndex = 5;
            this.label4.Text = "Hacim :";
            this.label4.Click += new System.EventHandler(this.label3_Click);
            // 
            // lblHacim
            // 
            this.lblHacim.AutoSize = true;
            this.lblHacim.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHacim.Location = new System.Drawing.Point(381, 136);
            this.lblHacim.Name = "lblHacim";
            this.lblHacim.Size = new System.Drawing.Size(15, 17);
            this.lblHacim.TabIndex = 7;
            this.lblHacim.Text = "0";
            // 
            // btnHacim
            // 
            this.btnHacim.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnHacim.Location = new System.Drawing.Point(256, 190);
            this.btnHacim.Name = "btnHacim";
            this.btnHacim.Size = new System.Drawing.Size(79, 45);
            this.btnHacim.TabIndex = 3;
            this.btnHacim.Text = "Hacim Hesapla";
            this.btnHacim.UseVisualStyleBackColor = true;
            this.btnHacim.Click += new System.EventHandler(this.btnHacim_Click);
            // 
            // frmKüp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Aquamarine;
            this.ClientSize = new System.Drawing.Size(452, 260);
            this.Controls.Add(this.lblHacim);
            this.Controls.Add(this.lblCevre);
            this.Controls.Add(this.lblAlan);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnHacim);
            this.Controls.Add(this.btnCevre);
            this.Controls.Add(this.btnAlan);
            this.Controls.Add(this.txtAyrıt);
            this.Controls.Add(this.label1);
            this.Name = "frmKüp";
            this.Text = "Küp";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmKüp_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtAyrıt;
        private System.Windows.Forms.Button btnAlan;
        private System.Windows.Forms.Button btnCevre;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblAlan;
        private System.Windows.Forms.Label lblCevre;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblHacim;
        private System.Windows.Forms.Button btnHacim;
    }
}