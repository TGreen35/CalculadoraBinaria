namespace CalculadoraBinaria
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
            entrada = new TextBox();
            salida6 = new TextBox();
            salida1 = new TextBox();
            salida2 = new TextBox();
            salida3 = new TextBox();
            salida4 = new TextBox();
            salida5 = new TextBox();
            salida8 = new TextBox();
            salida7 = new TextBox();
            label1 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            total = new Button();
            clase1 = new TextBox();
            mascara1 = new TextBox();
            label2 = new Label();
            label10 = new Label();
            SuspendLayout();
            // 
            // entrada
            // 
            entrada.Location = new Point(104, 65);
            entrada.Name = "entrada";
            entrada.Size = new Size(161, 23);
            entrada.TabIndex = 0;
            // 
            // salida6
            // 
            salida6.Location = new Point(459, 65);
            salida6.Name = "salida6";
            salida6.Size = new Size(22, 23);
            salida6.TabIndex = 1;
            // 
            // salida1
            // 
            salida1.Location = new Point(319, 65);
            salida1.Name = "salida1";
            salida1.Size = new Size(22, 23);
            salida1.TabIndex = 3;
            // 
            // salida2
            // 
            salida2.Location = new Point(347, 65);
            salida2.Name = "salida2";
            salida2.Size = new Size(22, 23);
            salida2.TabIndex = 4;
            // 
            // salida3
            // 
            salida3.Location = new Point(375, 65);
            salida3.Name = "salida3";
            salida3.Size = new Size(22, 23);
            salida3.TabIndex = 5;
            // 
            // salida4
            // 
            salida4.Location = new Point(403, 65);
            salida4.Name = "salida4";
            salida4.Size = new Size(22, 23);
            salida4.TabIndex = 6;
            // 
            // salida5
            // 
            salida5.Location = new Point(431, 65);
            salida5.Name = "salida5";
            salida5.Size = new Size(22, 23);
            salida5.TabIndex = 7;
            // 
            // salida8
            // 
            salida8.Location = new Point(515, 65);
            salida8.Name = "salida8";
            salida8.Size = new Size(22, 23);
            salida8.TabIndex = 8;
            // 
            // salida7
            // 
            salida7.Location = new Point(487, 65);
            salida7.Name = "salida7";
            salida7.Size = new Size(22, 23);
            salida7.TabIndex = 9;
            salida7.TextChanged += textBox10_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(431, 47);
            label1.Name = "label1";
            label1.Size = new Size(13, 15);
            label1.TabIndex = 10;
            label1.Text = "8";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(515, 47);
            label3.Name = "label3";
            label3.Size = new Size(13, 15);
            label3.TabIndex = 12;
            label3.Text = "1";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(459, 47);
            label4.Name = "label4";
            label4.Size = new Size(13, 15);
            label4.TabIndex = 13;
            label4.Text = "4";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(487, 47);
            label5.Name = "label5";
            label5.Size = new Size(13, 15);
            label5.TabIndex = 14;
            label5.Text = "2";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(403, 47);
            label6.Name = "label6";
            label6.Size = new Size(19, 15);
            label6.TabIndex = 15;
            label6.Text = "16";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(378, 47);
            label7.Name = "label7";
            label7.Size = new Size(19, 15);
            label7.TabIndex = 16;
            label7.Text = "32";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(347, 47);
            label8.Name = "label8";
            label8.Size = new Size(19, 15);
            label8.TabIndex = 17;
            label8.Text = "64";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(319, 47);
            label9.Name = "label9";
            label9.Size = new Size(25, 15);
            label9.TabIndex = 18;
            label9.Text = "128";
            // 
            // total
            // 
            total.Location = new Point(319, 192);
            total.Name = "total";
            total.Size = new Size(115, 61);
            total.TabIndex = 19;
            total.Text = "convertir";
            total.UseVisualStyleBackColor = true;
            total.Click += total_Click;
            // 
            // clase1
            // 
            clase1.Enabled = false;
            clase1.Location = new Point(319, 118);
            clase1.Name = "clase1";
            clase1.Size = new Size(134, 23);
            clase1.TabIndex = 20;
            // 
            // mascara1
            // 
            mascara1.Enabled = false;
            mascara1.Location = new Point(317, 154);
            mascara1.Name = "mascara1";
            mascara1.Size = new Size(136, 23);
            mascara1.TabIndex = 21;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(159, 162);
            label2.Name = "label2";
            label2.Size = new Size(106, 15);
            label2.TabIndex = 22;
            label2.Text = "Máscara de subred";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(159, 126);
            label10.Name = "label10";
            label10.Size = new Size(70, 15);
            label10.TabIndex = 23;
            label10.Text = "Rango de IP";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(616, 437);
            Controls.Add(label10);
            Controls.Add(label2);
            Controls.Add(mascara1);
            Controls.Add(clase1);
            Controls.Add(total);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(salida7);
            Controls.Add(salida8);
            Controls.Add(salida5);
            Controls.Add(salida4);
            Controls.Add(salida3);
            Controls.Add(salida2);
            Controls.Add(salida1);
            Controls.Add(salida6);
            Controls.Add(entrada);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox entrada;
        private TextBox salida6;
        private TextBox salida1;
        private TextBox salida2;
        private TextBox salida3;
        private TextBox salida4;
        private TextBox salida5;
        private TextBox salida8;
        private TextBox salida7;
        private Label label1;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Button total;
        private TextBox clase1;
        private TextBox mascara1;
        private Label label2;
        private Label label10;
    }
}
