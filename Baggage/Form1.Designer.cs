using System.Data;
using System.Data.OleDb;

namespace Baggage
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
            panelTop = new Panel();
            buttonDelete = new Button();
            buttonCalculateAverageWeight = new Button();
            labelMaxWeightDiff = new Label();
            textBoxMaxWeightDiff = new TextBox();
            buttonFilterByWeight = new Button();
            labelItemCountThreshold = new Label();
            textBoxItemCountThreshold = new TextBox();
            buttonCountOwners = new Button();
            labelMinWeight = new Label();
            textBoxMinWeight = new TextBox();
            buttonCreateTable = new Button();
            buttonDeleteMaxWeight = new Button();
            buttonShowAll = new Button();
            labelSearch = new Label();
            panelBottom = new Panel();
            dataGridView1 = new DataGridView();
            panelTop.SuspendLayout();
            panelBottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.BackColor = SystemColors.ControlLight;
            panelTop.Controls.Add(buttonDelete);
            panelTop.Controls.Add(buttonCalculateAverageWeight);
            panelTop.Controls.Add(labelMaxWeightDiff);
            panelTop.Controls.Add(textBoxMaxWeightDiff);
            panelTop.Controls.Add(buttonFilterByWeight);
            panelTop.Controls.Add(labelItemCountThreshold);
            panelTop.Controls.Add(textBoxItemCountThreshold);
            panelTop.Controls.Add(buttonCountOwners);
            panelTop.Controls.Add(labelMinWeight);
            panelTop.Controls.Add(textBoxMinWeight);
            panelTop.Controls.Add(buttonCreateTable);
            panelTop.Controls.Add(buttonDeleteMaxWeight);
            panelTop.Controls.Add(buttonShowAll);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(811, 150);
            panelTop.TabIndex = 1;
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(12, 102);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(90, 30);
            buttonDelete.TabIndex = 4;
            buttonDelete.Text = "Удалить";
            buttonDelete.Click += ButtonDelete_Click;
            // 
            // buttonCalculateAverageWeight
            // 
            buttonCalculateAverageWeight.Location = new Point(344, 102);
            buttonCalculateAverageWeight.Name = "buttonCalculateAverageWeight";
            buttonCalculateAverageWeight.Size = new Size(148, 30);
            buttonCalculateAverageWeight.TabIndex = 5;
            buttonCalculateAverageWeight.Text = "Средний вес вещи";
            buttonCalculateAverageWeight.Click += ButtonCalculateAverageWeight_Click;
            // 
            // labelMaxWeightDiff
            // 
            labelMaxWeightDiff.Location = new Point(408, 24);
            labelMaxWeightDiff.Name = "labelMaxWeightDiff";
            labelMaxWeightDiff.Size = new Size(146, 23);
            labelMaxWeightDiff.TabIndex = 6;
            labelMaxWeightDiff.Text = "Макс. отклонение:";
            // 
            // textBoxMaxWeightDiff
            // 
            textBoxMaxWeightDiff.Location = new Point(560, 22);
            textBoxMaxWeightDiff.Name = "textBoxMaxWeightDiff";
            textBoxMaxWeightDiff.PlaceholderText = "Введите X";
            textBoxMaxWeightDiff.Size = new Size(85, 27);
            textBoxMaxWeightDiff.TabIndex = 7;
            // 
            // buttonFilterByWeight
            // 
            buttonFilterByWeight.Location = new Point(651, 22);
            buttonFilterByWeight.Name = "buttonFilterByWeight";
            buttonFilterByWeight.Size = new Size(150, 30);
            buttonFilterByWeight.TabIndex = 6;
            buttonFilterByWeight.Text = "Фильтр по весу";
            buttonFilterByWeight.Click += ButtonFilterByWeight_Click;
            // 
            // labelItemCountThreshold
            // 
            labelItemCountThreshold.Location = new Point(12, 15);
            labelItemCountThreshold.Name = "labelItemCountThreshold";
            labelItemCountThreshold.Size = new Size(105, 23);
            labelItemCountThreshold.TabIndex = 8;
            labelItemCountThreshold.Text = "Порог вещей:";
            // 
            // textBoxItemCountThreshold
            // 
            textBoxItemCountThreshold.Location = new Point(138, 18);
            textBoxItemCountThreshold.Name = "textBoxItemCountThreshold";
            textBoxItemCountThreshold.PlaceholderText = "Введите порог";
            textBoxItemCountThreshold.Size = new Size(105, 27);
            textBoxItemCountThreshold.TabIndex = 9;
            // 
            // buttonCountOwners
            // 
            buttonCountOwners.Location = new Point(249, 19);
            buttonCountOwners.Name = "buttonCountOwners";
            buttonCountOwners.Size = new Size(150, 30);
            buttonCountOwners.TabIndex = 7;
            buttonCountOwners.Text = "Подсчитать владельцев";
            buttonCountOwners.Click += ButtonCountOwners_Click;
            // 
            // labelMinWeight
            // 
            labelMinWeight.Location = new Point(12, 52);
            labelMinWeight.Name = "labelMinWeight";
            labelMinWeight.Size = new Size(120, 43);
            labelMinWeight.TabIndex = 10;
            labelMinWeight.Text = "Минимальный вес:";
            // 
            // textBoxMinWeight
            // 
            textBoxMinWeight.Location = new Point(138, 56);
            textBoxMinWeight.Name = "textBoxMinWeight";
            textBoxMinWeight.PlaceholderText = "Введите вес";
            textBoxMinWeight.Size = new Size(105, 27);
            textBoxMinWeight.TabIndex = 11;
            // 
            // buttonCreateTable
            // 
            buttonCreateTable.Location = new Point(249, 56);
            buttonCreateTable.Name = "buttonCreateTable";
            buttonCreateTable.Size = new Size(150, 30);
            buttonCreateTable.TabIndex = 12;
            buttonCreateTable.Text = "Создать таблицу";
            buttonCreateTable.Click += ButtonCreateTable_Click;
            // 
            // buttonDeleteMaxWeight
            // 
            buttonDeleteMaxWeight.Location = new Point(108, 102);
            buttonDeleteMaxWeight.Name = "buttonDeleteMaxWeight";
            buttonDeleteMaxWeight.Size = new Size(230, 30);
            buttonDeleteMaxWeight.TabIndex = 13;
            buttonDeleteMaxWeight.Text = "Удалить максимальный вес";
            buttonDeleteMaxWeight.Click += ButtonDeleteMaxWeight_Click;
            // 
            // buttonShowAll
            // 
            buttonShowAll.Location = new Point(498, 102);
            buttonShowAll.Name = "buttonShowAll";
            buttonShowAll.Size = new Size(175, 30);
            buttonShowAll.TabIndex = 8;
            buttonShowAll.Text = "Показать все записи";
            buttonShowAll.Click += ButtonShowAll_Click;
            // 
            // labelSearch
            // 
            labelSearch.Location = new Point(0, 0);
            labelSearch.Name = "labelSearch";
            labelSearch.Size = new Size(100, 23);
            labelSearch.TabIndex = 0;
            // 
            // panelBottom
            // 
            panelBottom.Controls.Add(dataGridView1);
            panelBottom.Dock = DockStyle.Fill;
            panelBottom.Location = new Point(0, 150);
            panelBottom.Name = "panelBottom";
            panelBottom.Size = new Size(811, 300);
            panelBottom.TabIndex = 0;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(811, 300);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellEndEdit += DataGridView1_CellEndEdit;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(811, 450);
            Controls.Add(panelBottom);
            Controls.Add(panelTop);
            Name = "Form1";
            Text = "Багаж";
            Load += Form1_Load;
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelBottom.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        private void ButtonDeleteMaxWeight_Click(object sender, EventArgs e)
        {
            try
            {
                var table = dataSet.Tables["Багаж"];
                DataRow rowWithMaxWeight = table.AsEnumerable()
                    .OrderByDescending(row => Convert.ToDouble(row["Вес_багажа"]))
                    .FirstOrDefault();

                if (rowWithMaxWeight != null)
                {
                    // Удаление строки с максимальным весом из базы данных
                    int id = Convert.ToInt32(rowWithMaxWeight["ID"]);
                    string query = "DELETE FROM Багаж WHERE ID = @Id";

                    using (OleDbConnection connection = new OleDbConnection(connectionString))
                    {
                        connection.Open();
                        using (OleDbCommand command = new OleDbCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@Id", id);
                            command.ExecuteNonQuery();
                            MessageBox.Show("Запись с максимальным весом успешно удалена.", "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }

                    // Обновляем данные
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Не найдено данных для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonCreateTable_Click(object sender, EventArgs e)
        {
            try
            {
                double minWeight = Convert.ToDouble(textBoxMinWeight.Text);
                var table = dataSet.Tables["Багаж"];

                // Фильтрация багажа по минимальному весу
                var filteredRows = dataSet.Tables["Багаж"].AsEnumerable()
                    .Where(row => Convert.ToDouble(row["Вес_багажа"]) > minWeight)
                    .ToList();

                // Создаем новую таблицу с отфильтрованными данными
                DataTable filteredTable = filteredRows.Any() ? filteredRows.CopyToDataTable() : table.Copy();
                dataGridView1.DataSource = filteredTable;

                MessageBox.Show("Таблица создана успешно.", "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonShowAll_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        #endregion
        TextBox textBoxMinWeight;
        private Panel panelTop;
        private Panel panelBottom;
        private DataGridView dataGridView1;
        private Button buttonDelete;
        private TextBox textBoxSearch;
        private Label labelSearch;
        private Button buttonCalculateAverageWeight;
        private TextBox textBoxMaxWeightDiff;
        private Label labelMaxWeightDiff;
        private Button buttonFilterByWeight;
        private TextBox textBoxItemCountThreshold;
        private Label labelItemCountThreshold;
        private Button buttonCountOwners;
        private Label labelMinWeight;
        private Button buttonCreateTable;
        private Button buttonDeleteMaxWeight;
        private Button buttonShowAll;
    }
}
