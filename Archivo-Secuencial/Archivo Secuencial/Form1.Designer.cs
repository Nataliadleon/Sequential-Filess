namespace Archivo_Secuencial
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
        ///  the contents of this method by the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            BtnCrearArchivo = new Button();
            BtnMoverArchivo = new Button();
            labelDatos = new Label();
            btnEliminar = new Button();
            btnCopiar = new Button();
            btnVerPropiedades = new Button();
            dgvDatos = new DataGridView();
            dgvPropiedades = new DataGridView();
            btnRenombrar = new Button();
            btnAbrirArchivo = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPropiedades).BeginInit();
            SuspendLayout();
            // 
            // BtnCrearArchivo
            // 
            BtnCrearArchivo.BackColor = Color.Transparent;
            BtnCrearArchivo.BackgroundImage = (Image)resources.GetObject("BtnCrearArchivo.BackgroundImage");
            BtnCrearArchivo.BackgroundImageLayout = ImageLayout.Zoom;
            BtnCrearArchivo.FlatAppearance.BorderSize = 0;
            BtnCrearArchivo.ForeColor = SystemColors.ControlLightLight;
            BtnCrearArchivo.Location = new Point(423, 421);
            BtnCrearArchivo.Name = "BtnCrearArchivo";
            BtnCrearArchivo.Size = new Size(43, 43);
            BtnCrearArchivo.TabIndex = 2;
            BtnCrearArchivo.UseVisualStyleBackColor = false;
            BtnCrearArchivo.Click += BtnCrearArchivo_click;
            // 
            // BtnMoverArchivo
            // 
            BtnMoverArchivo.Location = new Point(126, 421);
            BtnMoverArchivo.Name = "BtnMoverArchivo";
            BtnMoverArchivo.Size = new Size(68, 29);
            BtnMoverArchivo.TabIndex = 3;
            BtnMoverArchivo.Text = "Mover Archivo";
            BtnMoverArchivo.UseVisualStyleBackColor = true;
            BtnMoverArchivo.Click += BtnMoverArchivo_Click;
            // 
            // labelDatos
            // 
            labelDatos.AutoSize = true;
            labelDatos.Location = new Point(12, 12);
            labelDatos.Name = "labelDatos";
            labelDatos.Size = new Size(224, 20);
            labelDatos.TabIndex = 0;
            labelDatos.Text = "Comienza a redactar tu archivo...";
            // 
            // btnEliminar
            // 
            btnEliminar.BackgroundImage = (Image)resources.GetObject("btnEliminar.BackgroundImage");
            btnEliminar.BackgroundImageLayout = ImageLayout.Zoom;
            btnEliminar.Location = new Point(374, 421);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(43, 43);
            btnEliminar.TabIndex = 4;
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnCopiar
            // 
            btnCopiar.BackgroundImage = (Image)resources.GetObject("btnCopiar.BackgroundImage");
            btnCopiar.BackgroundImageLayout = ImageLayout.Zoom;
            btnCopiar.Location = new Point(316, 421);
            btnCopiar.Name = "btnCopiar";
            btnCopiar.Size = new Size(52, 43);
            btnCopiar.TabIndex = 5;
            btnCopiar.UseVisualStyleBackColor = true;
            btnCopiar.Click += btnCopiar_Click;
            // 
            // btnVerPropiedades
            // 
            btnVerPropiedades.Location = new Point(500, 421);
            btnVerPropiedades.Name = "btnVerPropiedades";
            btnVerPropiedades.Size = new Size(226, 29);
            btnVerPropiedades.TabIndex = 6;
            btnVerPropiedades.Text = "Ver propiedades";
            btnVerPropiedades.UseVisualStyleBackColor = true;
            btnVerPropiedades.Click += btnVerPropiedades_Click;
            // 
            // dgvDatos
            // 
            dgvDatos.BackgroundColor = SystemColors.Control;
            dgvDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatos.Location = new Point(12, 35);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.RowHeadersWidth = 51;
            dgvDatos.Size = new Size(454, 380);
            dgvDatos.TabIndex = 8;
            // 
            // dgvPropiedades
            // 
            dgvPropiedades.BackgroundColor = SystemColors.Control;
            dgvPropiedades.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPropiedades.Location = new Point(500, 35);
            dgvPropiedades.Name = "dgvPropiedades";
            dgvPropiedades.RowHeadersWidth = 51;
            dgvPropiedades.Size = new Size(226, 380);
            dgvPropiedades.TabIndex = 9;
            // 
            // btnRenombrar
            // 
            btnRenombrar.BackgroundImage = (Image)resources.GetObject("btnRenombrar.BackgroundImage");
            btnRenombrar.BackgroundImageLayout = ImageLayout.Zoom;
            btnRenombrar.Location = new Point(258, 421);
            btnRenombrar.Name = "btnRenombrar";
            btnRenombrar.Size = new Size(54, 43);
            btnRenombrar.TabIndex = 10;
            btnRenombrar.UseVisualStyleBackColor = true;
            btnRenombrar.Click += btnRenombrar_Click;
            // 
            // btnAbrirArchivo
            // 
            btnAbrirArchivo.BackgroundImage = (Image)resources.GetObject("btnAbrirArchivo.BackgroundImage");
            btnAbrirArchivo.BackgroundImageLayout = ImageLayout.Zoom;
            btnAbrirArchivo.Location = new Point(200, 421);
            btnAbrirArchivo.Name = "btnAbrirArchivo";
            btnAbrirArchivo.Size = new Size(52, 43);
            btnAbrirArchivo.TabIndex = 11;
            btnAbrirArchivo.UseVisualStyleBackColor = true;
            btnAbrirArchivo.Click += btnAbrirArchivo_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            ClientSize = new Size(784, 471);
            Controls.Add(btnAbrirArchivo);
            Controls.Add(btnRenombrar);
            Controls.Add(dgvPropiedades);
            Controls.Add(dgvDatos);
            Controls.Add(btnVerPropiedades);
            Controls.Add(btnCopiar);
            Controls.Add(btnEliminar);
            Controls.Add(BtnMoverArchivo);
            Controls.Add(BtnCrearArchivo);
            Controls.Add(labelDatos);
            Name = "Form1";
            Text = "Archivos Secuenciales";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPropiedades).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BtnCrearArchivo;
        private Button BtnMoverArchivo;
        private Label labelDatos;
        private Button btnEliminar;
        private Button btnCopiar;
        private Button btnVerPropiedades;
        private DataGridView dgvDatos;
        private DataGridView dgvPropiedades;
        private Button btnRenombrar;
        private Button btnAbrirArchivo;
    }
}
