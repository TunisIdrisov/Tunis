
using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WinFormsApp18
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            button1.Click += button1_Click;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;

            dateTimePicker1.Value = DateTime.Now;
        }

        // Tapşırıq əlavə etmək
        private void button1_Click(object sender, EventArgs e)
        {
            string ad = textBox1.Text.Trim();
            string tesvir = textBox2.Text.Trim();

            // Boş xanaları yoxlamaq
            if (ad == "" || tesvir == "")
            {
                MessageBox.Show(
                    "Zəhmət olmasa tapşırığın adını və təsvirini daxil edin!",
                    "Xəbərdarlıq",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            // Yeni tapşırığı cədvələ əlavə etmək
            dataGridView1.Rows.Add(
                ad,
                tesvir,
                dateTimePicker1.Value.ToString("dd.MM.yyyy HH:mm"),
                false
            );

            // Xanaları təmizləmək
            textBox1.Clear();
            textBox2.Clear();

            // Tarixi yeniləmək
            dateTimePicker1.Value = DateTime.Now;

            MessageBox.Show(
                "Tapşırıq uğurla əlavə edildi!",
                "Məlumat",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // CheckBox sütununa klik etmək
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Başlıq sətrinə klik edilibsə heç nə etmə
            if (e.RowIndex < 0 || e.ColumnIndex != 3)
            {
                return;
            }

            // CheckBox dəyişməsini təsdiqləmək
            dataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit);

            DataGridViewCheckBoxCell checkBox =
                dataGridView1.Rows[e.RowIndex].Cells[3] as DataGridViewCheckBoxCell;

            bool isChecked = Convert.ToBoolean(checkBox.Value);

            // CheckBox işarələnibsə silinmə təsdiqi göstər
            if (isChecked)
            {
                DialogResult result = MessageBox.Show(
                    "Bu tapşırığı silmək istəyirsiniz?",
                    "Silmə təsdiqi",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    // Tapşırığı sil
                    dataGridView1.Rows.RemoveAt(e.RowIndex);
                }
                else
                {
                    // İşarəni geri qaytar
                    checkBox.Value = false;
                }
            }
        }
    }
}
