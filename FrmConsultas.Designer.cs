namespace Sistema_de_Convalidación_de_Notas_y_Cursos
{
    partial class FrmConsultas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmConsultas));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dgvConvalidaciones = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dgvConvalidacionesPorSemestre = new System.Windows.Forms.DataGridView();
            this.ColSemestre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label22 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label21 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label25 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnGraficos = new System.Windows.Forms.Button();
            this.btnConsultas = new System.Windows.Forms.Button();
            this.btnBusqueda = new System.Windows.Forms.Button();
            this.btnGestion = new System.Windows.Forms.Button();
            this.btnRegistro = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.dgvConvalidacionesPorPais = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label6 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.dgvConvalidacionesPorUniversidad = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvConvalidacionesPorEstudiane = new System.Windows.Forms.DataGridView();
            this.ColEstudiantes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColConvalidaciones = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lblTotalConvalidaciones = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.lblSemestreI = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.panel6 = new System.Windows.Forms.Panel();
            this.lblSemestreII = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.panel7 = new System.Windows.Forms.Panel();
            this.lblPaisesDistintos = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConvalidaciones)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConvalidacionesPorSemestre)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConvalidacionesPorPais)).BeginInit();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConvalidacionesPorUniversidad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConvalidacionesPorEstudiane)).BeginInit();
            this.panel4.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel6.SuspendLayout();
            this.panel7.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dgvConvalidaciones);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(205, 232);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(452, 293);
            this.groupBox1.TabIndex = 34;
            this.groupBox1.TabStop = false;
            // 
            // dgvConvalidaciones
            // 
            this.dgvConvalidaciones.AllowUserToAddRows = false;
            this.dgvConvalidaciones.AllowUserToDeleteRows = false;
            this.dgvConvalidaciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvConvalidaciones.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2});
            this.dgvConvalidaciones.Location = new System.Drawing.Point(37, 79);
            this.dgvConvalidaciones.Name = "dgvConvalidaciones";
            this.dgvConvalidaciones.ReadOnly = true;
            this.dgvConvalidaciones.Size = new System.Drawing.Size(384, 150);
            this.dgvConvalidaciones.TabIndex = 10;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.HeaderText = "Pais";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Width = 170;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.HeaderText = "Total";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            this.dataGridViewTextBoxColumn2.Width = 170;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(16, 19);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(245, 24);
            this.label3.TabIndex = 1;
            this.label3.Text = "Convalidaciones por Año";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.label2.Location = new System.Drawing.Point(15, 33);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(415, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "____________________________________________________________________";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(6, 24);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(246, 24);
            this.label7.TabIndex = 2;
            this.label7.Text = "Convalidaciones por País";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(6, 18);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(295, 24);
            this.label9.TabIndex = 5;
            this.label9.Text = "Convalidaciones por Semestre";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.label4.Location = new System.Drawing.Point(6, 33);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(415, 13);
            this.label4.TabIndex = 2;
            this.label4.Text = "____________________________________________________________________";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dgvConvalidacionesPorSemestre);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Location = new System.Drawing.Point(688, 232);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(452, 293);
            this.groupBox2.TabIndex = 35;
            this.groupBox2.TabStop = false;
            // 
            // dgvConvalidacionesPorSemestre
            // 
            this.dgvConvalidacionesPorSemestre.AllowUserToAddRows = false;
            this.dgvConvalidacionesPorSemestre.AllowUserToDeleteRows = false;
            this.dgvConvalidacionesPorSemestre.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvConvalidacionesPorSemestre.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColSemestre,
            this.ColTotal});
            this.dgvConvalidacionesPorSemestre.Location = new System.Drawing.Point(27, 79);
            this.dgvConvalidacionesPorSemestre.Name = "dgvConvalidacionesPorSemestre";
            this.dgvConvalidacionesPorSemestre.ReadOnly = true;
            this.dgvConvalidacionesPorSemestre.Size = new System.Drawing.Size(404, 150);
            this.dgvConvalidacionesPorSemestre.TabIndex = 11;
            // 
            // ColSemestre
            // 
            this.ColSemestre.HeaderText = "Semestre";
            this.ColSemestre.Name = "ColSemestre";
            this.ColSemestre.ReadOnly = true;
            this.ColSemestre.Width = 180;
            // 
            // ColTotal
            // 
            this.ColTotal.HeaderText = "Total";
            this.ColTotal.Name = "ColTotal";
            this.ColTotal.ReadOnly = true;
            this.ColTotal.Width = 180;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.Location = new System.Drawing.Point(211, 842);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(227, 16);
            this.label22.TabIndex = 39;
            this.label22.Text = "Convalidaciones por Estudiante";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.label23.Location = new System.Drawing.Point(211, 851);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(985, 13);
            this.label23.TabIndex = 40;
            this.label23.Text = "_________________________________________________________________________________" +
    "________________________________________________________________________________" +
    "__";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.label5.Location = new System.Drawing.Point(6, 40);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(415, 13);
            this.label5.TabIndex = 3;
            this.label5.Text = "____________________________________________________________________";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(32)))), ((int)(((byte)(97)))));
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.label21);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1281, 104);
            this.panel1.TabIndex = 32;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Sistema_de_Convalidación_de_Notas_y_Cursos.Properties.Resources.gorro_de_graduacion;
            this.pictureBox1.Location = new System.Drawing.Point(5, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(50, 50);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(32)))), ((int)(((byte)(97)))));
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label21.Location = new System.Drawing.Point(61, 29);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(392, 16);
            this.label21.TabIndex = 4;
            this.label21.Text = "Universidad Privada de Tacna — Oficina de Movilidad Estudiantil";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(63)))), ((int)(((byte)(127)))));
            this.panel2.Controls.Add(this.label25);
            this.panel2.Controls.Add(this.label24);
            this.panel2.Location = new System.Drawing.Point(0, 55);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1281, 50);
            this.panel2.TabIndex = 0;
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label25.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label25.Location = new System.Drawing.Point(21, 18);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(123, 13);
            this.label25.TabIndex = 3;
            this.label25.Text = "Módulos del Sistema";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label24.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label24.Location = new System.Drawing.Point(202, 16);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(135, 16);
            this.label24.TabIndex = 2;
            this.label24.Text = "Consultas y Reportes";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(32)))), ((int)(((byte)(97)))));
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(60, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(366, 20);
            this.label1.TabIndex = 3;
            this.label1.Text = "Sistema de Convalidación de Notas y Cursos";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(63)))), ((int)(((byte)(127)))));
            this.panel3.Controls.Add(this.btnGraficos);
            this.panel3.Controls.Add(this.btnConsultas);
            this.panel3.Controls.Add(this.btnBusqueda);
            this.panel3.Controls.Add(this.btnGestion);
            this.panel3.Controls.Add(this.btnRegistro);
            this.panel3.Location = new System.Drawing.Point(-1, 105);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(177, 996);
            this.panel3.TabIndex = 33;
            // 
            // btnGraficos
            // 
            this.btnGraficos.FlatAppearance.BorderSize = 0;
            this.btnGraficos.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gold;
            this.btnGraficos.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(84)))), ((int)(((byte)(153)))));
            this.btnGraficos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGraficos.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnGraficos.Location = new System.Drawing.Point(0, 169);
            this.btnGraficos.Name = "btnGraficos";
            this.btnGraficos.Size = new System.Drawing.Size(177, 43);
            this.btnGraficos.TabIndex = 5;
            this.btnGraficos.Text = "Graficos Estadisticos";
            this.btnGraficos.UseVisualStyleBackColor = true;
            // 
            // btnConsultas
            // 
            this.btnConsultas.FlatAppearance.BorderSize = 0;
            this.btnConsultas.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gold;
            this.btnConsultas.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(84)))), ((int)(((byte)(153)))));
            this.btnConsultas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConsultas.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnConsultas.Location = new System.Drawing.Point(0, 127);
            this.btnConsultas.Name = "btnConsultas";
            this.btnConsultas.Size = new System.Drawing.Size(177, 43);
            this.btnConsultas.TabIndex = 4;
            this.btnConsultas.Text = "Colsultas y Reportes";
            this.btnConsultas.UseVisualStyleBackColor = true;
            // 
            // btnBusqueda
            // 
            this.btnBusqueda.FlatAppearance.BorderSize = 0;
            this.btnBusqueda.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gold;
            this.btnBusqueda.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(84)))), ((int)(((byte)(153)))));
            this.btnBusqueda.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBusqueda.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnBusqueda.Location = new System.Drawing.Point(0, 85);
            this.btnBusqueda.Name = "btnBusqueda";
            this.btnBusqueda.Size = new System.Drawing.Size(177, 43);
            this.btnBusqueda.TabIndex = 3;
            this.btnBusqueda.Text = "Búsqueda";
            this.btnBusqueda.UseVisualStyleBackColor = true;
            // 
            // btnGestion
            // 
            this.btnGestion.FlatAppearance.BorderSize = 0;
            this.btnGestion.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gold;
            this.btnGestion.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(84)))), ((int)(((byte)(153)))));
            this.btnGestion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGestion.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnGestion.Location = new System.Drawing.Point(0, 43);
            this.btnGestion.Name = "btnGestion";
            this.btnGestion.Size = new System.Drawing.Size(177, 43);
            this.btnGestion.TabIndex = 2;
            this.btnGestion.Text = "Gestion de Cursos UPT";
            this.btnGestion.UseVisualStyleBackColor = true;
            // 
            // btnRegistro
            // 
            this.btnRegistro.FlatAppearance.BorderSize = 0;
            this.btnRegistro.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gold;
            this.btnRegistro.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(84)))), ((int)(((byte)(153)))));
            this.btnRegistro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistro.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnRegistro.Location = new System.Drawing.Point(0, 1);
            this.btnRegistro.Name = "btnRegistro";
            this.btnRegistro.Size = new System.Drawing.Size(177, 43);
            this.btnRegistro.TabIndex = 1;
            this.btnRegistro.Text = "Registro de Convalidaciones";
            this.btnRegistro.UseVisualStyleBackColor = true;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.dgvConvalidacionesPorPais);
            this.groupBox4.Controls.Add(this.label7);
            this.groupBox4.Controls.Add(this.label5);
            this.groupBox4.Location = new System.Drawing.Point(205, 547);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(452, 271);
            this.groupBox4.TabIndex = 36;
            this.groupBox4.TabStop = false;
            // 
            // dgvConvalidacionesPorPais
            // 
            this.dgvConvalidacionesPorPais.AllowUserToAddRows = false;
            this.dgvConvalidacionesPorPais.AllowUserToDeleteRows = false;
            this.dgvConvalidacionesPorPais.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvConvalidacionesPorPais.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6});
            this.dgvConvalidacionesPorPais.Location = new System.Drawing.Point(37, 97);
            this.dgvConvalidacionesPorPais.Name = "dgvConvalidacionesPorPais";
            this.dgvConvalidacionesPorPais.ReadOnly = true;
            this.dgvConvalidacionesPorPais.Size = new System.Drawing.Size(384, 150);
            this.dgvConvalidacionesPorPais.TabIndex = 12;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.HeaderText = "Pais";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            this.dataGridViewTextBoxColumn5.Width = 170;
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.HeaderText = "Total";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.ReadOnly = true;
            this.dataGridViewTextBoxColumn6.Width = 170;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.label6.Location = new System.Drawing.Point(6, 40);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(415, 13);
            this.label6.TabIndex = 4;
            this.label6.Text = "____________________________________________________________________";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(9, 24);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(317, 24);
            this.label8.TabIndex = 4;
            this.label8.Text = "Convalidaciones por Universidad";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.dgvConvalidacionesPorUniversidad);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Location = new System.Drawing.Point(688, 547);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(452, 271);
            this.groupBox3.TabIndex = 37;
            this.groupBox3.TabStop = false;
            // 
            // dgvConvalidacionesPorUniversidad
            // 
            this.dgvConvalidacionesPorUniversidad.AllowUserToAddRows = false;
            this.dgvConvalidacionesPorUniversidad.AllowUserToDeleteRows = false;
            this.dgvConvalidacionesPorUniversidad.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvConvalidacionesPorUniversidad.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn7,
            this.dataGridViewTextBoxColumn8});
            this.dgvConvalidacionesPorUniversidad.Location = new System.Drawing.Point(13, 97);
            this.dgvConvalidacionesPorUniversidad.Name = "dgvConvalidacionesPorUniversidad";
            this.dgvConvalidacionesPorUniversidad.ReadOnly = true;
            this.dgvConvalidacionesPorUniversidad.Size = new System.Drawing.Size(384, 150);
            this.dgvConvalidacionesPorUniversidad.TabIndex = 13;
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.HeaderText = "Pais";
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            this.dataGridViewTextBoxColumn7.ReadOnly = true;
            this.dataGridViewTextBoxColumn7.Width = 170;
            // 
            // dataGridViewTextBoxColumn8
            // 
            this.dataGridViewTextBoxColumn8.HeaderText = "Total";
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            this.dataGridViewTextBoxColumn8.ReadOnly = true;
            this.dataGridViewTextBoxColumn8.Width = 170;
            // 
            // dgvConvalidacionesPorEstudiane
            // 
            this.dgvConvalidacionesPorEstudiane.AllowUserToAddRows = false;
            this.dgvConvalidacionesPorEstudiane.AllowUserToDeleteRows = false;
            this.dgvConvalidacionesPorEstudiane.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvConvalidacionesPorEstudiane.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColEstudiantes,
            this.ColConvalidaciones});
            this.dgvConvalidacionesPorEstudiane.Location = new System.Drawing.Point(210, 893);
            this.dgvConvalidacionesPorEstudiane.Name = "dgvConvalidacionesPorEstudiane";
            this.dgvConvalidacionesPorEstudiane.ReadOnly = true;
            this.dgvConvalidacionesPorEstudiane.Size = new System.Drawing.Size(944, 150);
            this.dgvConvalidacionesPorEstudiane.TabIndex = 41;
            // 
            // ColEstudiantes
            // 
            this.ColEstudiantes.HeaderText = "Estudiantes";
            this.ColEstudiantes.Name = "ColEstudiantes";
            this.ColEstudiantes.ReadOnly = true;
            this.ColEstudiantes.Width = 450;
            // 
            // ColConvalidaciones
            // 
            this.ColConvalidaciones.HeaderText = "Convalidaciones";
            this.ColConvalidaciones.Name = "ColConvalidaciones";
            this.ColConvalidaciones.ReadOnly = true;
            this.ColConvalidaciones.Width = 450;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel4.Controls.Add(this.lblTotalConvalidaciones);
            this.panel4.Controls.Add(this.label10);
            this.panel4.Location = new System.Drawing.Point(193, 131);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(233, 78);
            this.panel4.TabIndex = 42;
            // 
            // lblTotalConvalidaciones
            // 
            this.lblTotalConvalidaciones.AutoSize = true;
            this.lblTotalConvalidaciones.Location = new System.Drawing.Point(13, 45);
            this.lblTotalConvalidaciones.Name = "lblTotalConvalidaciones";
            this.lblTotalConvalidaciones.Size = new System.Drawing.Size(41, 13);
            this.lblTotalConvalidaciones.TabIndex = 1;
            this.lblTotalConvalidaciones.Text = "label14";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(13, 16);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(175, 18);
            this.label10.TabIndex = 0;
            this.label10.Text = "Total Convalidaciones";
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.panel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel5.Controls.Add(this.lblSemestreI);
            this.panel5.Controls.Add(this.label11);
            this.panel5.Location = new System.Drawing.Point(432, 131);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(233, 78);
            this.panel5.TabIndex = 43;
            // 
            // lblSemestreI
            // 
            this.lblSemestreI.AutoSize = true;
            this.lblSemestreI.Location = new System.Drawing.Point(12, 45);
            this.lblSemestreI.Name = "lblSemestreI";
            this.lblSemestreI.Size = new System.Drawing.Size(41, 13);
            this.lblSemestreI.TabIndex = 2;
            this.lblSemestreI.Text = "label15";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(12, 16);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(89, 18);
            this.label11.TabIndex = 1;
            this.label11.Text = "Semestre I";
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.panel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel6.Controls.Add(this.lblSemestreII);
            this.panel6.Controls.Add(this.label12);
            this.panel6.Location = new System.Drawing.Point(685, 131);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(233, 78);
            this.panel6.TabIndex = 43;
            // 
            // lblSemestreII
            // 
            this.lblSemestreII.AutoSize = true;
            this.lblSemestreII.Location = new System.Drawing.Point(12, 45);
            this.lblSemestreII.Name = "lblSemestreII";
            this.lblSemestreII.Size = new System.Drawing.Size(41, 13);
            this.lblSemestreII.TabIndex = 3;
            this.lblSemestreII.Text = "label16";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(8, 16);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(93, 18);
            this.label12.TabIndex = 2;
            this.label12.Text = "Semestre II";
            // 
            // panel7
            // 
            this.panel7.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.panel7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel7.Controls.Add(this.lblPaisesDistintos);
            this.panel7.Controls.Add(this.label13);
            this.panel7.Location = new System.Drawing.Point(924, 131);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(233, 78);
            this.panel7.TabIndex = 43;
            // 
            // lblPaisesDistintos
            // 
            this.lblPaisesDistintos.AutoSize = true;
            this.lblPaisesDistintos.Location = new System.Drawing.Point(13, 45);
            this.lblPaisesDistintos.Name = "lblPaisesDistintos";
            this.lblPaisesDistintos.Size = new System.Drawing.Size(41, 13);
            this.lblPaisesDistintos.TabIndex = 4;
            this.lblPaisesDistintos.Text = "label18";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(13, 16);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(131, 18);
            this.label13.TabIndex = 3;
            this.label13.Text = "Países Distintos";
            // 
            // FrmConsultas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1227, 1059);
            this.Controls.Add(this.panel7);
            this.Controls.Add(this.panel6);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.dgvConvalidacionesPorEstudiane);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.label22);
            this.Controls.Add(this.label23);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox4);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmConsultas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmConsultas";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConvalidaciones)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConvalidacionesPorSemestre)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConvalidacionesPorPais)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConvalidacionesPorUniversidad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConvalidacionesPorEstudiane)).EndInit();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.panel7.ResumeLayout(false);
            this.panel7.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button btnGraficos;
        private System.Windows.Forms.Button btnConsultas;
        private System.Windows.Forms.Button btnBusqueda;
        private System.Windows.Forms.Button btnGestion;
        private System.Windows.Forms.Button btnRegistro;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.DataGridView dgvConvalidaciones;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridView dgvConvalidacionesPorSemestre;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColSemestre;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColTotal;
        private System.Windows.Forms.DataGridView dgvConvalidacionesPorPais;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridView dgvConvalidacionesPorUniversidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.DataGridView dgvConvalidacionesPorEstudiane;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColEstudiantes;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColConvalidaciones;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Label lblTotalConvalidaciones;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lblSemestreI;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lblSemestreII;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label lblPaisesDistintos;
        private System.Windows.Forms.Label label13;
    }
}