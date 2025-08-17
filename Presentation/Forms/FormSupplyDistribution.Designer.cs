namespace Globus.Docs.UniversalReports.Presentation.Forms
{
    partial class FormSupplyDistribution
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
            this.buttonLoadFile = new System.Windows.Forms.Button();
            this.textBoxFileName = new System.Windows.Forms.TextBox();
            this.buttonMakeReport = new System.Windows.Forms.Button();
            this.groupBoxTypes = new System.Windows.Forms.GroupBox();
            this.checkBoxDetails = new System.Windows.Forms.CheckBox();
            this.checkBoxStandartItems = new System.Windows.Forms.CheckBox();
            this.checkBoxOtherItems = new System.Windows.Forms.CheckBox();
            this.textBoxSpecificationOrder = new System.Windows.Forms.TextBox();
            this.textBoxOrderNumber = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.checkBoxIsResultManyFiles = new System.Windows.Forms.CheckBox();
            this.groupBoxOptions = new System.Windows.Forms.GroupBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.checkBox3 = new System.Windows.Forms.CheckBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.groupBoxReportObjects = new System.Windows.Forms.GroupBox();
            this.radioButtonObjectsByFile = new System.Windows.Forms.RadioButton();
            this.radioButtonSelectedObject = new System.Windows.Forms.RadioButton();
            this.checkBoxIsFirstLevelHierarchy = new System.Windows.Forms.CheckBox();
            this.groupBoxTypes.SuspendLayout();
            this.groupBoxOptions.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBoxReportObjects.SuspendLayout();
            this.SuspendLayout();
            // 
            // buttonLoadFile
            // 
            this.buttonLoadFile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonLoadFile.Enabled = false;
            this.buttonLoadFile.Location = new System.Drawing.Point(476, 48);
            this.buttonLoadFile.Name = "buttonLoadFile";
            this.buttonLoadFile.Size = new System.Drawing.Size(35, 23);
            this.buttonLoadFile.TabIndex = 15;
            this.buttonLoadFile.Text = "...";
            this.buttonLoadFile.UseVisualStyleBackColor = true;
            this.buttonLoadFile.Click += new System.EventHandler(this.buttonLoadFile_Click);
            // 
            // textBoxFileName
            // 
            this.textBoxFileName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxFileName.Enabled = false;
            this.textBoxFileName.Location = new System.Drawing.Point(139, 50);
            this.textBoxFileName.Name = "textBoxFileName";
            this.textBoxFileName.Size = new System.Drawing.Size(347, 20);
            this.textBoxFileName.TabIndex = 14;
            // 
            // buttonMakeReport
            // 
            this.buttonMakeReport.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonMakeReport.Location = new System.Drawing.Point(24, 369);
            this.buttonMakeReport.Name = "buttonMakeReport";
            this.buttonMakeReport.Size = new System.Drawing.Size(536, 23);
            this.buttonMakeReport.TabIndex = 13;
            this.buttonMakeReport.Text = "Сформировать отчет";
            this.buttonMakeReport.UseVisualStyleBackColor = true;
            this.buttonMakeReport.Click += new System.EventHandler(this.buttonMakeReport_Click);
            // 
            // groupBoxTypes
            // 
            this.groupBoxTypes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxTypes.Controls.Add(this.checkBoxDetails);
            this.groupBoxTypes.Controls.Add(this.checkBoxStandartItems);
            this.groupBoxTypes.Controls.Add(this.checkBoxOtherItems);
            this.groupBoxTypes.Location = new System.Drawing.Point(6, 90);
            this.groupBoxTypes.Name = "groupBoxTypes";
            this.groupBoxTypes.Size = new System.Drawing.Size(512, 69);
            this.groupBoxTypes.TabIndex = 11;
            this.groupBoxTypes.TabStop = false;
            this.groupBoxTypes.Text = "Типы объектов";
            // 
            // checkBoxDetails
            // 
            this.checkBoxDetails.AutoSize = true;
            this.checkBoxDetails.Checked = true;
            this.checkBoxDetails.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxDetails.Location = new System.Drawing.Point(211, 23);
            this.checkBoxDetails.Name = "checkBoxDetails";
            this.checkBoxDetails.Size = new System.Drawing.Size(64, 17);
            this.checkBoxDetails.TabIndex = 10;
            this.checkBoxDetails.Text = "Детали";
            this.checkBoxDetails.UseVisualStyleBackColor = true;
            // 
            // checkBoxStandartItems
            // 
            this.checkBoxStandartItems.AutoSize = true;
            this.checkBoxStandartItems.Checked = true;
            this.checkBoxStandartItems.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxStandartItems.Location = new System.Drawing.Point(342, 23);
            this.checkBoxStandartItems.Name = "checkBoxStandartItems";
            this.checkBoxStandartItems.Size = new System.Drawing.Size(138, 17);
            this.checkBoxStandartItems.TabIndex = 9;
            this.checkBoxStandartItems.Text = "Стандартные изделия";
            this.checkBoxStandartItems.UseVisualStyleBackColor = true;
            // 
            // checkBoxOtherItems
            // 
            this.checkBoxOtherItems.AutoSize = true;
            this.checkBoxOtherItems.Checked = true;
            this.checkBoxOtherItems.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxOtherItems.Location = new System.Drawing.Point(40, 23);
            this.checkBoxOtherItems.Name = "checkBoxOtherItems";
            this.checkBoxOtherItems.Size = new System.Drawing.Size(108, 17);
            this.checkBoxOtherItems.TabIndex = 8;
            this.checkBoxOtherItems.Text = "Прочие изделия";
            this.checkBoxOtherItems.UseVisualStyleBackColor = true;
            // 
            // textBoxSpecificationOrder
            // 
            this.textBoxSpecificationOrder.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxSpecificationOrder.Location = new System.Drawing.Point(139, 59);
            this.textBoxSpecificationOrder.Name = "textBoxSpecificationOrder";
            this.textBoxSpecificationOrder.Size = new System.Drawing.Size(372, 20);
            this.textBoxSpecificationOrder.TabIndex = 12;
            // 
            // textBoxOrderNumber
            // 
            this.textBoxOrderNumber.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxOrderNumber.Location = new System.Drawing.Point(139, 28);
            this.textBoxOrderNumber.Name = "textBoxOrderNumber";
            this.textBoxOrderNumber.Size = new System.Drawing.Size(372, 20);
            this.textBoxOrderNumber.TabIndex = 13;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 13);
            this.label1.TabIndex = 14;
            this.label1.Text = "Номер заказа";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 62);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(113, 13);
            this.label3.TabIndex = 15;
            this.label3.Text = "Номер наряд-заказа";
            // 
            // checkBoxIsResultManyFiles
            // 
            this.checkBoxIsResultManyFiles.AutoSize = true;
            this.checkBoxIsResultManyFiles.Location = new System.Drawing.Point(6, 204);
            this.checkBoxIsResultManyFiles.Name = "checkBoxIsResultManyFiles";
            this.checkBoxIsResultManyFiles.Size = new System.Drawing.Size(237, 17);
            this.checkBoxIsResultManyFiles.TabIndex = 21;
            this.checkBoxIsResultManyFiles.Text = "Выводить результат в отдельные файлы ";
            this.checkBoxIsResultManyFiles.UseVisualStyleBackColor = true;
            // 
            // groupBoxOptions
            // 
            this.groupBoxOptions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxOptions.Controls.Add(this.checkBoxIsFirstLevelHierarchy);
            this.groupBoxOptions.Controls.Add(this.checkBoxIsResultManyFiles);
            this.groupBoxOptions.Controls.Add(this.label3);
            this.groupBoxOptions.Controls.Add(this.label1);
            this.groupBoxOptions.Controls.Add(this.textBoxOrderNumber);
            this.groupBoxOptions.Controls.Add(this.textBoxSpecificationOrder);
            this.groupBoxOptions.Controls.Add(this.groupBox1);
            this.groupBoxOptions.Controls.Add(this.groupBoxTypes);
            this.groupBoxOptions.Location = new System.Drawing.Point(24, 126);
            this.groupBoxOptions.Name = "groupBoxOptions";
            this.groupBoxOptions.Size = new System.Drawing.Size(536, 237);
            this.groupBoxOptions.TabIndex = 17;
            this.groupBoxOptions.TabStop = false;
            this.groupBoxOptions.Text = "Настройки отчета";
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.checkBox1);
            this.groupBox1.Controls.Add(this.checkBox2);
            this.groupBox1.Controls.Add(this.checkBox3);
            this.groupBox1.Location = new System.Drawing.Point(6, 92);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(512, 69);
            this.groupBox1.TabIndex = 11;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Типы объектов";
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Checked = true;
            this.checkBox1.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox1.Location = new System.Drawing.Point(211, 31);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(64, 17);
            this.checkBox1.TabIndex = 10;
            this.checkBox1.Text = "Детали";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.Checked = true;
            this.checkBox2.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox2.Location = new System.Drawing.Point(342, 31);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(138, 17);
            this.checkBox2.TabIndex = 9;
            this.checkBox2.Text = "Стандартные изделия";
            this.checkBox2.UseVisualStyleBackColor = true;
            // 
            // checkBox3
            // 
            this.checkBox3.AutoSize = true;
            this.checkBox3.Checked = true;
            this.checkBox3.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox3.Location = new System.Drawing.Point(40, 31);
            this.checkBox3.Name = "checkBox3";
            this.checkBox3.Size = new System.Drawing.Size(108, 17);
            this.checkBox3.TabIndex = 8;
            this.checkBox3.Text = "Прочие изделия";
            this.checkBox3.UseVisualStyleBackColor = true;
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // groupBoxReportObjects
            // 
            this.groupBoxReportObjects.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxReportObjects.Controls.Add(this.radioButtonObjectsByFile);
            this.groupBoxReportObjects.Controls.Add(this.radioButtonSelectedObject);
            this.groupBoxReportObjects.Controls.Add(this.buttonLoadFile);
            this.groupBoxReportObjects.Controls.Add(this.textBoxFileName);
            this.groupBoxReportObjects.Location = new System.Drawing.Point(24, 17);
            this.groupBoxReportObjects.Name = "groupBoxReportObjects";
            this.groupBoxReportObjects.Size = new System.Drawing.Size(536, 89);
            this.groupBoxReportObjects.TabIndex = 18;
            this.groupBoxReportObjects.TabStop = false;
            this.groupBoxReportObjects.Text = "Объекты для отчета";
            // 
            // radioButtonObjectsByFile
            // 
            this.radioButtonObjectsByFile.AutoSize = true;
            this.radioButtonObjectsByFile.Location = new System.Drawing.Point(18, 51);
            this.radioButtonObjectsByFile.Name = "radioButtonObjectsByFile";
            this.radioButtonObjectsByFile.Size = new System.Drawing.Size(121, 17);
            this.radioButtonObjectsByFile.TabIndex = 17;
            this.radioButtonObjectsByFile.Text = "Объекты из файла";
            this.radioButtonObjectsByFile.UseVisualStyleBackColor = true;
            this.radioButtonObjectsByFile.CheckedChanged += new System.EventHandler(this.radioButtonObjectsByFile_CheckedChanged);
            // 
            // radioButtonSelectedObject
            // 
            this.radioButtonSelectedObject.AutoSize = true;
            this.radioButtonSelectedObject.Checked = true;
            this.radioButtonSelectedObject.Location = new System.Drawing.Point(18, 24);
            this.radioButtonSelectedObject.Name = "radioButtonSelectedObject";
            this.radioButtonSelectedObject.Size = new System.Drawing.Size(135, 17);
            this.radioButtonSelectedObject.TabIndex = 16;
            this.radioButtonSelectedObject.TabStop = true;
            this.radioButtonSelectedObject.Text = "Выбранный объект ...";
            this.radioButtonSelectedObject.UseVisualStyleBackColor = true;
            this.radioButtonSelectedObject.CheckedChanged += new System.EventHandler(this.radioButtonSelectedObject_CheckedChanged);
            // 
            // checkBoxIsFirstLevelHierarchy
            // 
            this.checkBoxIsFirstLevelHierarchy.AutoSize = true;
            this.checkBoxIsFirstLevelHierarchy.Location = new System.Drawing.Point(6, 181);
            this.checkBoxIsFirstLevelHierarchy.Name = "checkBoxIsFirstLevelHierarchy";
            this.checkBoxIsFirstLevelHierarchy.Size = new System.Drawing.Size(249, 17);
            this.checkBoxIsFirstLevelHierarchy.TabIndex = 22;
            this.checkBoxIsFirstLevelHierarchy.Text = "Выводить только первый уровень иерархии";
            this.checkBoxIsFirstLevelHierarchy.UseVisualStyleBackColor = true;
            // 
            // FormSupplyDistribution
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(580, 404);
            this.Controls.Add(this.groupBoxReportObjects);
            this.Controls.Add(this.groupBoxOptions);
            this.Controls.Add(this.buttonMakeReport);
            this.MinimumSize = new System.Drawing.Size(596, 423);
            this.Name = "FormSupplyDistribution";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Настройка отчета Позаказные карточки для наряд-заказа";
            this.Load += new System.EventHandler(this.FormSupplyDistribution_Load);
            this.groupBoxTypes.ResumeLayout(false);
            this.groupBoxTypes.PerformLayout();
            this.groupBoxOptions.ResumeLayout(false);
            this.groupBoxOptions.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBoxReportObjects.ResumeLayout(false);
            this.groupBoxReportObjects.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonLoadFile;
        private System.Windows.Forms.TextBox textBoxFileName;
        private System.Windows.Forms.Button buttonMakeReport;
        private System.Windows.Forms.GroupBox groupBoxTypes;
        private System.Windows.Forms.CheckBox checkBoxDetails;
        private System.Windows.Forms.CheckBox checkBoxStandartItems;
        private System.Windows.Forms.CheckBox checkBoxOtherItems;
        private System.Windows.Forms.TextBox textBoxSpecificationOrder;
        private System.Windows.Forms.TextBox textBoxOrderNumber;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox checkBoxIsResultManyFiles;
        private System.Windows.Forms.GroupBox groupBoxOptions;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.GroupBox groupBoxReportObjects;
        private System.Windows.Forms.RadioButton radioButtonObjectsByFile;
        private System.Windows.Forms.RadioButton radioButtonSelectedObject;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.CheckBox checkBox2;
        private System.Windows.Forms.CheckBox checkBox3;
        private System.Windows.Forms.CheckBox checkBoxIsFirstLevelHierarchy;
    }
}