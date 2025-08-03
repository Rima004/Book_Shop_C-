namespace bd_1
{
    partial class Form_Report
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Report));
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.iNDIVIDUAL_3Author_1 = new bd_1.INDIVIDUAL_3Author_1();
            this.authorGenreCountBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.authorGenreCountTableAdapter = new bd_1.INDIVIDUAL_3Author_1TableAdapters.AuthorGenreCountTableAdapter();
            this.reportViewer2 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.iNDIVIDUAL_3Author_2 = new bd_1.INDIVIDUAL_3Author_2();
            this.viewAuthorInfoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.view_AuthorInfoTableAdapter = new bd_1.INDIVIDUAL_3Author_2TableAdapters.View_AuthorInfoTableAdapter();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iNDIVIDUAL_3Author_1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.authorGenreCountBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iNDIVIDUAL_3Author_2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewAuthorInfoBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.authorGenreCountBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "bd_1.Author_1_report.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(3, 3);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Padding = new System.Windows.Forms.Padding(250, 0, 0, 0);
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(1296, 664);
            this.reportViewer1.TabIndex = 0;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1310, 703);
            this.tabControl1.TabIndex = 1;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.reportViewer1);
            this.tabPage1.Location = new System.Drawing.Point(4, 29);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1302, 670);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Number of genres in which the author wrote";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.reportViewer2);
            this.tabPage2.Location = new System.Drawing.Point(4, 29);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1302, 670);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "information about the authors";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // iNDIVIDUAL_3Author_1
            // 
            this.iNDIVIDUAL_3Author_1.DataSetName = "INDIVIDUAL_3Author_1";
            this.iNDIVIDUAL_3Author_1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // authorGenreCountBindingSource
            // 
            this.authorGenreCountBindingSource.DataMember = "AuthorGenreCount";
            this.authorGenreCountBindingSource.DataSource = this.iNDIVIDUAL_3Author_1;
            // 
            // authorGenreCountTableAdapter
            // 
            this.authorGenreCountTableAdapter.ClearBeforeFill = true;
            // 
            // reportViewer2
            // 
            this.reportViewer2.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource2.Name = "DataSet1";
            reportDataSource2.Value = this.viewAuthorInfoBindingSource;
            this.reportViewer2.LocalReport.DataSources.Add(reportDataSource2);
            this.reportViewer2.LocalReport.ReportEmbeddedResource = "bd_1.Author_report_2.rdlc";
            this.reportViewer2.Location = new System.Drawing.Point(3, 3);
            this.reportViewer2.Name = "reportViewer2";
            this.reportViewer2.Padding = new System.Windows.Forms.Padding(400, 0, 0, 0);
            this.reportViewer2.ServerReport.BearerToken = null;
            this.reportViewer2.Size = new System.Drawing.Size(1296, 664);
            this.reportViewer2.TabIndex = 0;
            // 
            // iNDIVIDUAL_3Author_2
            // 
            this.iNDIVIDUAL_3Author_2.DataSetName = "INDIVIDUAL_3Author_2";
            this.iNDIVIDUAL_3Author_2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // viewAuthorInfoBindingSource
            // 
            this.viewAuthorInfoBindingSource.DataMember = "View_AuthorInfo";
            this.viewAuthorInfoBindingSource.DataSource = this.iNDIVIDUAL_3Author_2;
            // 
            // view_AuthorInfoTableAdapter
            // 
            this.view_AuthorInfoTableAdapter.ClearBeforeFill = true;
            // 
            // Form_Report
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1310, 703);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form_Report";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Report";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form_Report_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.iNDIVIDUAL_3Author_1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.authorGenreCountBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iNDIVIDUAL_3Author_2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewAuthorInfoBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private INDIVIDUAL_3Author_1 iNDIVIDUAL_3Author_1;
        private System.Windows.Forms.BindingSource authorGenreCountBindingSource;
        private INDIVIDUAL_3Author_1TableAdapters.AuthorGenreCountTableAdapter authorGenreCountTableAdapter;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer2;
        private INDIVIDUAL_3Author_2 iNDIVIDUAL_3Author_2;
        private System.Windows.Forms.BindingSource viewAuthorInfoBindingSource;
        private INDIVIDUAL_3Author_2TableAdapters.View_AuthorInfoTableAdapter view_AuthorInfoTableAdapter;
    }
}