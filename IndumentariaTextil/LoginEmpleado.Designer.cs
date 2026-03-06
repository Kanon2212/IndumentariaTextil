namespace IndumentariaTextil
{
    partial class LoginEmpleado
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginEmpleado));
            this.btn_Acceder = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.txt_Password_EMPLEADO = new System.Windows.Forms.TextBox();
            this.txt_Usuario_EMPLEADO = new System.Windows.Forms.TextBox();
            this.lbl_Password_EMPLEADO = new System.Windows.Forms.Label();
            this.lbl_Usuario_EMPLEADO = new System.Windows.Forms.Label();
            this.lbl_Empleado = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btn_Acceder
            // 
            this.btn_Acceder.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btn_Acceder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(24)))), ((int)(((byte)(36)))));
            this.btn_Acceder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Acceder.FlatAppearance.BorderSize = 0;
            this.btn_Acceder.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(80)))), ((int)(((byte)(200)))));
            this.btn_Acceder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Acceder.Font = new System.Drawing.Font("Montserrat SemiBold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Acceder.ForeColor = System.Drawing.Color.White;
            this.btn_Acceder.Image = ((System.Drawing.Image)(resources.GetObject("btn_Acceder.Image")));
            this.btn_Acceder.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Acceder.Location = new System.Drawing.Point(430, 371);
            this.btn_Acceder.Name = "btn_Acceder";
            this.btn_Acceder.Size = new System.Drawing.Size(186, 32);
            this.btn_Acceder.TabIndex = 42;
            this.btn_Acceder.Text = "Acceder";
            this.btn_Acceder.UseVisualStyleBackColor = false;
            this.btn_Acceder.Click += new System.EventHandler(this.btn_Acceder_Click);
            // 
            // panel2
            // 
            this.panel2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(80)))), ((int)(((byte)(200)))));
            this.panel2.Location = new System.Drawing.Point(421, 371);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(10, 32);
            this.panel2.TabIndex = 43;
            // 
            // txt_Password_EMPLEADO
            // 
            this.txt_Password_EMPLEADO.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txt_Password_EMPLEADO.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Password_EMPLEADO.Location = new System.Drawing.Point(475, 272);
            this.txt_Password_EMPLEADO.Name = "txt_Password_EMPLEADO";
            this.txt_Password_EMPLEADO.PasswordChar = '*';
            this.txt_Password_EMPLEADO.Size = new System.Drawing.Size(240, 27);
            this.txt_Password_EMPLEADO.TabIndex = 39;
            // 
            // txt_Usuario_EMPLEADO
            // 
            this.txt_Usuario_EMPLEADO.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txt_Usuario_EMPLEADO.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Usuario_EMPLEADO.Location = new System.Drawing.Point(475, 205);
            this.txt_Usuario_EMPLEADO.Name = "txt_Usuario_EMPLEADO";
            this.txt_Usuario_EMPLEADO.Size = new System.Drawing.Size(240, 27);
            this.txt_Usuario_EMPLEADO.TabIndex = 38;
            // 
            // lbl_Password_EMPLEADO
            // 
            this.lbl_Password_EMPLEADO.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_Password_EMPLEADO.AutoSize = true;
            this.lbl_Password_EMPLEADO.Font = new System.Drawing.Font("Montserrat SemiBold", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Password_EMPLEADO.ForeColor = System.Drawing.Color.White;
            this.lbl_Password_EMPLEADO.Location = new System.Drawing.Point(302, 263);
            this.lbl_Password_EMPLEADO.Name = "lbl_Password_EMPLEADO";
            this.lbl_Password_EMPLEADO.Size = new System.Drawing.Size(180, 42);
            this.lbl_Password_EMPLEADO.TabIndex = 37;
            this.lbl_Password_EMPLEADO.Text = "Contraseña:";
            // 
            // lbl_Usuario_EMPLEADO
            // 
            this.lbl_Usuario_EMPLEADO.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_Usuario_EMPLEADO.AutoSize = true;
            this.lbl_Usuario_EMPLEADO.Font = new System.Drawing.Font("Montserrat SemiBold", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Usuario_EMPLEADO.ForeColor = System.Drawing.Color.White;
            this.lbl_Usuario_EMPLEADO.Location = new System.Drawing.Point(302, 199);
            this.lbl_Usuario_EMPLEADO.Name = "lbl_Usuario_EMPLEADO";
            this.lbl_Usuario_EMPLEADO.Size = new System.Drawing.Size(130, 42);
            this.lbl_Usuario_EMPLEADO.TabIndex = 36;
            this.lbl_Usuario_EMPLEADO.Text = "Usuario:";
            // 
            // lbl_Empleado
            // 
            this.lbl_Empleado.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_Empleado.AutoEllipsis = true;
            this.lbl_Empleado.AutoSize = true;
            this.lbl_Empleado.CausesValidation = false;
            this.lbl_Empleado.Font = new System.Drawing.Font("Montserrat SemiBold", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Empleado.ForeColor = System.Drawing.Color.White;
            this.lbl_Empleado.Location = new System.Drawing.Point(434, 95);
            this.lbl_Empleado.Name = "lbl_Empleado";
            this.lbl_Empleado.Size = new System.Drawing.Size(160, 42);
            this.lbl_Empleado.TabIndex = 45;
            this.lbl_Empleado.Text = "Empleado";
            // 
            // LoginEmpleado
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(45)))), ((int)(((byte)(69)))));
            this.ClientSize = new System.Drawing.Size(1080, 550);
            this.Controls.Add(this.lbl_Empleado);
            this.Controls.Add(this.btn_Acceder);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.txt_Password_EMPLEADO);
            this.Controls.Add(this.txt_Usuario_EMPLEADO);
            this.Controls.Add(this.lbl_Password_EMPLEADO);
            this.Controls.Add(this.lbl_Usuario_EMPLEADO);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "LoginEmpleado";
            this.Text = "LoginEmpleado";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btn_Acceder;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox txt_Password_EMPLEADO;
        private System.Windows.Forms.TextBox txt_Usuario_EMPLEADO;
        private System.Windows.Forms.Label lbl_Password_EMPLEADO;
        private System.Windows.Forms.Label lbl_Usuario_EMPLEADO;
        private System.Windows.Forms.Label lbl_Empleado;
    }
}