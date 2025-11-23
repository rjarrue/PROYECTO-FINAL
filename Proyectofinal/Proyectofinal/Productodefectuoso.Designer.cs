namespace Proyectofinal
{
    partial class Productodefectuoso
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
            this.btn_atras = new System.Windows.Forms.Button();
            this.btnagregarmalo = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txt_buscarproducto = new System.Windows.Forms.TextBox();
            this.txt_malocantidad = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_atras
            // 
            this.btn_atras.Location = new System.Drawing.Point(42, 197);
            this.btn_atras.Name = "btn_atras";
            this.btn_atras.Size = new System.Drawing.Size(75, 23);
            this.btn_atras.TabIndex = 0;
            this.btn_atras.Text = "Atras";
            this.btn_atras.UseVisualStyleBackColor = true;
            // 
            // btnagregarmalo
            // 
            this.btnagregarmalo.Location = new System.Drawing.Point(200, 197);
            this.btnagregarmalo.Name = "btnagregarmalo";
            this.btnagregarmalo.Size = new System.Drawing.Size(75, 23);
            this.btnagregarmalo.TabIndex = 1;
            this.btnagregarmalo.Text = "Agregar";
            this.btnagregarmalo.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txt_malocantidad);
            this.groupBox1.Controls.Add(this.txt_buscarproducto);
            this.groupBox1.Location = new System.Drawing.Point(12, 21);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(290, 153);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Producto arruinado";
            // 
            // txt_buscarproducto
            // 
            this.txt_buscarproducto.Location = new System.Drawing.Point(134, 36);
            this.txt_buscarproducto.Name = "txt_buscarproducto";
            this.txt_buscarproducto.Size = new System.Drawing.Size(129, 20);
            this.txt_buscarproducto.TabIndex = 0;
            // 
            // txt_malocantidad
            // 
            this.txt_malocantidad.Location = new System.Drawing.Point(134, 94);
            this.txt_malocantidad.Name = "txt_malocantidad";
            this.txt_malocantidad.Size = new System.Drawing.Size(129, 20);
            this.txt_malocantidad.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(23, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(105, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Codigo del producto:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(16, 97);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(112, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Cantidad de producto:";
            // 
            // Productodefectuoso
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(328, 262);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnagregarmalo);
            this.Controls.Add(this.btn_atras);
            this.Name = "Productodefectuoso";
            this.Text = "Productodefectuoso";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btn_atras;
        private System.Windows.Forms.Button btnagregarmalo;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_malocantidad;
        private System.Windows.Forms.TextBox txt_buscarproducto;
    }
}