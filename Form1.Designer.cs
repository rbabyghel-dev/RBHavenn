namespace RBHavenn
{
    partial class Rbhavendashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Rbhavendashboard));
            this.tenantbtn = new System.Windows.Forms.Button();
            this.landloardbtn = new System.Windows.Forms.Button();
            this.ContactUsbtn = new System.Windows.Forms.Button();
            this.registerbtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // tenantbtn
            // 
            this.tenantbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tenantbtn.Location = new System.Drawing.Point(318, 345);
            this.tenantbtn.Name = "tenantbtn";
            this.tenantbtn.Size = new System.Drawing.Size(107, 25);
            this.tenantbtn.TabIndex = 0;
            this.tenantbtn.Text = "TENANT";
            this.tenantbtn.UseVisualStyleBackColor = true;
            this.tenantbtn.Click += new System.EventHandler(this.tenantbtn_Click);
            // 
            // landloardbtn
            // 
            this.landloardbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.landloardbtn.Location = new System.Drawing.Point(453, 345);
            this.landloardbtn.Name = "landloardbtn";
            this.landloardbtn.Size = new System.Drawing.Size(115, 23);
            this.landloardbtn.TabIndex = 1;
            this.landloardbtn.Text = "LANDLORD";
            this.landloardbtn.UseVisualStyleBackColor = true;
            this.landloardbtn.Click += new System.EventHandler(this.landloardbtn_Click);
            // 
            // ContactUsbtn
            // 
            this.ContactUsbtn.Location = new System.Drawing.Point(649, 29);
            this.ContactUsbtn.Name = "ContactUsbtn";
            this.ContactUsbtn.Size = new System.Drawing.Size(100, 23);
            this.ContactUsbtn.TabIndex = 3;
            this.ContactUsbtn.Text = "Contact Us";
            this.ContactUsbtn.UseVisualStyleBackColor = true;
            this.ContactUsbtn.Click += new System.EventHandler(this.button4_Click);
            // 
            // registerbtn
            // 
            this.registerbtn.Location = new System.Drawing.Point(758, 28);
            this.registerbtn.Name = "registerbtn";
            this.registerbtn.Size = new System.Drawing.Size(75, 24);
            this.registerbtn.TabIndex = 4;
            this.registerbtn.Text = "Register";
            this.registerbtn.UseVisualStyleBackColor = true;
            // 
            // Rbhavendashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(878, 466);
            this.Controls.Add(this.registerbtn);
            this.Controls.Add(this.ContactUsbtn);
            this.Controls.Add(this.landloardbtn);
            this.Controls.Add(this.tenantbtn);
            this.Name = "Rbhavendashboard";
            this.Text = "Rbhavendashboard";
            this.Load += new System.EventHandler(this.Rbhavendashboard_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button tenantbtn;
        private System.Windows.Forms.Button landloardbtn;
        private System.Windows.Forms.Button ContactUsbtn;
        private System.Windows.Forms.Button registerbtn;
    }
}

