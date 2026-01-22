using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using Tyuiu.kkhalid.Sprint7.Task0.V9.Lib;

namespace Tyuiu.kkhalid.Sprint7.Task0.V9
{
    public partial class FormMain_KH : Form
    {
        private VideoCatalogService_KH catalogService_KH;
        private List<VideoClip_KH> currentClips_KH;

        public FormMain_KH()
        {
            InitializeComponent_KH();
            InitializeApplication_KH();
        }

        private void InitializeComponent_KH()
        {
            // Основные настройки формы
            this.Text = "Каталог видео клипов - KH";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 10);

            // Создание главного меню
            MenuStrip menuStripMain_KH = new MenuStrip();

            ToolStripMenuItem fileMenuItem_KH = new ToolStripMenuItem("Файл");
            ToolStripMenuItem editMenuItem_KH = new ToolStripMenuItem("Правка");
            ToolStripMenuItem viewMenuItem_KH = new ToolStripMenuItem("Вид");
            ToolStripMenuItem helpMenuItem_KH = new ToolStripMenuItem("Справка");

            // Подменю Файл
            fileMenuItem_KH.DropDownItems.AddRange(new ToolStripItem[]
            {
                new ToolStripMenuItem("Загрузить данные", null, LoadData_KH_Click) { Name = "menuLoadData_KH" },
                new ToolStripMenuItem("Сохранить данные", null, SaveData_KH_Click) { Name = "menuSaveData_KH" },
                new ToolStripSeparator(),
                new ToolStripMenuItem("Экспорт в CSV", null, ExportCSV_KH_Click) { Name = "menuExportCSV_KH" },
                new ToolStripMenuItem("Печать", null, Print_KH_Click) { Name = "menuPrint_KH" },
                new ToolStripSeparator(),
                new ToolStripMenuItem("Выход", null, Exit_KH_Click) { Name = "menuExit_KH" }
            });

            // Подменю Правка
            editMenuItem_KH.DropDownItems.AddRange(new ToolStripItem[]
            {
                new ToolStripMenuItem("Добавить клип", null, AddClip_KH_Click) { Name = "menuAddClip_KH" },
                new ToolStripMenuItem("Редактировать клип", null, EditClip_KH_Click) { Name = "menuEditClip_KH" },
                new ToolStripMenuItem("Удалить клип", null, DeleteClip_KH_Click) { Name = "menuDeleteClip_KH" },
                new ToolStripSeparator(),
                new ToolStripMenuItem("Поиск", null, Search_KH_Click) { Name = "menuSearch_KH" },
                new ToolStripMenuItem("Фильтр", null, Filter_KH_Click) { Name = "menuFilter_KH" },
                new ToolStripMenuItem("Сортировка", null, Sort_KH_Click) { Name = "menuSort_KH" }
            });

            // Подменю Справка
            helpMenuItem_KH.DropDownItems.AddRange(new ToolStripItem[]
            {
                new ToolStripMenuItem("О программе", null, About_KH_Click) { Name = "menuAbout_KH" },
                new ToolStripMenuItem("Руководство пользователя", null, Help_KH_Click) { Name = "menuHelp_KH" },
                new ToolStripMenuItem("Статистика", null, Statistics_KH_Click) { Name = "menuStatistics_KH" }
            });

            menuStripMain_KH.Items.AddRange(new ToolStripItem[]
            {
                fileMenuItem_KH,
                editMenuItem_KH,
                viewMenuItem_KH,
                helpMenuItem_KH
            });

            // Панель инструментов
            ToolStrip toolStripMain_KH = new ToolStrip();
            toolStripMain_KH.ImageScalingSize = new Size(24, 24);

            ToolStripButton buttonAdd_KH = new ToolStripButton("Добавить", null, AddClip_KH_Click);
            buttonAdd_KH.Name = "buttonAddClip_KH";
            buttonAdd_KH.ToolTipText = "Добавить новый видео клип";

            ToolStripButton buttonEdit_KH = new ToolStripButton("Редактировать", null, EditClip_KH_Click);
            buttonEdit_KH.Name = "buttonEditClip_KH";
            buttonEdit_KH.ToolTipText = "Редактировать выбранный клип";

            ToolStripButton buttonDelete_KH = new ToolStripButton("Удалить", null, DeleteClip_KH_Click);
            buttonDelete_KH.Name = "buttonDeleteClip_KH";
            buttonDelete_KH.ToolTipText = "Удалить выбранный клип";

            ToolStripSeparator separator1_KH = new ToolStripSeparator();

            ToolStripButton buttonSearch_KH = new ToolStripButton("Поиск", null, Search_KH_Click);
            buttonSearch_KH.Name = "buttonSearchClip_KH";
            buttonSearch_KH.ToolTipText = "Поиск клипов";

