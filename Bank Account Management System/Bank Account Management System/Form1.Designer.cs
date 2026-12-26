namespace Bank_Account_Management_System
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
            this.btnsaves = new System.Windows.Forms.Button();
            this.lblcounts = new System.Windows.Forms.Label();
            this.lblcount = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btntotal = new System.Windows.Forms.Button();
            this.btnclear = new System.Windows.Forms.Button();
            this.btndelete = new System.Windows.Forms.Button();
            this.btnupdate = new System.Windows.Forms.Button();
            this.txtacountname = new System.Windows.Forms.TextBox();
            this.txtdeposit = new System.Windows.Forms.TextBox();
            this.txtdata = new System.Windows.Forms.TextBox();
            this.txtacountid = new System.Windows.Forms.TextBox();
            this.lbldatacreated = new System.Windows.Forms.Label();
            this.lbldeposit = new System.Windows.Forms.Label();
            this.lblacountname = new System.Windows.Forms.Label();
            this.lblacountid = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnsaves
            // 
            this.btnsaves.Location = new System.Drawing.Point(87, 276);
            this.btnsaves.Name = "btnsaves";
            this.btnsaves.Size = new System.Drawing.Size(127, 51);
            this.btnsaves.TabIndex = 33;
            this.btnsaves.Text = "save";
            this.btnsaves.UseVisualStyleBackColor = true;
            this.btnsaves.Click += new System.EventHandler(this.btnsaves_Click);
            // 
            // lblcounts
            // 
            this.lblcounts.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblcounts.Location = new System.Drawing.Point(886, 328);
            this.lblcounts.Name = "lblcounts";
            this.lblcounts.Size = new System.Drawing.Size(131, 39);
            this.lblcounts.TabIndex = 31;
            // 
            // lblcount
            // 
            this.lblcount.AutoSize = true;
            this.lblcount.Location = new System.Drawing.Point(756, 347);
            this.lblcount.Name = "lblcount";
            this.lblcount.Size = new System.Drawing.Size(84, 20);
            this.lblcount.TabIndex = 30;
            this.lblcount.Text = "total count";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(59, 398);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(821, 245);
            this.dataGridView1.TabIndex = 29;
            // 
            // btntotal
            // 
            this.btntotal.Location = new System.Drawing.Point(868, 272);
            this.btntotal.Name = "btntotal";
            this.btntotal.Size = new System.Drawing.Size(149, 55);
            this.btntotal.TabIndex = 28;
            this.btntotal.Text = "total count";
            this.btntotal.UseVisualStyleBackColor = true;
            this.btntotal.Click += new System.EventHandler(this.btntotal_Click);
            // 
            // btnclear
            // 
            this.btnclear.Location = new System.Drawing.Point(698, 276);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(132, 46);
            this.btnclear.TabIndex = 27;
            this.btnclear.Text = "clear";
            this.btnclear.UseVisualStyleBackColor = true;
            this.btnclear.Click += new System.EventHandler(this.btnclear_Click);
            // 
            // btndelete
            // 
            this.btndelete.Location = new System.Drawing.Point(504, 275);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(135, 52);
            this.btndelete.TabIndex = 26;
            this.btndelete.Text = "delete";
            this.btndelete.UseVisualStyleBackColor = true;
            this.btndelete.Click += new System.EventHandler(this.btndelete_Click);
            // 
            // btnupdate
            // 
            this.btnupdate.Location = new System.Drawing.Point(310, 276);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(127, 51);
            this.btnupdate.TabIndex = 25;
            this.btnupdate.Text = "update";
            this.btnupdate.UseVisualStyleBackColor = true;
            this.btnupdate.Click += new System.EventHandler(this.btnupdate_Click);
            // 
            // txtacountname
            // 
            this.txtacountname.Location = new System.Drawing.Point(183, 102);
            this.txtacountname.Name = "txtacountname";
            this.txtacountname.Size = new System.Drawing.Size(254, 26);
            this.txtacountname.TabIndex = 32;
            // 
            // txtdeposit
            // 
            this.txtdeposit.Location = new System.Drawing.Point(183, 150);
            this.txtdeposit.Name = "txtdeposit";
            this.txtdeposit.Size = new System.Drawing.Size(254, 26);
            this.txtdeposit.TabIndex = 24;
            // 
            // txtdata
            // 
            this.txtdata.Location = new System.Drawing.Point(183, 212);
            this.txtdata.Name = "txtdata";
            this.txtdata.Size = new System.Drawing.Size(254, 26);
            this.txtdata.TabIndex = 23;
            // 
            // txtacountid
            // 
            this.txtacountid.Location = new System.Drawing.Point(183, 54);
            this.txtacountid.Name = "txtacountid";
            this.txtacountid.Size = new System.Drawing.Size(254, 26);
            this.txtacountid.TabIndex = 22;
            // 
            // lbldatacreated
            // 
            this.lbldatacreated.AutoSize = true;
            this.lbldatacreated.Location = new System.Drawing.Point(69, 218);
            this.lbldatacreated.Name = "lbldatacreated";
            this.lbldatacreated.Size = new System.Drawing.Size(99, 20);
            this.lbldatacreated.TabIndex = 21;
            this.lbldatacreated.Text = "data created";
            // 
            // lbldeposit
            // 
            this.lbldeposit.AutoSize = true;
            this.lbldeposit.Location = new System.Drawing.Point(83, 150);
            this.lbldeposit.Name = "lbldeposit";
            this.lbldeposit.Size = new System.Drawing.Size(61, 20);
            this.lbldeposit.TabIndex = 20;
            this.lbldeposit.Text = "deposit";
            // 
            // lblacountname
            // 
            this.lblacountname.AutoSize = true;
            this.lblacountname.Location = new System.Drawing.Point(69, 102);
            this.lblacountname.Name = "lblacountname";
            this.lblacountname.Size = new System.Drawing.Size(106, 20);
            this.lblacountname.TabIndex = 19;
            this.lblacountname.Text = "accountname";
            // 
            // lblacountid
            // 
            this.lblacountid.AutoSize = true;
            this.lblacountid.Location = new System.Drawing.Point(83, 43);
            this.lblacountid.Name = "lblacountid";
            this.lblacountid.Size = new System.Drawing.Size(70, 20);
            this.lblacountid.TabIndex = 18;
            this.lblacountid.Text = "acountid";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1227, 679);
            this.Controls.Add(this.btnsaves);
            this.Controls.Add(this.lblcounts);
            this.Controls.Add(this.lblcount);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btntotal);
            this.Controls.Add(this.btnclear);
            this.Controls.Add(this.btndelete);
            this.Controls.Add(this.btnupdate);
            this.Controls.Add(this.txtacountname);
            this.Controls.Add(this.txtdeposit);
            this.Controls.Add(this.txtdata);
            this.Controls.Add(this.txtacountid);
            this.Controls.Add(this.lbldatacreated);
            this.Controls.Add(this.lbldeposit);
            this.Controls.Add(this.lblacountname);
            this.Controls.Add(this.lblacountid);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnsaves;
        private System.Windows.Forms.Label lblcounts;
        private System.Windows.Forms.Label lblcount;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btntotal;
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.Button btndelete;
        private System.Windows.Forms.Button btnupdate;
        private System.Windows.Forms.TextBox txtacountname;
        private System.Windows.Forms.TextBox txtdeposit;
        private System.Windows.Forms.TextBox txtdata;
        private System.Windows.Forms.TextBox txtacountid;
        private System.Windows.Forms.Label lbldatacreated;
        private System.Windows.Forms.Label lbldeposit;
        private System.Windows.Forms.Label lblacountname;
        private System.Windows.Forms.Label lblacountid;
    }
}

