using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("Number of jobs");
            comboBox1.Items.Add("Time");
            comboBox1.SelectedIndex = 0;
            dataGridView1.Columns[0].Width = 120;
            dataGridView1.Columns[1].Width = 120;
            dataGridView2.Columns[0].Width = 120;
            dataGridView2.Columns[1].Width = 120;
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void button2_Click(object sender, EventArgs e){ }

        private List<Distribution> thinkTimes = new List<Distribution>();
        private List<Distribution> serviceTimes = new List<Distribution>();
        private Queue<Job> jobsQueue;

        private void button1_Click(object sender, EventArgs e)
        {
            thinkTimes.Clear();
            serviceTimes.Clear();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[0].Value != null && row.Cells[1].Value != null)
                {
                    if (int.TryParse(row.Cells[0].Value.ToString(), out int value) &&
                        decimal.TryParse(row.Cells[1].Value.ToString(), out decimal probability))
                    {
                        thinkTimes.Add(new Distribution(value, probability));
                    }
                }
            }

            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                if (row.Cells[0].Value != null && row.Cells[1].Value != null)
                {
                    if (int.TryParse(row.Cells[0].Value.ToString(), out int value) &&
                        decimal.TryParse(row.Cells[1].Value.ToString(), out decimal probability))
                    {
                        serviceTimes.Add(new Distribution(value, probability));
                    }
                }
            }

            Distribution.CalculateRanges(thinkTimes);
            Distribution.CalculateRanges(serviceTimes);

            int quantum = int.Parse(textBox1.Text);
            int numberOfJobs = int.Parse(textBox2.Text);

            SystemSimulation simulation = new SystemSimulation(thinkTimes, serviceTimes);
            simulation.GenerateJobs(numberOfJobs);
            simulation.RunRoundRobin(quantum);
            simulation.FillGrid(dataGridView3);

            jobsQueue = simulation.JobsQueue;

            MessageBox.Show($"{jobsQueue.Count} jobs generated and processed with quantum = {quantum}");

            if (jobsQueue != null && jobsQueue.Count > 0)
            {
                double avgResponse = simulation.AverageResponseTime;
                double utilization = simulation.Utilization;
                double avgWait = simulation.AveragWaitingTime;

                MessageBox.Show($"Average Response Time: {avgResponse:F2}");
                MessageBox.Show($"Average Waiting Time: {avgWait:F2}");
                MessageBox.Show($"Utilization: {utilization*100:F2}%");
                MessageBox.Show("TASK 4 SUCCESS, GREAT JOB THANK YOU SENIORS 2026");
            }
            else
            {
                MessageBox.Show("No jobs available to calculate statistics.");
            }
        }
    }
}
