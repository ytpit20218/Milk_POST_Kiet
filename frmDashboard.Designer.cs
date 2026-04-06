namespace MilkTeaPOS
{
    partial class frmDashboard
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.FlowLayoutPanel pnlCards;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Label lblComingSoon;
        private System.Windows.Forms.Panel pnlCard1;
        private System.Windows.Forms.Panel pnlCard2;
        private System.Windows.Forms.Panel pnlCard3;
        private System.Windows.Forms.Panel pnlCard4;
        private System.Windows.Forms.Label lblCard1Emoji;
        private System.Windows.Forms.Label lblCard1Label;
        private System.Windows.Forms.Label lblCard1Value;
        private System.Windows.Forms.Label lblCard2Emoji;
        private System.Windows.Forms.Label lblCard2Label;
        private System.Windows.Forms.Label lblCard2Value;
        private System.Windows.Forms.Label lblCard3Emoji;
        private System.Windows.Forms.Label lblCard3Label;
        private System.Windows.Forms.Label lblCard3Value;
        private System.Windows.Forms.Label lblCard4Emoji;
        private System.Windows.Forms.Label lblCard4Label;
        private System.Windows.Forms.Label lblCard4Value;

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
            pnlHeader = new Panel();
            lblTitle = new Label();
            pnlCards = new FlowLayoutPanel();
            pnlCard1 = new Panel();
            lblCard1Emoji = new Label();
            lblCard1Label = new Label();
            lblCard1Value = new Label();
            pnlCard2 = new Panel();
            lblCard2Emoji = new Label();
            lblCard2Label = new Label();
            lblCard2Value = new Label();
            pnlCard3 = new Panel();
            lblCard3Emoji = new Label();
            lblCard3Label = new Label();
            lblCard3Value = new Label();
            pnlCard4 = new Panel();
            lblCard4Emoji = new Label();
            lblCard4Label = new Label();
            lblCard4Value = new Label();
            pnlContent = new Panel();
            lblComingSoon = new Label();
            pnlHeader.SuspendLayout();
            pnlCards.SuspendLayout();
            pnlCard1.SuspendLayout();
            pnlCard2.SuspendLayout();
            pnlCard3.SuspendLayout();
            pnlCard4.SuspendLayout();
            pnlContent.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(20);
            pnlHeader.Size = new Size(1200, 80);
            pnlHeader.TabIndex = 2;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 55, 72);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(364, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "📊 Dashboard - Tổng quan";
            // 
            // pnlCards
            // 
            pnlCards.BackColor = Color.FromArgb(247, 249, 252);
            pnlCards.Controls.Add(pnlCard1);
            pnlCards.Controls.Add(pnlCard2);
            pnlCards.Controls.Add(pnlCard3);
            pnlCards.Controls.Add(pnlCard4);
            pnlCards.Dock = DockStyle.Top;
            pnlCards.Location = new Point(0, 80);
            pnlCards.Name = "pnlCards";
            pnlCards.Padding = new Padding(20);
            pnlCards.Size = new Size(1200, 180);
            pnlCards.TabIndex = 1;
            // 
            // pnlCard1
            // 
            pnlCard1.BackColor = Color.FromArgb(255, 107, 107);
            pnlCard1.Controls.Add(lblCard1Emoji);
            pnlCard1.Controls.Add(lblCard1Label);
            pnlCard1.Controls.Add(lblCard1Value);
            pnlCard1.Cursor = Cursors.Hand;
            pnlCard1.Location = new Point(30, 30);
            pnlCard1.Margin = new Padding(10);
            pnlCard1.Name = "pnlCard1";
            pnlCard1.Size = new Size(260, 140);
            pnlCard1.TabIndex = 0;
            // 
            // lblCard1Emoji
            // 
            lblCard1Emoji.AutoSize = true;
            lblCard1Emoji.Font = new Font("Segoe UI", 36F);
            lblCard1Emoji.ForeColor = Color.White;
            lblCard1Emoji.Location = new Point(20, 15);
            lblCard1Emoji.Name = "lblCard1Emoji";
            lblCard1Emoji.Size = new Size(94, 65);
            lblCard1Emoji.TabIndex = 0;
            lblCard1Emoji.Text = "💰";
            // 
            // lblCard1Label
            // 
            lblCard1Label.AutoSize = true;
            lblCard1Label.Font = new Font("Segoe UI", 12F);
            lblCard1Label.ForeColor = Color.FromArgb(200, 240, 240);
            lblCard1Label.Location = new Point(20, 65);
            lblCard1Label.Name = "lblCard1Label";
            lblCard1Label.Size = new Size(148, 21);
            lblCard1Label.TabIndex = 1;
            lblCard1Label.Text = "Doanh thu hôm nay";
            // 
            // lblCard1Value
            // 
            lblCard1Value.AutoSize = true;
            lblCard1Value.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblCard1Value.ForeColor = Color.White;
            lblCard1Value.Location = new Point(20, 95);
            lblCard1Value.Name = "lblCard1Value";
            lblCard1Value.Size = new Size(58, 45);
            lblCard1Value.TabIndex = 2;
            lblCard1Value.Text = "0đ";
            // 
            // pnlCard2
            // 
            pnlCard2.BackColor = Color.FromArgb(78, 205, 196);
            pnlCard2.Controls.Add(lblCard2Emoji);
            pnlCard2.Controls.Add(lblCard2Label);
            pnlCard2.Controls.Add(lblCard2Value);
            pnlCard2.Cursor = Cursors.Hand;
            pnlCard2.Location = new Point(310, 30);
            pnlCard2.Margin = new Padding(10);
            pnlCard2.Name = "pnlCard2";
            pnlCard2.Size = new Size(260, 140);
            pnlCard2.TabIndex = 1;
            // 
            // lblCard2Emoji
            // 
            lblCard2Emoji.AutoSize = true;
            lblCard2Emoji.Font = new Font("Segoe UI", 36F);
            lblCard2Emoji.ForeColor = Color.White;
            lblCard2Emoji.Location = new Point(20, 15);
            lblCard2Emoji.Name = "lblCard2Emoji";
            lblCard2Emoji.Size = new Size(94, 65);
            lblCard2Emoji.TabIndex = 0;
            lblCard2Emoji.Text = "📦";
            // 
            // lblCard2Label
            // 
            lblCard2Label.AutoSize = true;
            lblCard2Label.Font = new Font("Segoe UI", 12F);
            lblCard2Label.ForeColor = Color.FromArgb(200, 240, 240);
            lblCard2Label.Location = new Point(20, 65);
            lblCard2Label.Name = "lblCard2Label";
            lblCard2Label.Size = new Size(79, 21);
            lblCard2Label.TabIndex = 1;
            lblCard2Label.Text = "Đơn hàng";
            // 
            // lblCard2Value
            // 
            lblCard2Value.AutoSize = true;
            lblCard2Value.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblCard2Value.ForeColor = Color.White;
            lblCard2Value.Location = new Point(20, 95);
            lblCard2Value.Name = "lblCard2Value";
            lblCard2Value.Size = new Size(38, 45);
            lblCard2Value.TabIndex = 2;
            lblCard2Value.Text = "0";
            // 
            // pnlCard3
            // 
            pnlCard3.BackColor = Color.FromArgb(255, 206, 86);
            pnlCard3.Controls.Add(lblCard3Emoji);
            pnlCard3.Controls.Add(lblCard3Label);
            pnlCard3.Controls.Add(lblCard3Value);
            pnlCard3.Cursor = Cursors.Hand;
            pnlCard3.Location = new Point(590, 30);
            pnlCard3.Margin = new Padding(10);
            pnlCard3.Name = "pnlCard3";
            pnlCard3.Size = new Size(260, 140);
            pnlCard3.TabIndex = 2;
            // 
            // lblCard3Emoji
            // 
            lblCard3Emoji.AutoSize = true;
            lblCard3Emoji.Font = new Font("Segoe UI", 36F);
            lblCard3Emoji.ForeColor = Color.White;
            lblCard3Emoji.Location = new Point(20, 15);
            lblCard3Emoji.Name = "lblCard3Emoji";
            lblCard3Emoji.Size = new Size(94, 65);
            lblCard3Emoji.TabIndex = 0;
            lblCard3Emoji.Text = "\U0001fa91";
            // 
            // lblCard3Label
            // 
            lblCard3Label.AutoSize = true;
            lblCard3Label.Font = new Font("Segoe UI", 12F);
            lblCard3Label.ForeColor = Color.FromArgb(200, 240, 240);
            lblCard3Label.Location = new Point(20, 65);
            lblCard3Label.Name = "lblCard3Label";
            lblCard3Label.Size = new Size(115, 21);
            lblCard3Label.TabIndex = 1;
            lblCard3Label.Text = "Bàn đang dùng";
            // 
            // lblCard3Value
            // 
            lblCard3Value.AutoSize = true;
            lblCard3Value.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblCard3Value.ForeColor = Color.White;
            lblCard3Value.Location = new Point(20, 95);
            lblCard3Value.Name = "lblCard3Value";
            lblCard3Value.Size = new Size(88, 45);
            lblCard3Value.TabIndex = 2;
            lblCard3Value.Text = "0/20";
            // 
            // pnlCard4
            // 
            pnlCard4.BackColor = Color.FromArgb(107, 114, 128);
            pnlCard4.Controls.Add(lblCard4Emoji);
            pnlCard4.Controls.Add(lblCard4Label);
            pnlCard4.Controls.Add(lblCard4Value);
            pnlCard4.Cursor = Cursors.Hand;
            pnlCard4.Location = new Point(870, 30);
            pnlCard4.Margin = new Padding(10);
            pnlCard4.Name = "pnlCard4";
            pnlCard4.Size = new Size(260, 140);
            pnlCard4.TabIndex = 3;
            // 
            // lblCard4Emoji
            // 
            lblCard4Emoji.AutoSize = true;
            lblCard4Emoji.Font = new Font("Segoe UI", 36F);
            lblCard4Emoji.ForeColor = Color.White;
            lblCard4Emoji.Location = new Point(20, 15);
            lblCard4Emoji.Name = "lblCard4Emoji";
            lblCard4Emoji.Size = new Size(94, 65);
            lblCard4Emoji.TabIndex = 0;
            lblCard4Emoji.Text = "👥";
            // 
            // lblCard4Label
            // 
            lblCard4Label.AutoSize = true;
            lblCard4Label.Font = new Font("Segoe UI", 12F);
            lblCard4Label.ForeColor = Color.FromArgb(200, 240, 240);
            lblCard4Label.Location = new Point(20, 65);
            lblCard4Label.Name = "lblCard4Label";
            lblCard4Label.Size = new Size(91, 21);
            lblCard4Label.TabIndex = 1;
            lblCard4Label.Text = "Khách hàng";
            // 
            // lblCard4Value
            // 
            lblCard4Value.AutoSize = true;
            lblCard4Value.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblCard4Value.ForeColor = Color.White;
            lblCard4Value.Location = new Point(20, 95);
            lblCard4Value.Name = "lblCard4Value";
            lblCard4Value.Size = new Size(56, 45);
            lblCard4Value.TabIndex = 2;
            lblCard4Value.Text = "10";
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.White;
            pnlContent.Controls.Add(lblComingSoon);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 260);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(20);
            pnlContent.Size = new Size(1200, 440);
            pnlContent.TabIndex = 0;
            // 
            // lblComingSoon
            // 
            lblComingSoon.AutoSize = true;
            lblComingSoon.Dock = DockStyle.Fill;
            lblComingSoon.Font = new Font("Segoe UI", 18F);
            lblComingSoon.ForeColor = Color.FromArgb(107, 114, 128);
            lblComingSoon.Location = new Point(20, 20);
            lblComingSoon.Name = "lblComingSoon";
            lblComingSoon.Size = new Size(523, 160);
            lblComingSoon.TabIndex = 0;
            lblComingSoon.Text = "🚧 Dashboard chi tiết đang được phát triển...\n\n💡 Tính năng biểu đồ, thống kê sẽ sớm ra mắt!\n\n📞 Liên hệ developer để biết thêm chi tiết.";
            lblComingSoon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // frmDashboard
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(247, 249, 252);
            ClientSize = new Size(1200, 700);
            Controls.Add(pnlContent);
            Controls.Add(pnlCards);
            Controls.Add(pnlHeader);
            Name = "frmDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "📊 Dashboard - MilkTea POS";
            WindowState = FormWindowState.Maximized;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlCards.ResumeLayout(false);
            pnlCard1.ResumeLayout(false);
            pnlCard1.PerformLayout();
            pnlCard2.ResumeLayout(false);
            pnlCard2.PerformLayout();
            pnlCard3.ResumeLayout(false);
            pnlCard3.PerformLayout();
            pnlCard4.ResumeLayout(false);
            pnlCard4.PerformLayout();
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            ResumeLayout(false);
        }
    }
}
