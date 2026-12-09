namespace EmployeeApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.groupAdd = new System.Windows.Forms.GroupBox();
            this.lblType = new System.Windows.Forms.Label();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblParam1 = new System.Windows.Forms.Label();
            this.numParam1 = new System.Windows.Forms.NumericUpDown();
            this.lblParam2 = new System.Windows.Forms.Label();
            this.numParam2 = new System.Windows.Forms.NumericUpDown();
            this.lblParam3 = new System.Windows.Forms.Label();
            this.numParam3 = new System.Windows.Forms.NumericUpDown();
            this.btnAdd = new System.Windows.Forms.Button();
            this.lblList = new System.Windows.Forms.Label();
            this.lblFilter = new System.Windows.Forms.Label();
            this.cmbFilter = new System.Windows.Forms.ComboBox();
            this.listEmployees = new System.Windows.Forms.ListView();
            this.colName = new System.Windows.Forms.ColumnHeader();
            this.colType = new System.Windows.Forms.ColumnHeader();
            this.colDetails = new System.Windows.Forms.ColumnHeader();
            this.colSalary = new System.Windows.Forms.ColumnHeader();
            this.btnRemove = new System.Windows.Forms.Button();
            this.btnSort = new System.Windows.Forms.Button();
            this.groupStats = new System.Windows.Forms.GroupBox();
            this.lblCount = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblAverage = new System.Windows.Forms.Label();
            this.lblHighest = new System.Windows.Forms.Label();
            this.groupAdd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numParam1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numParam2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numParam3)).BeginInit();
            this.groupStats.SuspendLayout();
            this.SuspendLayout();
            //
            // groupAdd
            //
            this.groupAdd.Controls.Add(this.lblType);
            this.groupAdd.Controls.Add(this.cmbType);
            this.groupAdd.Controls.Add(this.lblName);
            this.groupAdd.Controls.Add(this.txtName);
            this.groupAdd.Controls.Add(this.lblParam1);
            this.groupAdd.Controls.Add(this.numParam1);
            this.groupAdd.Controls.Add(this.lblParam2);
            this.groupAdd.Controls.Add(this.numParam2);
            this.groupAdd.Controls.Add(this.lblParam3);
            this.groupAdd.Controls.Add(this.numParam3);
            this.groupAdd.Controls.Add(this.btnAdd);
            this.groupAdd.Location = new System.Drawing.Point(12, 12);
            this.groupAdd.Name = "groupAdd";
            this.groupAdd.Size = new System.Drawing.Size(290, 270);
            this.groupAdd.TabIndex = 0;
            this.groupAdd.TabStop = false;
            this.groupAdd.Text = "Новий працівник";
            //
            // lblType
            //
            this.lblType.AutoSize = true;
            this.lblType.Location = new System.Drawing.Point(12, 31);
            this.lblType.Name = "lblType";
            this.lblType.Text = "Форма оплати:";
            //
            // cmbType
            //
            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.Location = new System.Drawing.Point(125, 28);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(150, 21);
            this.cmbType.TabIndex = 1;
            this.cmbType.SelectedIndexChanged += new System.EventHandler(this.cmbType_SelectedIndexChanged);
            //
            // lblName
            //
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(12, 66);
            this.lblName.Name = "lblName";
            this.lblName.Text = "ПІБ:";
            //
            // txtName
            //
            this.txtName.Location = new System.Drawing.Point(125, 63);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(150, 20);
            this.txtName.TabIndex = 2;
            //
            // lblParam1
            //
            this.lblParam1.AutoSize = true;
            this.lblParam1.Location = new System.Drawing.Point(12, 101);
            this.lblParam1.Name = "lblParam1";
            this.lblParam1.Text = "Оклад, грн:";
            //
            // numParam1
            //
            this.numParam1.DecimalPlaces = 2;
            this.numParam1.Location = new System.Drawing.Point(125, 98);
            this.numParam1.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            this.numParam1.Name = "numParam1";
            this.numParam1.Size = new System.Drawing.Size(150, 20);
            this.numParam1.TabIndex = 3;
            //
            // lblParam2
            //
            this.lblParam2.AutoSize = true;
            this.lblParam2.Location = new System.Drawing.Point(12, 136);
            this.lblParam2.Name = "lblParam2";
            this.lblParam2.Text = "Годин за місяць:";
            //
            // numParam2
            //
            this.numParam2.DecimalPlaces = 2;
            this.numParam2.Location = new System.Drawing.Point(125, 133);
            this.numParam2.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            this.numParam2.Name = "numParam2";
            this.numParam2.Size = new System.Drawing.Size(150, 20);
            this.numParam2.TabIndex = 4;
            //
            // lblParam3
            //
            this.lblParam3.AutoSize = true;
            this.lblParam3.Location = new System.Drawing.Point(12, 171);
            this.lblParam3.Name = "lblParam3";
            this.lblParam3.Text = "Відсоток, %:";
            //
            // numParam3
            //
            this.numParam3.DecimalPlaces = 2;
            this.numParam3.Location = new System.Drawing.Point(125, 168);
            this.numParam3.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.numParam3.Name = "numParam3";
            this.numParam3.Size = new System.Drawing.Size(150, 20);
            this.numParam3.TabIndex = 5;
            //
            // btnAdd
            //
            this.btnAdd.Location = new System.Drawing.Point(125, 210);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(150, 35);
            this.btnAdd.TabIndex = 6;
            this.btnAdd.Text = "Додати";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            //
            // lblList
            //
            this.lblList.AutoSize = true;
            this.lblList.Location = new System.Drawing.Point(315, 17);
            this.lblList.Name = "lblList";
            this.lblList.Text = "Штат працівників:";
            //
            // lblFilter
            //
            this.lblFilter.AutoSize = true;
            this.lblFilter.Location = new System.Drawing.Point(600, 17);
            this.lblFilter.Name = "lblFilter";
            this.lblFilter.Text = "Фільтр:";
            //
            // cmbFilter
            //
            this.cmbFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilter.Location = new System.Drawing.Point(655, 14);
            this.cmbFilter.Name = "cmbFilter";
            this.cmbFilter.Size = new System.Drawing.Size(140, 21);
            this.cmbFilter.TabIndex = 7;
            this.cmbFilter.SelectedIndexChanged += new System.EventHandler(this.cmbFilter_SelectedIndexChanged);
            //
            // listEmployees
            //
            this.listEmployees.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colName,
            this.colType,
            this.colDetails,
            this.colSalary});
            this.listEmployees.FullRowSelect = true;
            this.listEmployees.GridLines = true;
            this.listEmployees.HideSelection = false;
            this.listEmployees.Location = new System.Drawing.Point(315, 42);
            this.listEmployees.MultiSelect = false;
            this.listEmployees.Name = "listEmployees";
            this.listEmployees.Size = new System.Drawing.Size(480, 330);
            this.listEmployees.TabIndex = 8;
            this.listEmployees.UseCompatibleStateImageBehavior = false;
            this.listEmployees.View = System.Windows.Forms.View.Details;
            //
            // colName
            //
            this.colName.Text = "ПІБ";
            this.colName.Width = 110;
            //
            // colType
            //
            this.colType.Text = "Форма оплати";
            this.colType.Width = 85;
            //
            // colDetails
            //
            this.colDetails.Text = "Параметри";
            this.colDetails.Width = 190;
            //
            // colSalary
            //
            this.colSalary.Text = "Зарплата, грн";
            this.colSalary.Width = 90;
            //
            // btnRemove
            //
            this.btnRemove.Location = new System.Drawing.Point(315, 385);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(235, 35);
            this.btnRemove.TabIndex = 9;
            this.btnRemove.Text = "Видалити вибраного";
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            //
            // btnSort
            //
            this.btnSort.Location = new System.Drawing.Point(560, 385);
            this.btnSort.Name = "btnSort";
            this.btnSort.Size = new System.Drawing.Size(235, 35);
            this.btnSort.TabIndex = 10;
            this.btnSort.Text = "Сортувати за зарплатою";
            this.btnSort.UseVisualStyleBackColor = true;
            this.btnSort.Click += new System.EventHandler(this.btnSort_Click);
            //
            // groupStats
            //
            this.groupStats.Controls.Add(this.lblCount);
            this.groupStats.Controls.Add(this.lblTotal);
            this.groupStats.Controls.Add(this.lblAverage);
            this.groupStats.Controls.Add(this.lblHighest);
            this.groupStats.Location = new System.Drawing.Point(12, 290);
            this.groupStats.Name = "groupStats";
            this.groupStats.Size = new System.Drawing.Size(290, 130);
            this.groupStats.TabIndex = 11;
            this.groupStats.TabStop = false;
            this.groupStats.Text = "Статистика";
            //
            // lblCount
            //
            this.lblCount.AutoSize = true;
            this.lblCount.Location = new System.Drawing.Point(12, 22);
            this.lblCount.Name = "lblCount";
            this.lblCount.Text = "Працівників: 0";
            //
            // lblTotal
            //
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(12, 42);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Text = "Фонд зарплати: 0";
            //
            // lblAverage
            //
            this.lblAverage.AutoSize = true;
            this.lblAverage.Location = new System.Drawing.Point(12, 62);
            this.lblAverage.Name = "lblAverage";
            this.lblAverage.Text = "Середня зарплата: 0";
            //
            // lblHighest
            //
            this.lblHighest.Location = new System.Drawing.Point(12, 82);
            this.lblHighest.Name = "lblHighest";
            this.lblHighest.Size = new System.Drawing.Size(270, 40);
            this.lblHighest.Text = "Найбільша зарплата: —";
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(810, 435);
            this.Controls.Add(this.groupAdd);
            this.Controls.Add(this.lblList);
            this.Controls.Add(this.lblFilter);
            this.Controls.Add(this.cmbFilter);
            this.Controls.Add(this.listEmployees);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnSort);
            this.Controls.Add(this.groupStats);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Працівники та нарахування зарплати";
            this.groupAdd.ResumeLayout(false);
            this.groupAdd.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numParam1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numParam2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numParam3)).EndInit();
            this.groupStats.ResumeLayout(false);
            this.groupStats.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox groupAdd;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblParam1;
        private System.Windows.Forms.NumericUpDown numParam1;
        private System.Windows.Forms.Label lblParam2;
        private System.Windows.Forms.NumericUpDown numParam2;
        private System.Windows.Forms.Label lblParam3;
        private System.Windows.Forms.NumericUpDown numParam3;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Label lblList;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.ComboBox cmbFilter;
        private System.Windows.Forms.ListView listEmployees;
        private System.Windows.Forms.ColumnHeader colName;
        private System.Windows.Forms.ColumnHeader colType;
        private System.Windows.Forms.ColumnHeader colDetails;
        private System.Windows.Forms.ColumnHeader colSalary;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnSort;
        private System.Windows.Forms.GroupBox groupStats;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblAverage;
        private System.Windows.Forms.Label lblHighest;
    }
}
