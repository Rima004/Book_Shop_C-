namespace bd_1
{
    partial class Report_loans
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Report_loans));
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.iNDIVIDUAL_3Loan_1 = new bd_1.INDIVIDUAL_3Loan_1();
            this.viewBookLoanStatsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.view_BookLoanStatsTableAdapter = new bd_1.INDIVIDUAL_3Loan_1TableAdapters.View_BookLoanStatsTableAdapter();
            this.reportViewer2 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.iNDIVIDUAL_3Loans_r_2 = new bd_1.INDIVIDUAL_3Loans_r_2();
            this.viewOrderItemsDetailsEnBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.view_OrderItems_Details_EnTableAdapter = new bd_1.INDIVIDUAL_3Loans_r_2TableAdapters.View_OrderItems_Details_EnTableAdapter();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iNDIVIDUAL_3Loan_1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewBookLoanStatsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iNDIVIDUAL_3Loans_r_2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewOrderItemsDetailsEnBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(800, 450);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.reportViewer1);
            this.tabPage1.Location = new System.Drawing.Point(4, 29);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(792, 417);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Book statistics";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.reportViewer2);
            this.tabPage2.Location = new System.Drawing.Point(4, 29);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(792, 417);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Information about lending books";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.viewBookLoanStatsBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "bd_1.Loan_r_1.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(3, 3);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Padding = new System.Windows.Forms.Padding(300, 0, 0, 0);
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(786, 411);
            this.reportViewer1.TabIndex = 0;
            // 
            // iNDIVIDUAL_3Loan_1
            // 
            this.iNDIVIDUAL_3Loan_1.DataSetName = "INDIVIDUAL_3Loan_1";
            this.iNDIVIDUAL_3Loan_1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // viewBookLoanStatsBindingSource
            // 
            this.viewBookLoanStatsBindingSource.DataMember = "View_BookLoanStats";
            this.viewBookLoanStatsBindingSource.DataSource = this.iNDIVIDUAL_3Loan_1;
            // 
            // view_BookLoanStatsTableAdapter
            // 
            this.view_BookLoanStatsTableAdapter.ClearBeforeFill = true;
            // 
            // reportViewer2
            // 
            this.reportViewer2.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource2.Name = "DataSet1";
            reportDataSource2.Value = this.viewOrderItemsDetailsEnBindingSource;
            this.reportViewer2.LocalReport.DataSources.Add(reportDataSource2);
            this.reportViewer2.LocalReport.ReportEmbeddedResource = "bd_1.Loans_2.rdlc";
            this.reportViewer2.Location = new System.Drawing.Point(3, 3);
            this.reportViewer2.Name = "reportViewer2";
            this.reportViewer2.Padding = new System.Windows.Forms.Padding(300, 0, 0, 0);
            this.reportViewer2.ServerReport.BearerToken = null;
            this.reportViewer2.Size = new System.Drawing.Size(786, 411);
            this.reportViewer2.TabIndex = 0;
            // 
            // iNDIVIDUAL_3Loans_r_2
            // 
            this.iNDIVIDUAL_3Loans_r_2.DataSetName = "INDIVIDUAL_3Loans_r_2";
            this.iNDIVIDUAL_3Loans_r_2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // viewOrderItemsDetailsEnBindingSource
            // 
            this.viewOrderItemsDetailsEnBindingSource.DataMember = "View_OrderItems_Details_En";
            this.viewOrderItemsDetailsEnBindingSource.DataSource = this.iNDIVIDUAL_3Loans_r_2;
            // 
            // view_OrderItems_Details_EnTableAdapter
            // 
            this.view_OrderItems_Details_EnTableAdapter.ClearBeforeFill = true;
            // 
            // Report_loans
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Report_loans";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Report";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Report_loans_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.iNDIVIDUAL_3Loan_1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewBookLoanStatsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iNDIVIDUAL_3Loans_r_2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewOrderItemsDetailsEnBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private INDIVIDUAL_3Loan_1 iNDIVIDUAL_3Loan_1;
        private System.Windows.Forms.BindingSource viewBookLoanStatsBindingSource;
        private INDIVIDUAL_3Loan_1TableAdapters.View_BookLoanStatsTableAdapter view_BookLoanStatsTableAdapter;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer2;
        private INDIVIDUAL_3Loans_r_2 iNDIVIDUAL_3Loans_r_2;
        private System.Windows.Forms.BindingSource viewOrderItemsDetailsEnBindingSource;
        private INDIVIDUAL_3Loans_r_2TableAdapters.View_OrderItems_Details_EnTableAdapter view_OrderItems_Details_EnTableAdapter;
    }
}