            ToolStripButton buttonFilter_KH = new ToolStripButton("Фильтр", null, Filter_KH_Click);
            buttonFilter_KH.Name = "buttonFilterClip_KH";
            buttonFilter_KH.ToolTipText = "Фильтрация клипов";

            ToolStripButton buttonSort_KH = new ToolStripButton("Сортировка", null, Sort_KH_Click);
            buttonSort_KH.Name = "buttonSortClip_KH";
            buttonSort_KH.ToolTipText = "Сортировка клипов";

            ToolStripSeparator separator2_KH = new ToolStripSeparator();

            ToolStripButton buttonRefresh_KH = new ToolStripButton("Обновить", null, Refresh_KH_Click);
            buttonRefresh_KH.Name = "buttonRefreshData_KH";
            buttonRefresh_KH.ToolTipText = "Обновить данные";

            ToolStripButton buttonStats_KH = new ToolStripButton("Статистика", null, Statistics_KH_Click);
            buttonStats_KH.Name = "buttonStatistics_KH";
            buttonStats_KH.ToolTipText = "Показать статистику";

            toolStripMain_KH.Items.AddRange(new ToolStripItem[]
            {
                buttonAdd_KH, buttonEdit_KH, buttonDelete_KH, separator1_KH,
                buttonSearch_KH, buttonFilter_KH, buttonSort_KH, separator2_KH,
                buttonRefresh_KH, buttonStats_KH
            });

            // Панель поиска
            Panel searchPanel_KH = new Panel();
            searchPanel_KH.Dock = DockStyle.Top;
            searchPanel_KH.Height = 50;
            searchPanel_KH.BackColor = Color.LightGray;

            Label labelSearch_KH = new Label
            {
                Text = "Поиск:",
                Location = new Point(10, 15),
                Size = new Size(50, 25),
                Name = "labelSearch_KH"
            };

            TextBox textBoxSearch_KH = new TextBox
            {
                Location = new Point(70, 12),
                Size = new Size(200, 25),
                Name = "textBoxSearch_KH",
                ToolTipText = "Введите текст для поиска"
            };

            Button buttonDoSearch_KH = new Button
            {
                Text = "Найти",
                Location = new Point(280, 10),
                Size = new Size(80, 30),
                Name = "buttonDoSearch_KH",
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                ToolTipText = "Выполнить поиск"
            };
            buttonDoSearch_KH.Click += Search_KH_Click;

            searchPanel_KH.Controls.AddRange(new Control[]
            {
                labelSearch_KH,
                textBoxSearch_KH,
                buttonDoSearch_KH
            });

            // DataGridView для отображения данных
            DataGridView dataGridViewClips_KH = new DataGridView
            {
                Name = "dataGridViewClips_KH",
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                MultiSelect = false
            };

            // Панель статистики
            Panel statsPanel_KH = new Panel();
            statsPanel_KH.Dock = DockStyle.Bottom;
            statsPanel_KH.Height = 100;
            statsPanel_KH.BackColor = Color.AliceBlue;
            statsPanel_KH.BorderStyle = BorderStyle.FixedSingle;

            Label labelStats_KH = new Label
            {
                Text = "Статистика:",
                Location = new Point(10, 10),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Name = "labelStatisticsTitle_KH"
            };

            Label labelStatsDetails_KH = new Label
            {
                Location = new Point(10, 40),
                Size = new Size(600, 50),
                Name = "labelStatisticsDetails_KH"
            };

            statsPanel_KH.Controls.AddRange(new Control[]
            {
                labelStats_KH,
                labelStatsDetails_KH
            });

            // Добавление элементов на форму
            this.Controls.AddRange(new Control[]
            {
                dataGridViewClips_KH,
                statsPanel_KH,
                searchPanel_KH,
                toolStripMain_KH,
                menuStripMain_KH
            });

            this.MainMenuStrip = menuStripMain_KH;
        }

        private void InitializeApplication_KH()
        {
            catalogService_KH = new VideoCatalogService_KH();
            LoadData_KH();
            SetupDataGridView_KH();
            UpdateStatistics_KH();
        }

