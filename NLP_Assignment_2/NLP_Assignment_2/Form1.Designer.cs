namespace NLP_Assignment_2
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.lblTime1 = new System.Windows.Forms.Label();
            this.lstNearest = new System.Windows.Forms.ListBox();
            this.btnFind = new System.Windows.Forms.Button();
            this.txtInputWord = new System.Windows.Forms.TextBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.lstOps = new System.Windows.Forms.ListBox();
            this.gridMatrix = new System.Windows.Forms.DataGridView();
            this.lblDistance = new System.Windows.Forms.Label();
            this.btnCalc = new System.Windows.Forms.Button();
            this.txtTarget = new System.Windows.Forms.TextBox();
            this.txtSource = new System.Windows.Forms.TextBox();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridMatrix)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(5, 5);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1003, 491);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.lblTime1);
            this.tabPage1.Controls.Add(this.lstNearest);
            this.tabPage1.Controls.Add(this.btnFind);
            this.tabPage1.Controls.Add(this.txtInputWord);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(995, 462);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Part 1 - Spell Check";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // lblTime1
            // 
            this.lblTime1.AutoSize = true;
            this.lblTime1.Location = new System.Drawing.Point(35, 380);
            this.lblTime1.Name = "lblTime1";
            this.lblTime1.Size = new System.Drawing.Size(38, 16);
            this.lblTime1.TabIndex = 3;
            this.lblTime1.Text = "Süre:";
            this.lblTime1.Click += new System.EventHandler(this.lblTime1_Click);
            // 
            // lstNearest
            // 
            this.lstNearest.FormattingEnabled = true;
            this.lstNearest.ItemHeight = 16;
            this.lstNearest.Location = new System.Drawing.Point(6, 44);
            this.lstNearest.Name = "lstNearest";
            this.lstNearest.Size = new System.Drawing.Size(249, 308);
            this.lstNearest.TabIndex = 2;
            // 
            // btnFind
            // 
            this.btnFind.Location = new System.Drawing.Point(149, 2);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(57, 23);
            this.btnFind.TabIndex = 1;
            this.btnFind.Text = "Bul";
            this.btnFind.UseVisualStyleBackColor = true;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // txtInputWord
            // 
            this.txtInputWord.Location = new System.Drawing.Point(6, 3);
            this.txtInputWord.Name = "txtInputWord";
            this.txtInputWord.Size = new System.Drawing.Size(100, 22);
            this.txtInputWord.TabIndex = 0;
            this.txtInputWord.Tag = "";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.lstOps);
            this.tabPage2.Controls.Add(this.gridMatrix);
            this.tabPage2.Controls.Add(this.lblDistance);
            this.tabPage2.Controls.Add(this.btnCalc);
            this.tabPage2.Controls.Add(this.txtTarget);
            this.tabPage2.Controls.Add(this.txtSource);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(995, 462);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Part 2 - MED Matrix";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // lstOps
            // 
            this.lstOps.FormattingEnabled = true;
            this.lstOps.ItemHeight = 16;
            this.lstOps.Location = new System.Drawing.Point(17, 126);
            this.lstOps.Name = "lstOps";
            this.lstOps.Size = new System.Drawing.Size(196, 228);
            this.lstOps.TabIndex = 5;
            // 
            // gridMatrix
            // 
            this.gridMatrix.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridMatrix.Location = new System.Drawing.Point(275, 77);
            this.gridMatrix.Name = "gridMatrix";
            this.gridMatrix.RowHeadersWidth = 51;
            this.gridMatrix.RowTemplate.Height = 24;
            this.gridMatrix.Size = new System.Drawing.Size(700, 361);
            this.gridMatrix.TabIndex = 4;
            // 
            // lblDistance
            // 
            this.lblDistance.AutoSize = true;
            this.lblDistance.Location = new System.Drawing.Point(14, 77);
            this.lblDistance.Name = "lblDistance";
            this.lblDistance.Size = new System.Drawing.Size(38, 16);
            this.lblDistance.TabIndex = 3;
            this.lblDistance.Text = "Süre:";
            // 
            // btnCalc
            // 
            this.btnCalc.Location = new System.Drawing.Point(315, 25);
            this.btnCalc.Name = "btnCalc";
            this.btnCalc.Size = new System.Drawing.Size(111, 24);
            this.btnCalc.TabIndex = 2;
            this.btnCalc.Text = "Hesapla";
            this.btnCalc.UseVisualStyleBackColor = true;
            this.btnCalc.Click += new System.EventHandler(this.btnCalc_Click);
            // 
            // txtTarget
            // 
            this.txtTarget.Location = new System.Drawing.Point(185, 26);
            this.txtTarget.Name = "txtTarget";
            this.txtTarget.Size = new System.Drawing.Size(100, 22);
            this.txtTarget.TabIndex = 1;
            // 
            // txtSource
            // 
            this.txtSource.Location = new System.Drawing.Point(35, 27);
            this.txtSource.Name = "txtSource";
            this.txtSource.Size = new System.Drawing.Size(100, 22);
            this.txtSource.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1031, 508);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridMatrix)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.TextBox txtInputWord;
        private System.Windows.Forms.Label lblTime1;
        private System.Windows.Forms.ListBox lstNearest;
        private System.Windows.Forms.ListBox lstOps;
        private System.Windows.Forms.DataGridView gridMatrix;
        private System.Windows.Forms.Label lblDistance;
        private System.Windows.Forms.Button btnCalc;
        private System.Windows.Forms.TextBox txtTarget;
        private System.Windows.Forms.TextBox txtSource;
    }
}

