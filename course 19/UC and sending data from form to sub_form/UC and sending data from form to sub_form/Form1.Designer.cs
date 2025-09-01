namespace WindowsFormsApplication1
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
            this.button1 = new System.Windows.Forms.Button();
            this.ucCalculator3 = new WindowsFormsApplication1.ucCalculator();
            this.ucCalculator2 = new WindowsFormsApplication1.ucCalculator();
            this.ucCalculator1 = new WindowsFormsApplication1.ucCalculator();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(44, 252);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 3;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // ucCalculator3
            // 
            this.ucCalculator3.Location = new System.Drawing.Point(312, 131);
            this.ucCalculator3.Name = "ucCalculator3";
            this.ucCalculator3.Size = new System.Drawing.Size(144, 190);
            this.ucCalculator3.TabIndex = 2;
            // 
            // ucCalculator2
            // 
            this.ucCalculator2.Location = new System.Drawing.Point(162, 68);
            this.ucCalculator2.Name = "ucCalculator2";
            this.ucCalculator2.Size = new System.Drawing.Size(144, 190);
            this.ucCalculator2.TabIndex = 1;
            // 
            // ucCalculator1
            // 
            this.ucCalculator1.Location = new System.Drawing.Point(12, 12);
            this.ucCalculator1.Name = "ucCalculator1";
            this.ucCalculator1.Size = new System.Drawing.Size(144, 190);
            this.ucCalculator1.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(466, 333);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.ucCalculator3);
            this.Controls.Add(this.ucCalculator2);
            this.Controls.Add(this.ucCalculator1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private ucCalculator ucCalculator1;
        private ucCalculator ucCalculator2;
        private ucCalculator ucCalculator3;
        private System.Windows.Forms.Button button1;
    }
}

