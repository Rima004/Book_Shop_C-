namespace bd_1
{
    partial class Publisher_report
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Publisher_report));
            this.View_table_PublishersBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.iNDIVIDUAL_3DataSet1 = new bd_1.INDIVIDUAL_3DataSet1();
            this.viewBookCountByPublisherBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.iNDIVIDUAL_3Publishers_2 = new bd_1.INDIVIDUAL_3Publishers_2();
            this.viewPublisherBookCountBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.reportViewer2 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.viewtablePublishersBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.view_table_PublishersTableAdapter = new bd_1.INDIVIDUAL_3DataSet1TableAdapters.View_table_PublishersTableAdapter();
            this.view_BookCountByPublisherTableAdapter = new bd_1.INDIVIDUAL_3Publishers_2TableAdapters.View_BookCountByPublisherTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.View_table_PublishersBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iNDIVIDUAL_3DataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewBookCountByPublisherBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iNDIVIDUAL_3Publishers_2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewPublisherBookCountBindingSource)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.viewtablePublishersBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // View_table_PublishersBindingSource
            // 
            this.View_table_PublishersBindingSource.DataMember = "View_table_Publishers";
            this.View_table_PublishersBindingSource.DataSource = this.iNDIVIDUAL_3DataSet1;
            // 
            // iNDIVIDUAL_3DataSet1
            // 
            this.iNDIVIDUAL_3DataSet1.DataSetName = "INDIVIDUAL_3DataSet1";
            this.iNDIVIDUAL_3DataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // viewBookCountByPublisherBindingSource
            // 
            this.viewBookCountByPublisherBindingSource.DataMember = "View_BookCountByPublisher";
            this.viewBookCountByPublisherBindingSource.DataSource = this.iNDIVIDUAL_3Publishers_2;
            // 
            // iNDIVIDUAL_3Publishers_2
            // 
            this.iNDIVIDUAL_3Publishers_2.DataSetName = "INDIVIDUAL_3Publishers_2";
            this.iNDIVIDUAL_3Publishers_2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // viewPublisherBookCountBindingSource
            // 
            this.viewPublisherBookCountBindingSource.DataMember = "View_PublisherBookCount";
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportViewer1.DocumentMapWidth = 1;
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.View_table_PublishersBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "bd_1.Publishers_1.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(3, 3);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Padding = new System.Windows.Forms.Padding(500, 0, 0, 0);
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(860, 547);
            this.reportViewer1.TabIndex = 0;
            this.reportViewer1.Load += new System.EventHandler(this.reportViewer1_Load);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(874, 586);
            this.tabControl1.TabIndex = 1;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.AliceBlue;
            this.tabPage1.Controls.Add(this.reportViewer1);
            this.tabPage1.Font = new System.Drawing.Font("SimSun", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage1.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.tabPage1.Location = new System.Drawing.Point(4, 29);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(866, 553);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "information about the publisher";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.reportViewer2);
            this.tabPage2.Location = new System.Drawing.Point(4, 29);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(866, 553);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Number of books by publisher";
            this.tabPage2.UseVisualStyleBackColor = true;
            this.tabPage2.Click += new System.EventHandler(this.tabPage2_Click);
            // 
            // reportViewer2
            // 
            this.reportViewer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportViewer2.DocumentMapWidth = 1;
            reportDataSource2.Name = "DataSet1";
            reportDataSource2.Value = this.viewBookCountByPublisherBindingSource;
            this.reportViewer2.LocalReport.DataSources.Add(reportDataSource2);
            this.reportViewer2.LocalReport.ReportEmbeddedResource = "bd_1.Publishers_2.rdlc";
            this.reportViewer2.Location = new System.Drawing.Point(3, 3);
            this.reportViewer2.Name = "reportViewer2";
            this.reportViewer2.Padding = new System.Windows.Forms.Padding(300, 0, 0, 0);
            this.reportViewer2.ServerReport.BearerToken = null;
            this.reportViewer2.Size = new System.Drawing.Size(860, 547);
            this.reportViewer2.TabIndex = 0;
            // 
            // viewtablePublishersBindingSource
            // 
            this.viewtablePublishersBindingSource.DataMember = "View_table_Publishers";
            this.viewtablePublishersBindingSource.DataSource = this.iNDIVIDUAL_3DataSet1;
            // 
            // view_table_PublishersTableAdapter
            // 
            this.view_table_PublishersTableAdapter.ClearBeforeFill = true;
            // 
            // view_BookCountByPublisherTableAdapter
            // 
            this.view_BookCountByPublisherTableAdapter.ClearBeforeFill = true;
            // 
            // Publisher_report
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(874, 586);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Publisher_report";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Publishers report";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Publisher_report_Load);
            ((System.ComponentModel.ISupportInitialize)(this.View_table_PublishersBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iNDIVIDUAL_3DataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewBookCountByPublisherBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iNDIVIDUAL_3Publishers_2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewPublisherBookCountBindingSource)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.viewtablePublishersBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private INDIVIDUAL_3DataSet1 iNDIVIDUAL_3DataSet1;
        private System.Windows.Forms.BindingSource viewtablePublishersBindingSource;
        private INDIVIDUAL_3DataSet1TableAdapters.View_table_PublishersTableAdapter view_table_PublishersTableAdapter;
        private System.Windows.Forms.BindingSource View_table_PublishersBindingSource;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer2;
        private System.Windows.Forms.BindingSource viewPublisherBookCountBindingSource;
        private INDIVIDUAL_3Publishers_2 iNDIVIDUAL_3Publishers_2;
        private System.Windows.Forms.BindingSource viewBookCountByPublisherBindingSource;
        private INDIVIDUAL_3Publishers_2TableAdapters.View_BookCountByPublisherTableAdapter view_BookCountByPublisherTableAdapter;
    }
}