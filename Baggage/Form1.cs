using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing.Text;
using System.Windows.Forms;

namespace Baggage
{
    public partial class Form1 : Form
    {
        // Строка подключения к Access
        const string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Иван\Универ\3 семестр\ТРПО\Baggage.accdb;Persist Security Info=False;";
        OleDbDataAdapter adapter;
        DataSet dataSet;
        OleDbConnection connection;
        public Form1()
        {
            InitializeComponent();
            dataSet = new DataSet();
            connection = new OleDbConnection(connectionString);
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        private void LoadData()
        {
            string query = "SELECT * FROM Багаж";

            try
            {
                connection.Open();

                adapter = new OleDbDataAdapter(query, connection);

                // Создаем команды для адаптера
                OleDbCommandBuilder commandBuilder = new OleDbCommandBuilder(adapter);
                adapter.InsertCommand = commandBuilder.GetInsertCommand();
                adapter.UpdateCommand = commandBuilder.GetUpdateCommand();
                adapter.DeleteCommand = commandBuilder.GetDeleteCommand();

                dataSet.Clear(); // Очищаем DataSet перед заполнением
                adapter.Fill(dataSet, "Багаж");

                dataGridView1.DataSource = dataSet.Tables["Багаж"];
                initializeGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                connection.Close();
            }
        }

        private void initializeGrid()
        {
            dataGridView1.Columns["ID"].Visible = false;
            dataGridView1.Columns["Номер_ячейки"].HeaderText = "Номер ячейки";
            dataGridView1.Columns["Шифр_багажа"].HeaderText = "Шифр багажа";
            dataGridView1.Columns["Количество_вещей"].HeaderText = "Количество вещей";
            dataGridView1.Columns["Вес_багажа"].HeaderText = "Вес багажа";
        }
        private void ButtonDelete_Click(object sender, EventArgs e)
        {

            // Проверяем, выбрана ли строка
            if (dataGridView1.SelectedRows.Count > 0)
            {
                // Получаем ID выбранной строки
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ID"].Value);

                string query = "DELETE FROM Багаж WHERE ID = @Id";

                try
                {
                    using (OleDbConnection connection = new OleDbConnection(connectionString))
                    {
                        connection.Open();

                        using (OleDbCommand command = new OleDbCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@Id", id);
                            command.ExecuteNonQuery();

                            MessageBox.Show("Запись успешно удалена.", "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }

                    // Обновляем таблицу после удаления
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите запись для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void DataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            { 
                if (dataSet.HasChanges()) // Проверяем, есть ли изменения
                {
                    adapter.Update(dataSet, "Багаж"); // Сохраняем изменения
                    dataSet.Tables["Багаж"].AcceptChanges(); // Подтверждаем изменения в DataSet
                    MessageBox.Show("Изменения успешно сохранены.", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally 
            { 
                connection.Close();
            }
        }

        private void ButtonCalculateAverageWeight_Click(object sender, EventArgs e)
        {
            try
            {
                var table = dataSet.Tables["Багаж"];
                double totalWeight = 0;
                double totalItems = 0;

                foreach (DataRow row in table.Rows)
                {
                    totalWeight += Convert.ToDouble(row["Вес_багажа"]);
                    totalItems += Convert.ToInt32(row["Количество_вещей"]);
                }

                if (totalItems > 0)
                {
                    double averageWeight = totalWeight / totalItems;
                    MessageBox.Show($"Общий средний вес одной вещи: {averageWeight:F2} кг", "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Нет данных для расчета.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonFilterByWeight_Click(object sender, EventArgs e)
        {
            try
            {
                double maxWeightDiff = Convert.ToDouble(textBoxMaxWeightDiff.Text);
                var table = dataSet.Tables["Багаж"];
                double totalWeight = 0;
                double totalItemCount = 0;

                // Расчет общего веса и общего количества вещей
                foreach (DataRow row in table.Rows)
                {
                    totalWeight += Convert.ToDouble(row["Вес_багажа"]);
                    totalItemCount += Convert.ToInt32(row["Количество_вещей"]);
                }

                // Средний вес по всем строкам
                double averageWeight = totalWeight / totalItemCount;

                // Фильтрация строк по разнице с средним весом
                var filteredRows = dataSet.Tables["Багаж"].AsEnumerable()
                    .Where(row =>
                    {
                        double avgItemWeight = Convert.ToDouble(row["Вес_багажа"]) / Convert.ToInt32(row["Количество_вещей"]);
                        return Math.Abs(avgItemWeight - averageWeight) <= maxWeightDiff;
                    }).ToList(); // Преобразуем в список для дальнейшей работы

                // Если есть отфильтрованные строки, отобразим их, иначе оставим таблицу без изменений
                DataTable filteredTable = filteredRows.Any() ? filteredRows.CopyToDataTable() : table.Copy();
                dataGridView1.DataSource = filteredTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: неверный ввод", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonCountOwners_Click(object sender, EventArgs e)
        {
            try
            {
                int threshold = Convert.ToInt32(textBoxItemCountThreshold.Text);
                var table = dataSet.Tables["Багаж"];
                int ownerCount = 0;

                foreach (DataRow row in table.Rows)
                {
                    int itemCount = Convert.ToInt32(row["Количество_вещей"]);
                    if (itemCount > threshold)
                    {
                        ownerCount++;
                    }
                }

                MessageBox.Show($"Число владельцев багажа с количеством вещей больше {threshold}: {ownerCount}", "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
} 


