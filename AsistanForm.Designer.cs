namespace BankaOto
{
    partial class AsistanForm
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
            this.pnlInput = new System.Windows.Forms.Panel();
            this.btnGonder = new System.Windows.Forms.Button();
            this.txtMesaj = new System.Windows.Forms.TextBox();
            this.rtbChat = new System.Windows.Forms.RichTextBox();
            this.pnlOneri = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAnaliz = new System.Windows.Forms.Button();
            this.btnTasarruf = new System.Windows.Forms.Button();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.pnlInput.SuspendLayout();
            this.pnlOneri.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlInput
            // 
            this.pnlInput.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlInput.Controls.Add(this.btnGonder);
            this.pnlInput.Controls.Add(this.txtMesaj);
            this.pnlInput.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlInput.Location = new System.Drawing.Point(0, 690);
            this.pnlInput.Name = "pnlInput";
            this.pnlInput.Padding = new System.Windows.Forms.Padding(10);
            this.pnlInput.Size = new System.Drawing.Size(600, 60);
            this.pnlInput.TabIndex = 0;
            // 
            // btnGonder
            // 
            this.btnGonder.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.btnGonder.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnGonder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGonder.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnGonder.ForeColor = System.Drawing.Color.White;
            this.btnGonder.Location = new System.Drawing.Point(510, 10);
            this.btnGonder.Name = "btnGonder";
            this.btnGonder.Size = new System.Drawing.Size(80, 40);
            this.btnGonder.TabIndex = 1;
            this.btnGonder.Text = "Gönder";
            this.btnGonder.UseVisualStyleBackColor = false;
            this.btnGonder.Click += new System.EventHandler(this.btnGonder_Click);
            // 
            // txtMesaj
            // 
            this.txtMesaj.Dock = System.Windows.Forms.DockStyle.Left;
            this.txtMesaj.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtMesaj.Location = new System.Drawing.Point(10, 10);
            this.txtMesaj.Multiline = true;
            this.txtMesaj.Name = "txtMesaj";
            this.txtMesaj.Size = new System.Drawing.Size(490, 40);
            this.txtMesaj.TabIndex = 0;
            // 
            // rtbChat
            // 
            this.rtbChat.BackColor = System.Drawing.Color.White;
            this.rtbChat.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbChat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbChat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.rtbChat.Location = new System.Drawing.Point(0, 50);
            this.rtbChat.Name = "rtbChat";
            this.rtbChat.ReadOnly = true;
            this.rtbChat.Size = new System.Drawing.Size(600, 640);
            this.rtbChat.TabIndex = 1;
            this.rtbChat.Text = "";
            // 
            // pnlOneri
            // 
            this.pnlOneri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(245)))));
            this.pnlOneri.Controls.Add(this.btnAnaliz);
            this.pnlOneri.Controls.Add(this.btnTasarruf);
            this.pnlOneri.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlOneri.Location = new System.Drawing.Point(0, 640);
            this.pnlOneri.Name = "pnlOneri";
            this.pnlOneri.Padding = new System.Windows.Forms.Padding(5);
            this.pnlOneri.Size = new System.Drawing.Size(600, 60);
            this.pnlOneri.TabIndex = 2;
            // 
            // btnAnaliz
            // 
            this.btnAnaliz.BackColor = System.Drawing.Color.White;
            this.btnAnaliz.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnaliz.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnAnaliz.Location = new System.Drawing.Point(8, 8);
            this.btnAnaliz.Name = "btnAnaliz";
            this.btnAnaliz.Size = new System.Drawing.Size(180, 40);
            this.btnAnaliz.TabIndex = 0;
            this.btnAnaliz.Text = "Harcamalarımı Analiz Et";
            this.btnAnaliz.UseVisualStyleBackColor = false;
            this.btnAnaliz.Click += new System.EventHandler(this.btnAnaliz_Click);
            // 
            // btnTasarruf
            // 
            this.btnTasarruf.BackColor = System.Drawing.Color.White;
            this.btnTasarruf.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTasarruf.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnTasarruf.Location = new System.Drawing.Point(144, 8);
            this.btnTasarruf.Name = "btnTasarruf";
            this.btnTasarruf.Size = new System.Drawing.Size(180, 40);
            this.btnTasarruf.TabIndex = 1;
            this.btnTasarruf.Text = "Tasarruf Tavsiyesi";
            this.btnTasarruf.UseVisualStyleBackColor = false;
            this.btnTasarruf.Click += new System.EventHandler(this.btnTasarruf_Click);
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.SlateBlue;
            this.pnlTop.Controls.Add(this.lblBaslik);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(600, 50);
            this.pnlTop.TabIndex = 3;
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(12, 14);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(145, 21);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Finansal Asistanım";
            // 
            // AsistanForm
            // 
            this.AcceptButton = this.btnGonder;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 750);
            this.Controls.Add(this.rtbChat);
            this.Controls.Add(this.pnlOneri);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlInput);
            this.Name = "AsistanForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AI Asistan";
            this.Load += new System.EventHandler(this.AsistanForm_Load);
            this.pnlInput.ResumeLayout(false);
            this.pnlInput.PerformLayout();
            this.pnlOneri.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlInput;
        private System.Windows.Forms.Button btnGonder;
        private System.Windows.Forms.TextBox txtMesaj;
        private System.Windows.Forms.RichTextBox rtbChat;
        private System.Windows.Forms.FlowLayoutPanel pnlOneri;
        private System.Windows.Forms.Button btnAnaliz;
        private System.Windows.Forms.Button btnTasarruf;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblBaslik;
    }
}
