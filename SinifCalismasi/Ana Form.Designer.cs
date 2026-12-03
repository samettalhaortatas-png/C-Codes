namespace SinifCalismasi
{
    partial class Ana_Form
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
            this.btnUcgen = new System.Windows.Forms.Button();
            this.btnDikdortgen = new System.Windows.Forms.Button();
            this.btnKare = new System.Windows.Forms.Button();
            this.btnDaire = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnUcgen
            // 
            this.btnUcgen.Location = new System.Drawing.Point(114, 61);
            this.btnUcgen.Name = "btnUcgen";
            this.btnUcgen.Size = new System.Drawing.Size(115, 62);
            this.btnUcgen.TabIndex = 0;
            this.btnUcgen.Text = "Üçgen";
            this.btnUcgen.UseVisualStyleBackColor = true;
            this.btnUcgen.Click += new System.EventHandler(this.btnUcgen_Click);
            // 
            // btnDikdortgen
            // 
            this.btnDikdortgen.Location = new System.Drawing.Point(284, 61);
            this.btnDikdortgen.Name = "btnDikdortgen";
            this.btnDikdortgen.Size = new System.Drawing.Size(115, 62);
            this.btnDikdortgen.TabIndex = 0;
            this.btnDikdortgen.Text = "Dikdörtgen";
            this.btnDikdortgen.UseVisualStyleBackColor = true;
            this.btnDikdortgen.Click += new System.EventHandler(this.btnDikdortgen_Click);
            // 
            // btnKare
            // 
            this.btnKare.Location = new System.Drawing.Point(455, 61);
            this.btnKare.Name = "btnKare";
            this.btnKare.Size = new System.Drawing.Size(115, 62);
            this.btnKare.TabIndex = 0;
            this.btnKare.Text = "Kare";
            this.btnKare.UseVisualStyleBackColor = true;
            this.btnKare.Click += new System.EventHandler(this.btnKare_Click);
            // 
            // btnDaire
            // 
            this.btnDaire.Location = new System.Drawing.Point(203, 148);
            this.btnDaire.Name = "btnDaire";
            this.btnDaire.Size = new System.Drawing.Size(115, 62);
            this.btnDaire.TabIndex = 0;
            this.btnDaire.Text = "Daire";
            this.btnDaire.UseVisualStyleBackColor = true;
            this.btnDaire.Click += new System.EventHandler(this.btnDaire_Click);
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(374, 148);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(115, 62);
            this.button5.TabIndex = 0;
            this.button5.Text = "Küp";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // Ana_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.ClientSize = new System.Drawing.Size(719, 403);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.btnKare);
            this.Controls.Add(this.btnDaire);
            this.Controls.Add(this.btnDikdortgen);
            this.Controls.Add(this.btnUcgen);
            this.Name = "Ana_Form";
            this.Text = "Ana Form";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnUcgen;
        private System.Windows.Forms.Button btnDikdortgen;
        private System.Windows.Forms.Button btnKare;
        private System.Windows.Forms.Button btnDaire;
        private System.Windows.Forms.Button button5;
    }
}