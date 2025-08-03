namespace bd_1
{
    partial class Reader_Report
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
            this.components = new System.ComponentModel.Container();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource1 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource2 = new Microsoft.Reporting.WinForms.ReportDataSource();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Reader_Report));
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.reportViewer2 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.iNDIVIDUAL_3Reader_1 = new bd_1.INDIVIDUAL_3Reader_1();
            this.viewReaderLoanStatsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.view_ReaderLoanStatsTableAdapter = new bd_1.INDIVIDUAL_3Reader_1TableAdapters.View_ReaderLoanStatsTableAdapter();
            this.iNDIVIDUAL_3Reader_2 = new bd_1.INDIVIDUAL_3Reader_2();
            this.readersViewBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.readers_ViewTableAdapter = new bd_1.INDIVIDUAL_3Reader_2TableAdapters.Readers_ViewTableAdapter();
            this.guna2Panel1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iNDIVIDUAL_3Reader_1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewReaderLoanStatsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iNDIVIDUAL_3Reader_2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.readersViewBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BackColor = System.Drawing.Color.AliceBlue;
            this.guna2Panel1.Controls.Add(this.tabControl1);
            this.guna2Panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Panel1.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(1018, 642);
            this.guna2Panel1.TabIndex = 1;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1018, 642);
            this.tabControl1.TabIndex = 2;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.reportViewer2);
            this.tabPage1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tabPage1.Location = new System.Drawing.Point(4, 29);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1010, 609);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Reader take";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // reportViewer2
            // 
            this.reportViewer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportViewer2.DocumentMapWidth = 94;
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.viewReaderLoanStatsBindingSource;
            this.reportViewer2.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer2.LocalReport.ReportEmbeddedResource = "bd_1.Reader_1.rdlc";
            this.reportViewer2.Location = new System.Drawing.Point(3, 3);
            this.reportViewer2.Name = "reportViewer2";
            this.reportViewer2.Padding = new System.Windows.Forms.Padding(350, 0, 0, 5);
            this.reportViewer2.ServerReport.BearerToken = null;
            this.reportViewer2.Size = new System.Drawing.Size(1004, 603);
            this.reportViewer2.TabIndex = 1;
            this.reportViewer2.Load += new System.EventHandler(this.reportViewer2_Load);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.reportViewer1);
            this.tabPage2.Location = new System.Drawing.Point(4, 29);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1010, 609);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Information about readers";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportViewer1.DocumentMapWidth = 1;
            reportDataSource2.Name = "DataSet1";
            reportDataSource2.Value = this.readersViewBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource2);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "bd_1.Reader_2.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(3, 3);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Padding = new System.Windows.Forms.Padding(100, 0, 0, 0);
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(1004, 603);
            this.reportViewer1.TabIndex = 0;
            this.reportViewer1.Load += new System.EventHandler(this.reportViewer1_Load_1);
            // 
            // iNDIVIDUAL_3Reader_1
            // 
            this.iNDIVIDUAL_3Reader_1.DataSetName = "INDIVIDUAL_3Reader_1";
            this.iNDIVIDUAL_3Reader_1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // viewReaderLoanStatsBindingSource
            // 
            this.viewReaderLoanStatsBindingSource.DataMember = "View_ReaderLoanStats";
            this.viewReaderLoanStatsBindingSource.DataSource = this.iNDIVIDUAL_3Reader_1;
            // 
            // view_ReaderLoanStatsTableAdapter
            // 
            this.view_ReaderLoanStatsTableAdapter.ClearBeforeFill = true;
            // 
            // iNDIVIDUAL_3Reader_2
            // 
            this.iNDIVIDUAL_3Reader_2.DataSetName = "INDIVIDUAL_3Reader_2";
            this.iNDIVIDUAL_3Reader_2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // readersViewBindingSource
            // 
            this.readersViewBindingSource.DataMember = "Readers_View";
            this.readersViewBindingSource.DataSource = this.iNDIVIDUAL_3Reader_2;
            // 
            // readers_ViewTableAdapter
            // 
            this.readers_ViewTableAdapter.ClearBeforeFill = true;
            // 
            // Reader_Report
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1018, 642);
            this.Controls.Add(this.guna2Panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Reader_Report";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Отчет";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Reader_Report_Load);
            this.guna2Panel1.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.iNDIVIDUAL_3Reader_1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewReaderLoanStatsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iNDIVIDUAL_3Reader_2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.readersViewBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer2;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private INDIVIDUAL_3Reader_1 iNDIVIDUAL_3Reader_1;
        private System.Windows.Forms.BindingSource viewReaderLoanStatsBindingSource;
        private INDIVIDUAL_3Reader_1TableAdapters.View_ReaderLoanStatsTableAdapter view_ReaderLoanStatsTableAdapter;
        private INDIVIDUAL_3Reader_2 iNDIVIDUAL_3Reader_2;
        private System.Windows.Forms.BindingSource readersViewBindingSource;
        private INDIVIDUAL_3Reader_2TableAdapters.Readers_ViewTableAdapter readers_ViewTableAdapter;
    }
}