namespace employee_salary_calculate
{
    partial class Form1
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
            this.txtovertimehours = new System.Windows.Forms.TextBox();
            this.txtbasic = new System.Windows.Forms.TextBox();
            this.txtbonus = new System.Windows.Forms.TextBox();
            this.txtname = new System.Windows.Forms.TextBox();
            this.lblnet = new System.Windows.Forms.Label();
            this.lblsalary = new System.Windows.Forms.Label();
            this.lblrent = new System.Windows.Forms.Label();
            this.lblnetsalery = new System.Windows.Forms.Label();
            this.lblgross = new System.Windows.Forms.Label();
            this.lblapartmentrent = new System.Windows.Forms.Label();
            this.btncompute = new System.Windows.Forms.Button();
            this.lblemployeename = new System.Windows.Forms.Label();
            this.lblbasicsalary = new System.Windows.Forms.Label();
            this.lblovertime = new System.Windows.Forms.Label();
            this.lblbous = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtovertimehours
            // 
            this.txtovertimehours.Location = new System.Drawing.Point(243, 165);
            this.txtovertimehours.Name = "txtovertimehours";
            this.txtovertimehours.Size = new System.Drawing.Size(166, 26);
            this.txtovertimehours.TabIndex = 15;
            // 
            // txtbasic
            // 
            this.txtbasic.Location = new System.Drawing.Point(243, 104);
            this.txtbasic.Name = "txtbasic";
            this.txtbasic.Size = new System.Drawing.Size(166, 26);
            this.txtbasic.TabIndex = 14;
            // 
            // txtbonus
            // 
            this.txtbonus.Location = new System.Drawing.Point(243, 222);
            this.txtbonus.Name = "txtbonus";
            this.txtbonus.Size = new System.Drawing.Size(165, 26);
            this.txtbonus.TabIndex = 13;
            // 
            // txtname
            // 
            this.txtname.Location = new System.Drawing.Point(243, 57);
            this.txtname.Name = "txtname";
            this.txtname.Size = new System.Drawing.Size(174, 26);
            this.txtname.TabIndex = 12;
            // 
            // lblnet
            // 
            this.lblnet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblnet.Location = new System.Drawing.Point(699, 234);
            this.lblnet.Name = "lblnet";
            this.lblnet.Size = new System.Drawing.Size(196, 37);
            this.lblnet.TabIndex = 23;
            // 
            // lblsalary
            // 
            this.lblsalary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblsalary.Location = new System.Drawing.Point(699, 177);
            this.lblsalary.Name = "lblsalary";
            this.lblsalary.Size = new System.Drawing.Size(196, 37);
            this.lblsalary.TabIndex = 22;
            // 
            // lblrent
            // 
            this.lblrent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblrent.Location = new System.Drawing.Point(699, 123);
            this.lblrent.Name = "lblrent";
            this.lblrent.Size = new System.Drawing.Size(196, 37);
            this.lblrent.TabIndex = 21;
            // 
            // lblnetsalery
            // 
            this.lblnetsalery.AutoSize = true;
            this.lblnetsalery.Location = new System.Drawing.Point(524, 234);
            this.lblnetsalery.Name = "lblnetsalery";
            this.lblnetsalery.Size = new System.Drawing.Size(77, 20);
            this.lblnetsalery.TabIndex = 19;
            this.lblnetsalery.Text = "net salery";
            // 
            // lblgross
            // 
            this.lblgross.AutoSize = true;
            this.lblgross.Location = new System.Drawing.Point(509, 178);
            this.lblgross.Name = "lblgross";
            this.lblgross.Size = new System.Drawing.Size(97, 20);
            this.lblgross.TabIndex = 18;
            this.lblgross.Text = "Gross salary";
            // 
            // lblapartmentrent
            // 
            this.lblapartmentrent.AutoSize = true;
            this.lblapartmentrent.Location = new System.Drawing.Point(509, 124);
            this.lblapartmentrent.Name = "lblapartmentrent";
            this.lblapartmentrent.Size = new System.Drawing.Size(145, 20);
            this.lblapartmentrent.TabIndex = 17;
            this.lblapartmentrent.Text = "apartment  rent 5%";
            // 
            // btncompute
            // 
            this.btncompute.Location = new System.Drawing.Point(287, 304);
            this.btncompute.Name = "btncompute";
            this.btncompute.Size = new System.Drawing.Size(204, 81);
            this.btncompute.TabIndex = 24;
            this.btncompute.Text = "compute";
            this.btncompute.UseVisualStyleBackColor = true;
            this.btncompute.Click += new System.EventHandler(this.btncompute_Click);
            // 
            // lblemployeename
            // 
            this.lblemployeename.AutoSize = true;
            this.lblemployeename.Location = new System.Drawing.Point(64, 63);
            this.lblemployeename.Name = "lblemployeename";
            this.lblemployeename.Size = new System.Drawing.Size(121, 20);
            this.lblemployeename.TabIndex = 25;
            this.lblemployeename.Text = "employee name";
            // 
            // lblbasicsalary
            // 
            this.lblbasicsalary.AutoSize = true;
            this.lblbasicsalary.Location = new System.Drawing.Point(53, 124);
            this.lblbasicsalary.Name = "lblbasicsalary";
            this.lblbasicsalary.Size = new System.Drawing.Size(91, 20);
            this.lblbasicsalary.TabIndex = 26;
            this.lblbasicsalary.Text = "basic salary";
            // 
            // lblovertime
            // 
            this.lblovertime.AutoSize = true;
            this.lblovertime.Location = new System.Drawing.Point(53, 178);
            this.lblovertime.Name = "lblovertime";
            this.lblovertime.Size = new System.Drawing.Size(113, 20);
            this.lblovertime.TabIndex = 27;
            this.lblovertime.Text = "overtime hours";
            // 
            // lblbous
            // 
            this.lblbous.AutoSize = true;
            this.lblbous.Location = new System.Drawing.Point(64, 234);
            this.lblbous.Name = "lblbous";
            this.lblbous.Size = new System.Drawing.Size(53, 20);
            this.lblbous.TabIndex = 28;
            this.lblbous.Text = "bonus";
            this.lblbous.Click += new System.EventHandler(this.label4_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(993, 549);
            this.Controls.Add(this.lblbous);
            this.Controls.Add(this.lblovertime);
            this.Controls.Add(this.lblbasicsalary);
            this.Controls.Add(this.lblemployeename);
            this.Controls.Add(this.btncompute);
            this.Controls.Add(this.lblnet);
            this.Controls.Add(this.lblsalary);
            this.Controls.Add(this.lblrent);
            this.Controls.Add(this.lblnetsalery);
            this.Controls.Add(this.lblgross);
            this.Controls.Add(this.lblapartmentrent);
            this.Controls.Add(this.txtovertimehours);
            this.Controls.Add(this.txtbasic);
            this.Controls.Add(this.txtbonus);
            this.Controls.Add(this.txtname);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtovertimehours;
        private System.Windows.Forms.TextBox txtbasic;
        private System.Windows.Forms.TextBox txtbonus;
        private System.Windows.Forms.TextBox txtname;
        private System.Windows.Forms.Label lblnet;
        private System.Windows.Forms.Label lblsalary;
        private System.Windows.Forms.Label lblrent;
        private System.Windows.Forms.Label lblnetsalery;
        private System.Windows.Forms.Label lblgross;
        private System.Windows.Forms.Label lblapartmentrent;
        private System.Windows.Forms.Button btncompute;
        private System.Windows.Forms.Label lblemployeename;
        private System.Windows.Forms.Label lblbasicsalary;
        private System.Windows.Forms.Label lblovertime;
        private System.Windows.Forms.Label lblbous;
    }
}

