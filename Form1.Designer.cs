namespace MPL3
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            button1 = new Button();
            olke = new ComboBox();
            ixtisas = new ListBox();
            other = new CheckBox();
            java = new CheckBox();
            cplus = new CheckBox();
            csharp = new CheckBox();
            diger = new RadioButton();
            qadin = new RadioButton();
            kisi = new RadioButton();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(olke);
            groupBox1.Controls.Add(ixtisas);
            groupBox1.Controls.Add(other);
            groupBox1.Controls.Add(java);
            groupBox1.Controls.Add(cplus);
            groupBox1.Controls.Add(csharp);
            groupBox1.Controls.Add(diger);
            groupBox1.Controls.Add(qadin);
            groupBox1.Controls.Add(kisi);
            groupBox1.Location = new Point(123, 68);
            groupBox1.Margin = new Padding(6);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(6);
            groupBox1.Size = new Size(741, 503);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Personal Information";
            // 
            // button1
            // 
            button1.Location = new Point(559, 319);
            button1.Name = "button1";
            button1.Size = new Size(150, 46);
            button1.TabIndex = 9;
            button1.Text = "Show";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // olke
            // 
            olke.FormattingEnabled = true;
            olke.Items.AddRange(new object[] { "Azerbaijan", "Russia", "Turkey" });
            olke.Location = new Point(483, 47);
            olke.Margin = new Padding(6);
            olke.Name = "olke";
            olke.Size = new Size(221, 40);
            olke.TabIndex = 8;
            olke.Text = "Country";
            // 
            // ixtisas
            // 
            ixtisas.FormattingEnabled = true;
            ixtisas.Items.AddRange(new object[] { "Kompüter mühəndisliyi", "Tibb (həkimlik)", "Hüquqşünaslıq", "Maliyyə", "Memarlıq" });
            ixtisas.Location = new Point(232, 47);
            ixtisas.Margin = new Padding(6);
            ixtisas.Name = "ixtisas";
            ixtisas.Size = new Size(219, 292);
            ixtisas.TabIndex = 7;
            // 
            // other
            // 
            other.AutoSize = true;
            other.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            other.Location = new Point(559, 403);
            other.Margin = new Padding(6);
            other.Name = "other";
            other.Size = new Size(126, 45);
            other.TabIndex = 6;
            other.Text = "other";
            other.UseVisualStyleBackColor = true;
            // 
            // java
            // 
            java.AutoSize = true;
            java.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            java.Location = new Point(371, 403);
            java.Margin = new Padding(6);
            java.Name = "java";
            java.Size = new Size(111, 45);
            java.TabIndex = 5;
            java.Text = "Java";
            java.UseVisualStyleBackColor = true;
            // 
            // cplus
            // 
            cplus.AutoSize = true;
            cplus.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cplus.Location = new Point(206, 403);
            cplus.Margin = new Padding(6);
            cplus.Name = "cplus";
            cplus.Size = new Size(111, 45);
            cplus.TabIndex = 4;
            cplus.Text = "C++";
            cplus.UseVisualStyleBackColor = true;
            // 
            // csharp
            // 
            csharp.AutoSize = true;
            csharp.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            csharp.Location = new Point(41, 403);
            csharp.Margin = new Padding(6);
            csharp.Name = "csharp";
            csharp.Size = new Size(87, 45);
            csharp.TabIndex = 3;
            csharp.Text = "C#";
            csharp.UseVisualStyleBackColor = true;
            // 
            // diger
            // 
            diger.AutoSize = true;
            diger.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            diger.Location = new Point(37, 269);
            diger.Margin = new Padding(6);
            diger.Name = "diger";
            diger.Size = new Size(139, 45);
            diger.TabIndex = 2;
            diger.Text = "Other..";
            diger.UseVisualStyleBackColor = true;
            // 
            // qadin
            // 
            qadin.AutoSize = true;
            qadin.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            qadin.Location = new Point(37, 166);
            qadin.Margin = new Padding(6);
            qadin.Name = "qadin";
            qadin.Size = new Size(147, 45);
            qadin.TabIndex = 1;
            qadin.Text = "Female";
            qadin.UseVisualStyleBackColor = true;
            // 
            // kisi
            // 
            kisi.AutoSize = true;
            kisi.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            kisi.Location = new Point(37, 75);
            kisi.Margin = new Padding(6);
            kisi.Name = "kisi";
            kisi.Size = new Size(117, 45);
            kisi.TabIndex = 0;
            kisi.Text = "Male";
            kisi.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 64, 0);
            ClientSize = new Size(955, 659);
            Controls.Add(groupBox1);
            Margin = new Padding(6);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Box";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private RadioButton diger;
        private RadioButton qadin;
        private RadioButton kisi;
        private CheckBox csharp;
        private CheckBox java;
        private CheckBox cplus;
        private CheckBox other;
        private ListBox ixtisas;
        private ComboBox olke;
        private Button button1;
    }
}
