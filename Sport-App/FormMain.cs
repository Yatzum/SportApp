using Sport_App.Models;
using Sport_App.Models.Activity;
using System.ComponentModel;
using System.Diagnostics.Tracing;
using System.Text.Json;
using System.Windows.Forms;
using System.ComponentModel;

namespace Sport_App
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        string GetActivityType(int id)
        {
            if (id == 3) return "Бег";
            if (id == 12) return "Ходьба";
            if (id == 34) return "Бадминтон";
            else return "0";
        }

        private void открытьФайлToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                var fileName = openFileDialog1.FileName;

                try
                {
                    var content = File.ReadAllText(fileName);

                    var data = JsonSerializer.Deserialize<ActivityModel>(content);

                    if (data == null || data.DeviceLog == null)
                    {
                        MessageBox.Show("Пустой файл");
                        //Не продолжать
                    }

                    var header = data.DeviceLog.Header;

                    listBox1.Items.Clear();

                    listBox1.Items.Add($"Имя файла {Path.GetFileName(fileName)}");
                    listBox1.Items.Add($"Вид тренировки {GetActivityType(header.ActivityType)}");
                    listBox1.Items.Add($"Время тренировки {header.DateTime.ToString("dd.MM.yyyy HH.mm.ss")}");
                    listBox1.Items.Add($"Дистанция {header.Distance}");

                    dataGridView1.DataSource = data.DeviceLog.Windows.Select(x => new WindowData
                    {
                        DateTime = x.TimeISO8601.ToString("dd.MM.yyyy HH.mm.ss"),
                        Duration = x.Window.Duration,
                        Distance = x.Window.Distance
                    }).OrderBy(x => x.Duration).ToList();


                }

                catch (Exception ex)
                {
                    MessageBox.Show($"Некорректный файл ({ex.Message})");
                }

                var i = 0;
            }
        }
    }
}
