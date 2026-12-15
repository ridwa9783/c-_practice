namespace student_result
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
            this.lblstudentname = new System.Windows.Forms.Label();
            this.lblprogrmingmarks = new System.Windows.Forms.Label();
            this.lbldatabase = new System.Windows.Forms.Label();
            this.lblnetworking = new System.Windows.Forms.Label();
            this.txtstudentname = new System.Windows.Forms.TextBox();
            this.txtnetworking = new System.Windows.Forms.TextBox();
            this.txtprogrmig = new System.Windows.Forms.TextBox();
            this.txtdatabase = new System.Windows.Forms.TextBox();
            this.lbltotal = new System.Windows.Forms.Label();
            this.lblaverage = new System.Windows.Forms.Label();
            this.lblgarde = new System.Windows.Forms.Label();
            this.lblresult = new System.Windows.Forms.Label();
            this.lbltotalmarks = new System.Windows.Forms.Label();
            this.lblavrg = new System.Windows.Forms.Label();
            this.lblgard = new System.Windows.Forms.Label();
            this.lblstatus = new System.Windows.Forms.Label();
            this.btncalculate = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblstudentname
            // 
            this.lblstudentname.AutoSize = true;
            this.lblstudentname.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblstudentname.Location = new System.Drawing.Point(23, 68);
            this.lblstudentname.Name = "lblstudentname";
            this.lblstudentname.Size = new System.Drawing.Size(157, 29);
            this.lblstudentname.TabIndex = 0;
            this.lblstudentname.Text = "student name";
            // 
            // lblprogrmingmarks
            // 
            this.lblprogrmingmarks.AutoSize = true;
            this.lblprogrmingmarks.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblprogrmingmarks.Location = new System.Drawing.Point(12, 119);
            this.lblprogrmingmarks.Name = "lblprogrmingmarks";
            this.lblprogrmingmarks.Size = new System.Drawing.Size(214, 29);
            this.lblprogrmingmarks.TabIndex = 1;
            this.lblprogrmingmarks.Text = "programing marks:";
            // 
            // lbldatabase
            // 
            this.lbldatabase.AutoSize = true;
            this.lbldatabase.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbldatabase.Location = new System.Drawing.Point(12, 180);
            this.lbldatabase.Name = "lbldatabase";
            this.lbldatabase.Size = new System.Drawing.Size(189, 29);
            this.lbldatabase.TabIndex = 2;
            this.lbldatabase.Text = "database marks:";
            // 
            // lblnetworking
            // 
            this.lblnetworking.AutoSize = true;
            this.lblnetworking.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblnetworking.Location = new System.Drawing.Point(10, 237);
            this.lblnetworking.Name = "lblnetworking";
            this.lblnetworking.Size = new System.Drawing.Size(208, 29);
            this.lblnetworking.TabIndex = 3;
            this.lblnetworking.Text = "networking marks:";
            this.lblnetworking.Click += new System.EventHandler(this.label4_Click);
            // 
            // txtstudentname
            // 
            this.txtstudentname.Location = new System.Drawing.Point(224, 72);
            this.txtstudentname.Name = "txtstudentname";
            this.txtstudentname.Size = new System.Drawing.Size(174, 26);
            this.txtstudentname.TabIndex = 4;
            // 
            // txtnetworking
            // 
            this.txtnetworking.Location = new System.Drawing.Point(232, 237);
            this.txtnetworking.Name = "txtnetworking";
            this.txtnetworking.Size = new System.Drawing.Size(157, 26);
            this.txtnetworking.TabIndex = 5;
            // 
            // txtprogrmig
            // 
            this.txtprogrmig.Location = new System.Drawing.Point(232, 123);
            this.txtprogrmig.Name = "txtprogrmig";
            this.txtprogrmig.Size = new System.Drawing.Size(166, 26);
            this.txtprogrmig.TabIndex = 6;
            // 
            // txtdatabase
            // 
            this.txtdatabase.Location = new System.Drawing.Point(224, 180);
            this.txtdatabase.Name = "txtdatabase";
            this.txtdatabase.Size = new System.Drawing.Size(166, 26);
            this.txtdatabase.TabIndex = 7;
            this.txtdatabase.TextChanged += new System.EventHandler(this.textBox4_TextChanged);
            // 
            // lbltotal
            // 
            this.lbltotal.AutoSize = true;
            this.lbltotal.Location = new System.Drawing.Point(80, 414);
            this.lbltotal.Name = "lbltotal";
            this.lbltotal.Size = new System.Drawing.Size(91, 20);
            this.lbltotal.TabIndex = 8;
            this.lbltotal.Text = "total marks:";
            // 
            // lblaverage
            // 
            this.lblaverage.AutoSize = true;
            this.lblaverage.Location = new System.Drawing.Point(80, 469);
            this.lblaverage.Name = "lblaverage";
            this.lblaverage.Size = new System.Drawing.Size(70, 20);
            this.lblaverage.TabIndex = 9;
            this.lblaverage.Text = "average:";
            // 
            // lblgarde
            // 
            this.lblgarde.AutoSize = true;
            this.lblgarde.Location = new System.Drawing.Point(80, 520);
            this.lblgarde.Name = "lblgarde";
            this.lblgarde.Size = new System.Drawing.Size(54, 20);
            this.lblgarde.TabIndex = 10;
            this.lblgarde.Text = "grade:";
            // 
            // lblresult
            // 
            this.lblresult.AutoSize = true;
            this.lblresult.Location = new System.Drawing.Point(80, 574);
            this.lblresult.Name = "lblresult";
            this.lblresult.Size = new System.Drawing.Size(100, 20);
            this.lblresult.TabIndex = 11;
            this.lblresult.Text = "result status:";
            // 
            // lbltotalmarks
            // 
            this.lbltotalmarks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbltotalmarks.Location = new System.Drawing.Point(380, 413);
            this.lbltotalmarks.Name = "lbltotalmarks";
            this.lbltotalmarks.Size = new System.Drawing.Size(196, 37);
            this.lbltotalmarks.TabIndex = 12;
            // 
            // lblavrg
            // 
            this.lblavrg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblavrg.Location = new System.Drawing.Point(380, 469);
            this.lblavrg.Name = "lblavrg";
            this.lblavrg.Size = new System.Drawing.Size(196, 37);
            this.lblavrg.TabIndex = 13;
            this.lblavrg.Click += new System.EventHandler(this.label10_Click);
            // 
            // lblgard
            // 
            this.lblgard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblgard.Location = new System.Drawing.Point(380, 520);
            this.lblgard.Name = "lblgard";
            this.lblgard.Size = new System.Drawing.Size(196, 37);
            this.lblgard.TabIndex = 14;
            // 
            // lblstatus
            // 
            this.lblstatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblstatus.Location = new System.Drawing.Point(380, 573);
            this.lblstatus.Name = "lblstatus";
            this.lblstatus.Size = new System.Drawing.Size(196, 37);
            this.lblstatus.TabIndex = 15;
            // 
            // btncalculate
            // 
            this.btncalculate.Location = new System.Drawing.Point(185, 308);
            this.btncalculate.Name = "btncalculate";
            this.btncalculate.Size = new System.Drawing.Size(236, 68);
            this.btncalculate.TabIndex = 16;
            this.btncalculate.Text = "calculate result";
            this.btncalculate.UseVisualStyleBackColor = true;
            this.btncalculate.Click += new System.EventHandler(this.btncalculate_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1037, 691);
            this.Controls.Add(this.btncalculate);
            this.Controls.Add(this.lblstatus);
            this.Controls.Add(this.lblgard);
            this.Controls.Add(this.lblavrg);
            this.Controls.Add(this.lbltotalmarks);
            this.Controls.Add(this.lblresult);
            this.Controls.Add(this.lblgarde);
            this.Controls.Add(this.lblaverage);
            this.Controls.Add(this.lbltotal);
            this.Controls.Add(this.txtdatabase);
            this.Controls.Add(this.txtprogrmig);
            this.Controls.Add(this.txtnetworking);
            this.Controls.Add(this.txtstudentname);
            this.Controls.Add(this.lblnetworking);
            this.Controls.Add(this.lbldatabase);
            this.Controls.Add(this.lblprogrmingmarks);
            this.Controls.Add(this.lblstudentname);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblstudentname;
        private System.Windows.Forms.Label lblprogrmingmarks;
        private System.Windows.Forms.Label lbldatabase;
        private System.Windows.Forms.Label lblnetworking;
        private System.Windows.Forms.TextBox txtstudentname;
        private System.Windows.Forms.TextBox txtnetworking;
        private System.Windows.Forms.TextBox txtprogrmig;
        private System.Windows.Forms.TextBox txtdatabase;
        private System.Windows.Forms.Label lbltotal;
        private System.Windows.Forms.Label lblaverage;
        private System.Windows.Forms.Label lblgarde;
        private System.Windows.Forms.Label lblresult;
        private System.Windows.Forms.Label lbltotalmarks;
        private System.Windows.Forms.Label lblavrg;
        private System.Windows.Forms.Label lblgard;
        private System.Windows.Forms.Label lblstatus;
        private System.Windows.Forms.Button btncalculate;
    }
}

