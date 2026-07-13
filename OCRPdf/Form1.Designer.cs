namespace OCRPdf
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
            this.GcDatos = new DevExpress.XtraGrid.GridControl();
            this.GvDatos = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.btnCargarPDF = new DevExpress.XtraEditors.SimpleButton();
            this.btnGuardarCSV = new DevExpress.XtraEditors.SimpleButton();
            this.btnCargarModelo = new DevExpress.XtraEditors.SimpleButton();
            this.btnPredecir = new DevExpress.XtraEditors.SimpleButton();
            this.btnEntrenarModelo = new DevExpress.XtraEditors.SimpleButton();
            this.lblArchivo = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.GcDatos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.GvDatos)).BeginInit();
            this.SuspendLayout();
            // 
            // GcDatos
            // 
            this.GcDatos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.GcDatos.Location = new System.Drawing.Point(13, 190);
            this.GcDatos.MainView = this.GvDatos;
            this.GcDatos.Name = "GcDatos";
            this.GcDatos.Size = new System.Drawing.Size(783, 200);
            this.GcDatos.TabIndex = 0;
            this.GcDatos.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.GvDatos});
            // 
            // GvDatos
            // 
            this.GvDatos.GridControl = this.GcDatos;
            this.GvDatos.Name = "GvDatos";
            // 
            // btnCargarPDF
            // 
            this.btnCargarPDF.Location = new System.Drawing.Point(82, 12);
            this.btnCargarPDF.Name = "btnCargarPDF";
            this.btnCargarPDF.Size = new System.Drawing.Size(99, 42);
            this.btnCargarPDF.TabIndex = 1;
            this.btnCargarPDF.Text = "#1  Cargar PDFs";
            this.btnCargarPDF.Click += new System.EventHandler(this.btnCargarPDF_Click);
            // 
            // btnGuardarCSV
            // 
            this.btnGuardarCSV.Location = new System.Drawing.Point(82, 60);
            this.btnGuardarCSV.Name = "btnGuardarCSV";
            this.btnGuardarCSV.Size = new System.Drawing.Size(99, 42);
            this.btnGuardarCSV.TabIndex = 2;
            this.btnGuardarCSV.Text = "#2 Guardar CSV";
            this.btnGuardarCSV.Click += new System.EventHandler(this.btnGuardarCSV_Click);
            // 
            // btnCargarModelo
            // 
            this.btnCargarModelo.Location = new System.Drawing.Point(292, 12);
            this.btnCargarModelo.Name = "btnCargarModelo";
            this.btnCargarModelo.Size = new System.Drawing.Size(99, 42);
            this.btnCargarModelo.TabIndex = 3;
            this.btnCargarModelo.Text = "#4  Cargar Modelo";
            this.btnCargarModelo.Click += new System.EventHandler(this.btnCargarModelo_Click);
            // 
            // btnPredecir
            // 
            this.btnPredecir.Location = new System.Drawing.Point(292, 60);
            this.btnPredecir.Name = "btnPredecir";
            this.btnPredecir.Size = new System.Drawing.Size(119, 42);
            this.btnPredecir.TabIndex = 4;
            this.btnPredecir.Text = "#5  Predecir";
            this.btnPredecir.Click += new System.EventHandler(this.btnPredecir_Click);
            // 
            // btnEntrenarModelo
            // 
            this.btnEntrenarModelo.Location = new System.Drawing.Point(82, 108);
            this.btnEntrenarModelo.Name = "btnEntrenarModelo";
            this.btnEntrenarModelo.Size = new System.Drawing.Size(119, 42);
            this.btnEntrenarModelo.TabIndex = 5;
            this.btnEntrenarModelo.Text = "#3  Entrenar Modelo";
            this.btnEntrenarModelo.Click += new System.EventHandler(this.btnEntrenarModelo_Click);
            // 
            // lblArchivo
            // 
            this.lblArchivo.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.lblArchivo.Appearance.Options.UseFont = true;
            this.lblArchivo.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblArchivo.Location = new System.Drawing.Point(292, 135);
            this.lblArchivo.Name = "lblArchivo";
            this.lblArchivo.Size = new System.Drawing.Size(504, 34);
            this.lblArchivo.TabIndex = 6;
            this.lblArchivo.Text = "labelControl1";
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(292, 115);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(84, 13);
            this.labelControl2.TabIndex = 7;
            this.labelControl2.Text = "Archivo Cargado:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.lblArchivo);
            this.Controls.Add(this.btnEntrenarModelo);
            this.Controls.Add(this.btnPredecir);
            this.Controls.Add(this.btnCargarModelo);
            this.Controls.Add(this.btnGuardarCSV);
            this.Controls.Add(this.btnCargarPDF);
            this.Controls.Add(this.GcDatos);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.GcDatos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.GvDatos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraGrid.GridControl GcDatos;
        private DevExpress.XtraGrid.Views.Grid.GridView GvDatos;
        private DevExpress.XtraEditors.SimpleButton btnCargarPDF;
        private DevExpress.XtraEditors.SimpleButton btnGuardarCSV;
        private DevExpress.XtraEditors.SimpleButton btnCargarModelo;
        private DevExpress.XtraEditors.SimpleButton btnPredecir;
        private DevExpress.XtraEditors.SimpleButton btnEntrenarModelo;
        private DevExpress.XtraEditors.LabelControl lblArchivo;
        private DevExpress.XtraEditors.LabelControl labelControl2;
    }
}

