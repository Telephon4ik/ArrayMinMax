using System;
using System.Drawing;
using System.Windows.Forms;

namespace ArrayMinMax
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox textBoxSize;
        private Button buttonGenerate;
        private Label labelSize;
        private Label labelMin;
        private Label labelMax;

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
            this.textBoxSize = new System.Windows.Forms.TextBox();
            this.buttonGenerate = new System.Windows.Forms.Button();
            this.labelSize = new System.Windows.Forms.Label();
            this.labelMin = new System.Windows.Forms.Label();
            this.labelMax = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // textBoxSize
            // 
            this.textBoxSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.textBoxSize.Location = new System.Drawing.Point(20, 50);
            this.textBoxSize.Name = "textBoxSize";
            this.textBoxSize.Size = new System.Drawing.Size(100, 23);
            this.textBoxSize.TabIndex = 1;
            // 
            // buttonGenerate
            // 
            this.buttonGenerate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.buttonGenerate.Location = new System.Drawing.Point(140, 48);
            this.buttonGenerate.Name = "buttonGenerate";
            this.buttonGenerate.Size = new System.Drawing.Size(120, 30);
            this.buttonGenerate.TabIndex = 2;
            this.buttonGenerate.Text = "Сгенерировать";
            this.buttonGenerate.Click += new System.EventHandler(this.buttonGenerate_Click);
            // 
            // labelSize
            // 
            this.labelSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.labelSize.Location = new System.Drawing.Point(20, 20);
            this.labelSize.Name = "labelSize";
            this.labelSize.Size = new System.Drawing.Size(200, 25);
            this.labelSize.TabIndex = 0;
            this.labelSize.Text = "Введите размер массива N:";
            // 
            // labelMin
            // 
            this.labelMin.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.labelMin.Location = new System.Drawing.Point(20, 95);
            this.labelMin.Name = "labelMin";
            this.labelMin.Size = new System.Drawing.Size(200, 30);
            this.labelMin.TabIndex = 4;
            this.labelMin.Text = "Минимум: ";
            // 
            // labelMax
            // 
            this.labelMax.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.labelMax.Location = new System.Drawing.Point(20, 134);
            this.labelMax.Name = "labelMax";
            this.labelMax.Size = new System.Drawing.Size(200, 30);
            this.labelMax.TabIndex = 5;
            this.labelMax.Text = "Максимум: ";
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(378, 185);
            this.Controls.Add(this.labelSize);
            this.Controls.Add(this.textBoxSize);
            this.Controls.Add(this.buttonGenerate);
            this.Controls.Add(this.labelMin);
            this.Controls.Add(this.labelMax);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Минимум и максимум в массиве";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}