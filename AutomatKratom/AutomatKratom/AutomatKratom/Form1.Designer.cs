namespace AutomatKratom
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tlpProdukty = new System.Windows.Forms.TableLayoutPanel();
            this.pnlPravy = new System.Windows.Forms.Panel();
            this.gbLog = new System.Windows.Forms.GroupBox();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.btnKoupit = new System.Windows.Forms.Button();
            this.gbFinance = new System.Windows.Forms.GroupBox();
            this.btnVratit = new System.Windows.Forms.Button();
            this.lblVraceni = new System.Windows.Forms.Label();
            this.lblCena = new System.Windows.Forms.Label();
            this.lblKredit = new System.Windows.Forms.Label();
            this.btn500 = new System.Windows.Forms.Button();
            this.btn200 = new System.Windows.Forms.Button();
            this.btn100 = new System.Windows.Forms.Button();
            this.btn50 = new System.Windows.Forms.Button();
            this.gbKosik = new System.Windows.Forms.GroupBox();
            this.lstKosik = new System.Windows.Forms.ListBox();
            this.gbVek = new System.Windows.Forms.GroupBox();
            this.lblStavVeku = new System.Windows.Forms.Label();
            this.btnNacistOP = new System.Windows.Forms.Button();
            this.chkVek = new System.Windows.Forms.CheckBox();
            this.pnlPravy.SuspendLayout();
            this.gbLog.SuspendLayout();
            this.gbFinance.SuspendLayout();
            this.gbKosik.SuspendLayout();
            this.gbVek.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpProdukty
            // 
            this.tlpProdukty.ColumnCount = 3;
            this.tlpProdukty.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpProdukty.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpProdukty.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpProdukty.Location = new System.Drawing.Point(12, 12);
            this.tlpProdukty.Name = "tlpProdukty";
            this.tlpProdukty.RowCount = 4;
            this.tlpProdukty.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpProdukty.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpProdukty.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpProdukty.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpProdukty.Size = new System.Drawing.Size(840, 596);
            this.tlpProdukty.TabIndex = 0;
            // 
            // pnlPravy
            // 
            this.pnlPravy.Controls.Add(this.gbLog);
            this.pnlPravy.Controls.Add(this.btnKoupit);
            this.pnlPravy.Controls.Add(this.gbFinance);
            this.pnlPravy.Controls.Add(this.gbKosik);
            this.pnlPravy.Controls.Add(this.gbVek);
            this.pnlPravy.Location = new System.Drawing.Point(864, 12);
            this.pnlPravy.Name = "pnlPravy";
            this.pnlPravy.Size = new System.Drawing.Size(274, 596);
            this.pnlPravy.TabIndex = 1;
            // 
            // gbLog
            // 
            this.gbLog.Controls.Add(this.txtLog);
            this.gbLog.ForeColor = System.Drawing.Color.Silver;
            this.gbLog.Location = new System.Drawing.Point(0, 465);
            this.gbLog.Name = "gbLog";
            this.gbLog.Size = new System.Drawing.Size(274, 131);
            this.gbLog.TabIndex = 4;
            this.gbLog.TabStop = false;
            this.gbLog.Text = "STAV / SYSTÉMOVÝ LOG";
            // 
            // txtLog
            // 
            this.txtLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(21)))), ((int)(((byte)(19)))));
            this.txtLog.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLog.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.txtLog.ForeColor = System.Drawing.Color.LightGray;
            this.txtLog.Location = new System.Drawing.Point(10, 22);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.Size = new System.Drawing.Size(254, 98);
            this.txtLog.TabIndex = 0;
            this.txtLog.Text = " ";
            // 
            // btnKoupit
            // 
            this.btnKoupit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(160)))), ((int)(((byte)(71)))));
            this.btnKoupit.FlatAppearance.BorderSize = 0;
            this.btnKoupit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKoupit.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnKoupit.ForeColor = System.Drawing.Color.White;
            this.btnKoupit.Location = new System.Drawing.Point(0, 401);
            this.btnKoupit.Name = "btnKoupit";
            this.btnKoupit.Size = new System.Drawing.Size(274, 54);
            this.btnKoupit.TabIndex = 3;
            this.btnKoupit.Text = "🛒 KOUPIT A VYDAT";
            this.btnKoupit.UseVisualStyleBackColor = false;
            // 
            // gbFinance
            // 
            this.gbFinance.Controls.Add(this.btnVratit);
            this.gbFinance.Controls.Add(this.lblVraceni);
            this.gbFinance.Controls.Add(this.lblCena);
            this.gbFinance.Controls.Add(this.lblKredit);
            this.gbFinance.Controls.Add(this.btn500);
            this.gbFinance.Controls.Add(this.btn200);
            this.gbFinance.Controls.Add(this.btn100);
            this.gbFinance.Controls.Add(this.btn50);
            this.gbFinance.ForeColor = System.Drawing.Color.Silver;
            this.gbFinance.Location = new System.Drawing.Point(0, 226);
            this.gbFinance.Name = "gbFinance";
            this.gbFinance.Size = new System.Drawing.Size(274, 165);
            this.gbFinance.TabIndex = 2;
            this.gbFinance.TabStop = false;
            this.gbFinance.Text = "FINANCE & PLATBA";
            // 
            // btnVratit
            // 
            this.btnVratit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(50)))), ((int)(((byte)(47)))));
            this.btnVratit.FlatAppearance.BorderColor = System.Drawing.Color.DimGray;
            this.btnVratit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVratit.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnVratit.ForeColor = System.Drawing.Color.White;
            this.btnVratit.Location = new System.Drawing.Point(165, 114);
            this.btnVratit.Name = "btnVratit";
            this.btnVratit.Size = new System.Drawing.Size(98, 34);
            this.btnVratit.TabIndex = 0;
            this.btnVratit.Text = "Vrátit peníze";
            this.btnVratit.UseVisualStyleBackColor = false;
            // 
            // lblVraceni
            // 
            this.lblVraceni.AutoSize = true;
            this.lblVraceni.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.lblVraceni.Location = new System.Drawing.Point(10, 122);
            this.lblVraceni.Name = "lblVraceni";
            this.lblVraceni.Size = new System.Drawing.Size(64, 17);
            this.lblVraceni.TabIndex = 1;
            this.lblVraceni.Text = "K vrácení: 0";
            // 
            // lblCena
            // 
            this.lblCena.AutoSize = true;
            this.lblCena.ForeColor = System.Drawing.Color.White;
            this.lblCena.Location = new System.Drawing.Point(10, 90);
            this.lblCena.Name = "lblCena";
            this.lblCena.Size = new System.Drawing.Size(127, 17);
            this.lblCena.TabIndex = 2;
            this.lblCena.Text = "Cena celkem: 0";
            // 
            // lblKredit
            // 
            this.lblKredit.AutoSize = true;
            this.lblKredit.ForeColor = System.Drawing.Color.White;
            this.lblKredit.Location = new System.Drawing.Point(10, 64);
            this.lblKredit.Name = "lblKredit";
            this.lblKredit.Size = new System.Drawing.Size(136, 17);
            this.lblKredit.TabIndex = 3;
            this.lblKredit.Text = "Vložený kredit: 0";
            // 
            // btn500
            // 
            this.btn500.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(50)))), ((int)(((byte)(47)))));
            this.btn500.FlatAppearance.BorderColor = System.Drawing.Color.DimGray;
            this.btn500.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn500.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.btn500.ForeColor = System.Drawing.Color.White;
            this.btn500.Location = new System.Drawing.Point(203, 24);
            this.btn500.Name = "btn500";
            this.btn500.Size = new System.Drawing.Size(60, 28);
            this.btn500.TabIndex = 4;
            this.btn500.Text = "+500 Kč";
            this.btn500.UseVisualStyleBackColor = false;
            // 
            // btn200
            // 
            this.btn200.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(50)))), ((int)(((byte)(47)))));
            this.btn200.FlatAppearance.BorderColor = System.Drawing.Color.DimGray;
            this.btn200.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn200.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.btn200.ForeColor = System.Drawing.Color.White;
            this.btn200.Location = new System.Drawing.Point(138, 24);
            this.btn200.Name = "btn200";
            this.btn200.Size = new System.Drawing.Size(60, 28);
            this.btn200.TabIndex = 5;
            this.btn200.Text = "+200 Kč";
            this.btn200.UseVisualStyleBackColor = false;
            // 
            // btn100
            // 
            this.btn100.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(50)))), ((int)(((byte)(47)))));
            this.btn100.FlatAppearance.BorderColor = System.Drawing.Color.DimGray;
            this.btn100.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn100.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.btn100.ForeColor = System.Drawing.Color.White;
            this.btn100.Location = new System.Drawing.Point(73, 24);
            this.btn100.Name = "btn100";
            this.btn100.Size = new System.Drawing.Size(60, 28);
            this.btn100.TabIndex = 6;
            this.btn100.Text = "+100 Kč";
            this.btn100.UseVisualStyleBackColor = false;
            // 
            // btn50
            // 
            this.btn50.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(50)))), ((int)(((byte)(47)))));
            this.btn50.FlatAppearance.BorderColor = System.Drawing.Color.DimGray;
            this.btn50.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn50.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.btn50.ForeColor = System.Drawing.Color.White;
            this.btn50.Location = new System.Drawing.Point(8, 24);
            this.btn50.Name = "btn50";
            this.btn50.Size = new System.Drawing.Size(60, 28);
            this.btn50.TabIndex = 7;
            this.btn50.Text = "+50 Kč";
            this.btn50.UseVisualStyleBackColor = false;
            // 
            // gbKosik
            // 
            this.gbKosik.Controls.Add(this.lstKosik);
            this.gbKosik.ForeColor = System.Drawing.Color.Silver;
            this.gbKosik.Location = new System.Drawing.Point(0, 123);
            this.gbKosik.Name = "gbKosik";
            this.gbKosik.Size = new System.Drawing.Size(274, 95);
            this.gbKosik.TabIndex = 1;
            this.gbKosik.TabStop = false;
            this.gbKosik.Text = "NÁKUPNÍ KOŠÍK / VYBRÁNO";
            // 
            // lstKosik
            // 
            this.lstKosik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(34)))), ((int)(((byte)(32)))));
            this.lstKosik.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstKosik.ForeColor = System.Drawing.Color.White;
            this.lstKosik.FormattingEnabled = true;
            this.lstKosik.ItemHeight = 17;
            this.lstKosik.Items.AddRange(new object[] {
            " "});
            this.lstKosik.Location = new System.Drawing.Point(10, 22);
            this.lstKosik.Name = "lstKosik";
            this.lstKosik.Size = new System.Drawing.Size(254, 53);
            this.lstKosik.TabIndex = 0;
            // 
            // gbVek
            // 
            this.gbVek.Controls.Add(this.lblStavVeku);
            this.gbVek.Controls.Add(this.btnNacistOP);
            this.gbVek.Controls.Add(this.chkVek);
            this.gbVek.ForeColor = System.Drawing.Color.Silver;
            this.gbVek.Location = new System.Drawing.Point(0, 0);
            this.gbVek.Name = "gbVek";
            this.gbVek.Size = new System.Drawing.Size(274, 115);
            this.gbVek.TabIndex = 0;
            this.gbVek.TabStop = false;
            this.gbVek.Text = "OVĚŘENÍ VĚKU (18+)";
            // 
            // lblStavVeku
            // 
            this.lblStavVeku.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblStavVeku.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.lblStavVeku.Location = new System.Drawing.Point(10, 84);
            this.lblStavVeku.Name = "lblStavVeku";
            this.lblStavVeku.Size = new System.Drawing.Size(254, 20);
            this.lblStavVeku.TabIndex = 0;
            this.lblStavVeku.Text = "VĚK OVĚŘEN <OP>";
            this.lblStavVeku.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnNacistOP
            // 
            this.btnNacistOP.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(50)))), ((int)(((byte)(47)))));
            this.btnNacistOP.FlatAppearance.BorderColor = System.Drawing.Color.DimGray;
            this.btnNacistOP.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNacistOP.ForeColor = System.Drawing.Color.White;
            this.btnNacistOP.Location = new System.Drawing.Point(10, 48);
            this.btnNacistOP.Name = "btnNacistOP";
            this.btnNacistOP.Size = new System.Drawing.Size(254, 30);
            this.btnNacistOP.TabIndex = 1;
            this.btnNacistOP.Text = "Načíst občanský průkaz (OP)";
            this.btnNacistOP.UseVisualStyleBackColor = false;
            // 
            // chkVek
            // 
            this.chkVek.AutoSize = true;
            this.chkVek.Checked = true;
            this.chkVek.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkVek.ForeColor = System.Drawing.Color.White;
            this.chkVek.Location = new System.Drawing.Point(10, 22);
            this.chkVek.Name = "chkVek";
            this.chkVek.Size = new System.Drawing.Size(144, 21);
            this.chkVek.TabIndex = 2;
            this.chkVek.Text = "Potvrzuji věk 18+ let";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(28)))), ((int)(((byte)(25)))));
            this.ClientSize = new System.Drawing.Size(1150, 620);
            this.Controls.Add(this.pnlPravy);
            this.Controls.Add(this.tlpProdukty);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "KRATOM AUTOMAT v1.9 - Samoobslužný kiosk";
            this.pnlPravy.ResumeLayout(false);
            this.gbLog.ResumeLayout(false);
            this.gbLog.PerformLayout();
            this.gbFinance.ResumeLayout(false);
            this.gbFinance.PerformLayout();
            this.gbKosik.ResumeLayout(false);
            this.gbVek.ResumeLayout(false);
            this.gbVek.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.TableLayoutPanel tlpProdukty;
        private System.Windows.Forms.Panel pnlPravy;
        private System.Windows.Forms.GroupBox gbVek;
        private System.Windows.Forms.CheckBox chkVek;
        private System.Windows.Forms.Button btnNacistOP;
        private System.Windows.Forms.Label lblStavVeku;
        private System.Windows.Forms.GroupBox gbKosik;
        private System.Windows.Forms.ListBox lstKosik;
        private System.Windows.Forms.GroupBox gbFinance;
        private System.Windows.Forms.Button btn50;
        private System.Windows.Forms.Button btn100;
        private System.Windows.Forms.Button btn200;
        private System.Windows.Forms.Button btn500;
        private System.Windows.Forms.Label lblKredit;
        private System.Windows.Forms.Label lblCena;
        private System.Windows.Forms.Label lblVraceni;
        private System.Windows.Forms.Button btnVratit;
        private System.Windows.Forms.Button btnKoupit;
        private System.Windows.Forms.GroupBox gbLog;
        private System.Windows.Forms.TextBox txtLog;
    }
}