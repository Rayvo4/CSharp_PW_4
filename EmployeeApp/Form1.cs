using System;
using System.Windows.Forms;
using EmployeeLib;

namespace EmployeeApp
{
    public partial class Form1 : Form
    {
        private const string AllTypes = "Усі";

        // Клас-контейнер з бібліотеки
        private readonly EmployeeRegistry registry = new EmployeeRegistry();

        public Form1()
        {
            InitializeComponent();

            cmbType.Items.AddRange(new object[] { "Оклад", "Погодинна", "Відсоткова" });
            cmbType.SelectedIndex = 0;
            cmbFilter.Items.AddRange(new object[] { AllTypes, "Оклад", "Погодинна", "Відсоткова" });
            cmbFilter.SelectedIndex = 0;

            // Початкові дані для демонстрації
            registry.Add(new SalariedEmployee("Іваненко Олег", 28000));
            registry.Add(new HourlyEmployee("Петренко Марія", 250, 172));
            registry.Add(new CommissionEmployee("Коваль Андрій", 12000, 150000, 10));
            RefreshView();
        }

        // Зміна підписів полів залежно від обраної форми оплати
        private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbType.SelectedIndex)
            {
                case 0:
                    SetParam(lblParam1, numParam1, "Оклад, грн:");
                    SetParam(lblParam2, numParam2, null);
                    SetParam(lblParam3, numParam3, null);
                    break;
                case 1:
                    SetParam(lblParam1, numParam1, "Ставка, грн/год:");
                    SetParam(lblParam2, numParam2, "Годин за місяць:");
                    SetParam(lblParam3, numParam3, null);
                    break;
                case 2:
                    SetParam(lblParam1, numParam1, "Ставка, грн:");
                    SetParam(lblParam2, numParam2, "Продажі, грн:");
                    SetParam(lblParam3, numParam3, "Відсоток, %:");
                    break;
            }
        }

        private static void SetParam(Label label, NumericUpDown field, string caption)
        {
            bool visible = caption != null;
            label.Visible = visible;
            field.Visible = visible;
            if (visible)
                label.Text = caption;
        }

        // Додавання працівника
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                Employee employee;
                switch (cmbType.SelectedIndex)
                {
                    case 0:
                        employee = new SalariedEmployee(txtName.Text, numParam1.Value);
                        break;
                    case 1:
                        employee = new HourlyEmployee(txtName.Text, numParam1.Value, numParam2.Value);
                        break;
                    default:
                        employee = new CommissionEmployee(txtName.Text, numParam1.Value, numParam2.Value, numParam3.Value);
                        break;
                }
                registry.Add(employee);
                txtName.Clear();
                RefreshView();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Помилка введення", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Видалення вибраного працівника
        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (listEmployees.SelectedItems.Count == 0)
            {
                MessageBox.Show("Виберіть працівника у списку", "Видалення", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Employee employee = (Employee)listEmployees.SelectedItems[0].Tag;
            registry.Remove(employee);
            RefreshView();
        }

        // Сортування за зарплатою
        private void btnSort_Click(object sender, EventArgs e)
        {
            registry.SortBySalaryDescending();
            RefreshView();
        }

        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshView();
        }

        // Виведення списку працівників та статистики
        private void RefreshView()
        {
            string filter = cmbFilter.SelectedItem as string;
            Employee[] shown = filter == null || filter == AllTypes
                ? registry.GetAll()
                : registry.GetByPaymentType(filter);

            listEmployees.Items.Clear();
            foreach (Employee employee in shown)
            {
                ListViewItem item = new ListViewItem(employee.Name);
                item.SubItems.Add(employee.PaymentType);
                item.SubItems.Add(employee.GetDetails());
                item.SubItems.Add(employee.CalculateSalary().ToString("F2"));
                item.Tag = employee;
                listEmployees.Items.Add(item);
            }

            Employee best = registry.GetHighestPaid();
            lblCount.Text = "Працівників: " + registry.Count;
            lblTotal.Text = "Фонд зарплати: " + registry.GetTotalPayroll().ToString("F2") + " грн";
            lblAverage.Text = "Середня зарплата: " + registry.GetAverageSalary().ToString("F2") + " грн";
            lblHighest.Text = "Найбільша зарплата:\n" + (best == null ? "—" : best.ToString());
        }
    }
}