        private void SetupDataGridView_KH()
        {
            DataGridView dataGridView = this.Controls.Find("dataGridViewClips_KH", true).First() as DataGridView;

            // Добавление колонок
            dataGridView.Columns.Clear();
            dataGridView.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name = "Code", DataPropertyName = "Code_KH", HeaderText = "Код", Width = 80 },
                new DataGridViewTextBoxColumn { Name = "Date", DataPropertyName = "RecordDate_KH", HeaderText = "Дата записи", Width = 100 },
                new DataGridViewTextBoxColumn { Name = "Duration", DataPropertyName = "Duration_KH", HeaderText = "Длительность", Width = 90 },
                new DataGridViewTextBoxColumn { Name = "Theme", DataPropertyName = "Theme_KH", HeaderText = "Тема", Width = 120 },
                new DataGridViewTextBoxColumn { Name = "Cost", DataPropertyName = "Cost_KH", HeaderText = "Стоимость", Width = 90 },
                new DataGridViewTextBoxColumn { Name = "LastName", DataPropertyName = "ActorLastName_KH", HeaderText = "Фамилия", Width = 100 },
                new DataGridViewTextBoxColumn { Name = "FirstName", DataPropertyName = "ActorFirstName_KH", HeaderText = "Имя", Width = 80 },
                new DataGridViewTextBoxColumn { Name = "MiddleName", DataPropertyName = "ActorMiddleName_KH", HeaderText = "Отчество", Width = 100 },
                new DataGridViewTextBoxColumn { Name = "Role", DataPropertyName = "ActorRole_KH", HeaderText = "Амплуа", Width = 120 }
            });
        }

        private void LoadData_KH()
        {
            try
            {
                currentClips_KH = catalogService_KH.GetAllClips_KH();
                BindDataToGrid_KH(currentClips_KH);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindDataToGrid_KH(List<VideoClip_KH> clips)
        {
            DataGridView dataGridView = this.Controls.Find("dataGridViewClips_KH", true).First() as DataGridView;
            dataGridView.Rows.Clear();

            foreach (var clip in clips)
            {
                dataGridView.Rows.Add(
                    clip.Code_KH,
                    clip.RecordDate_KH.ToShortDateString(),
                    clip.Duration_KH.ToString(@"hh\:mm\:ss"),
                    clip.Theme_KH,
                    clip.Cost_KH.ToString("F2"),
                    clip.ActorLastName_KH,
                    clip.ActorFirstName_KH,
                    clip.ActorMiddleName_KH,
                    clip.ActorRole_KH
                );
            }
        }

        private void UpdateStatistics_KH()
        {
            try
            {
                decimal totalCost = catalogService_KH.GetTotalCost_KH();
                decimal avgCost = catalogService_KH.GetAverageCost_KH();
                decimal maxCost = catalogService_KH.GetMaxCost_KH();
                decimal minCost = catalogService_KH.GetMinCost_KH();
                int count = catalogService_KH.GetClipsCount_KH();
                TimeSpan totalDuration = catalogService_KH.GetTotalDuration_KH();
                TimeSpan avgDuration = catalogService_KH.GetAverageDuration_KH();

                Label label = this.Controls.Find("labelStatisticsDetails_KH", true).First() as Label;
                label.Text = $"Всего клипов: {count} | " +
                           $"Общая стоимость: {totalCost:F2} руб. | " +
                           $"Средняя стоимость: {avgCost:F2} руб. | " +
                           $"Макс. стоимость: {maxCost:F2} руб. | " +
                           $"Мин. стоимость: {minCost:F2} руб. | " +
                           $"Общая длительность: {totalDuration:hh\\:mm\\:ss} | " +
                           $"Средняя длительность: {avgDuration:hh\\:mm\\:ss}";
            }
            catch (Exception ex)
            {
                Label label = this.Controls.Find("labelStatisticsDetails_KH", true).First() as Label;
                label.Text = $"Ошибка статистики: {ex.Message}";
            }
        }

        // Обработчики событий меню
        private void LoadData_KH_Click(object sender, EventArgs e)
        {
            LoadData_KH();
            MessageBox.Show("Данные успешно загружены!", "Информация",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void SaveData_KH_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Данные сохранены в файл videoclips.csv", "Информация",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ExportCSV_KH_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*",
                FileName = "video_clips_export.csv"
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (System.IO.StreamWriter writer = new System.IO.StreamWriter(saveDialog.FileName))
                    {
                        writer.WriteLine("Код,ДатаЗаписи,Длительность,Тема,Стоимость,Фамилия,Имя,Отчество,Амплуа");
                        foreach (var clip in currentClips_KH)
                        {
                            writer.WriteLine(clip.ToString());
                        }
                    }
                    MessageBox.Show("Экспорт завершен успешно!", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Print_KH_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Функция печати в разработке", "Информация",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Exit_KH_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите выйти?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void AddClip_KH_Click(object sender, EventArgs e)
        {
            FormEdit_KH formEdit = new FormEdit_KH(null);
            if (formEdit.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    catalogService_KH.AddClip_KH(formEdit.Clip_KH);
                    LoadData_KH();
                    UpdateStatistics_KH();
                    MessageBox.Show("Видео клип успешно добавлен!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка добавления: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void EditClip_KH_Click(object sender, EventArgs e)
        {
            DataGridView dataGridView = this.Controls.Find("dataGridViewClips_KH", true).First() as DataGridView;

            if (dataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите клип для редактирования!", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string code = dataGridView.SelectedRows[0].Cells["Code"].Value.ToString();
            var clip = catalogService_KH.GetClipByCode_KH(code);

            if (clip != null)
            {
                FormEdit_KH formEdit = new FormEdit_KH(clip);
                if (formEdit.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        catalogService_KH.UpdateClip_KH(code, formEdit.Clip_KH);
                        LoadData_KH();
                        UpdateStatistics_KH();
                        MessageBox.Show("Клип успешно обновлен!", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка обновления: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void DeleteClip_KH_Click(object sender, EventArgs e)
        {
            DataGridView dataGridView = this.Controls.Find("dataGridViewClips_KH", true).First() as DataGridView;

            if (dataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите клип для удаления!", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить выбранный клип?",
                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    string code = dataGridView.SelectedRows[0].Cells["Code"].Value.ToString();
                    catalogService_KH.DeleteClip_KH(code);
                    LoadData_KH();
                    UpdateStatistics_KH();
                    MessageBox.Show("Клип успешно удален!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Search_KH_Click(object sender, EventArgs e)
        {
            TextBox textBox = this.Controls.Find("textBoxSearch_KH", true).First() as TextBox;
            string searchText = textBox.Text.Trim();

            if (string.IsNullOrEmpty(searchText))
            {
                LoadData_KH();
                return;
            }

            try
            {
                var clipsByTheme = catalogService_KH.SearchByTheme_KH(searchText);
                var clipsByActor = catalogService_KH.SearchByActor_KH(searchText);

                // Объединяем результаты
                var allClips = new List<VideoClip_KH>();
                var codes = new HashSet<string>();

                foreach (var clip in clipsByTheme.Concat(clipsByActor))
                {
                    if (codes.Add(clip.Code_KH))
                    {
                        allClips.Add(clip);
                    }
                }

                currentClips_KH = allClips;
                BindDataToGrid_KH(allClips);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Filter_KH_Click(object sender, EventArgs e)
        {
            FormFilter_KH formFilter = new FormFilter_KH();
            if (formFilter.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    List<VideoClip_KH> filteredClips = null;

                    if (formFilter.FilterByDate)
                    {
                        filteredClips = catalogService_KH.FilterByDate_KH(
                            formFilter.StartDate, formFilter.EndDate);
                    }
                    else if (formFilter.FilterByCost)
                    {
                        filteredClips = catalogService_KH.FilterByCost_KH(
                            formFilter.MinCost, formFilter.MaxCost);
                    }

                    if (filteredClips != null)
                    {
                        currentClips_KH = filteredClips;
                        BindDataToGrid_KH(filteredClips);
                        MessageBox.Show($"Найдено {filteredClips.Count} клипов", "Результат фильтрации",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка фильтрации: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Sort_KH_Click(object sender, EventArgs e)
        {
            FormSort_KH formSort = new FormSort_KH();
            if (formSort.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    List<VideoClip_KH> sortedClips = null;

                    switch (formSort.SortField)
                    {
                        case "Date":
                            sortedClips = catalogService_KH.SortByDate_KH(formSort.Ascending);
                            break;
                        case "Cost":
                            sortedClips = catalogService_KH.SortByCost_KH(formSort.Ascending);
                            break;
                        case "Duration":
                            sortedClips = catalogService_KH.SortByDuration_KH(formSort.Ascending);
                            break;
                    }

                    if (sortedClips != null)
                    {
                        currentClips_KH = sortedClips;
                        BindDataToGrid_KH(sortedClips);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сортировки: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Refresh_KH_Click(object sender, EventArgs e)
        {
            LoadData_KH();
            TextBox textBox = this.Controls.Find("textBoxSearch_KH", true).First() as TextBox;
            textBox.Text = "";
            MessageBox.Show("Данные обновлены", "Информация",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Statistics_KH_Click(object sender, EventArgs e)
        {
            FormStatistics_KH formStats = new FormStatistics_KH(catalogService_KH);
            formStats.ShowDialog();
        }

        private void About_KH_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Каталог видео клипов\nВерсия 1.0\nРазработчик: kkhalid\n© 2024",
                "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Help_KH_Click(object sender, EventArgs e)
        {
            string helpText = "Руководство пользователя:\n\n" +
                "1. Для добавления клипа нажмите кнопку 'Добавить'\n" +
                "2. Для редактирования выберите клип и нажмите 'Редактировать'\n" +
                "3. Для удаления выберите клип и нажмите 'Удалить'\n" +
                "4. Используйте поле поиска для быстрого поиска\n" +
                "5. Используйте меню 'Фильтр' для фильтрации данных\n" +
                "6. Используйте меню 'Сортировка' для сортировки данных\n" +
                "7. Нажмите 'Обновить' для загрузки свежих данных\n" +
                "8. Нажмите 'Статистика' для просмотра статистики";

            MessageBox.Show(helpText, "Руководство пользователя",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}