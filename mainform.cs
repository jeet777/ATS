using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using Google.Apis.Sheets.v4;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Diagnostics;
using System.Linq;
using System.Text;
//using System.Threading;
//using System.Threading.Tasks;
using System.Windows.Forms;
using ScottPlot;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Threading.Tasks;
using System.Threading;
using System.Diagnostics.Eventing.Reader;
//using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace STPL_ATS
{

    public partial class Form1 : Form
    {
        bool testStart = false;
        bool testAbort = false;
        int testTimeCounter = 0;
        int testStepCounter = 0;
        int testStage = 0;

        private CancellationTokenSource cts;

        public class MyFGs
        {
            public string Name { get; set; }   // what will be displayed
            public int Id { get; set; }        // some value
            public string row1 { get; set; }   // another value
            public string row2 { get; set; }   // another value
            public string row3 { get; set; }   // another value
            public string row4 { get; set; }   // another value
            public string row5 { get; set; }   // another value
            public string row6 { get; set; }   // another value
            public string row7 { get; set; }   // another value
            public string row8 { get; set; }   // another value
            public string row9 { get; set; }   // another value

        }
        public Form1()
        {
            InitializeComponent();
            LoadPlot();
            load_FGs();
        }

        public void LoadPlot()
        {
            //double[] x = Generate.Consecutive(500);
            //double[] y = x.Select(v => Math.Sin(v / 40)).ToArray();

            // Build V (0..60 step 0.1) and I (piecewise)
            List<double> volts = new List<double>();
            List<double> amps = new List<double>(); 

            for (double v = 15; v <= 60.0; v += 0.1)
            {
                double i;

                if (v < 20.0)
                    i = 0.0;                       // 0–20 V -> 0 A
                else if (v < 40.0)
                    i = 6.0;                       // 20–40 V -> 6 A
                else if (v < 50.0)
                    i = 20.0;                      // 40–50 V -> 20 A
                else
                    i = 2.0 * (60.0 - v);          // 50–60 V -> linear 20 A to 0 A

                volts.Add(v);
                amps.Add(i);
            }
            var plt = formsPlot1.Plot;

            // --- Backgrounds ---
            plt.FigureBackground.Color = Colors.Black;
            plt.DataBackground.Color = Colors.Black;

            // --- Grid: yellow + dotted ---
            plt.Grid.IsVisible = true;
            plt.Grid.MajorLineColor = new ScottPlot.Color(200, 200, 0); // soft yellow
            plt.Grid.MajorLineWidth = 1;
            plt.Grid.MajorLinePattern = LinePattern.Dotted;

            // --- Axes (ticks, labels, border) in yellow ---
            plt.Axes.Color(Colors.Red);
            // Optional: fixed view / margins
            // plt.Axes.AutoScaleMargins(0, 0);
            // plt.Axes.SetLimits(xMin: 0, xMax: 2000, yMin: -1.2, yMax: 1.2);
            plt.Axes.Bottom.Label.Text = "Voltage (V)";
            plt.Axes.Left.Label.Text = "Current (A)";
            plt.Axes.SetLimits(15, 60, -1, 22);

            // --- Trace: lime green, non-antialiased (scope look) ---

            //var trace = plt.Add.Scatter(x, y);
            var trace = plt.Add.Scatter(volts.ToArray(), amps.ToArray());
            trace.LineStyle.Color = new ScottPlot.Color(0, 255, 0);
            trace.LineStyle.Width = 1;
            trace.LineStyle.AntiAlias = false;   // <<< key line for oscilloscope crisp lines
            trace.MarkerStyle.IsVisible = false;


            formsPlot1.Refresh();

        }
        private async void button1_Click(object sender, EventArgs e)
        {
            if (button1.Text == "Stop")
            {
                cts?.Cancel();
                button1.Text = "Start Test";
            }
            else {

                lstLog.Items.Clear();
                button1.Text = "Stop";

                cts = new CancellationTokenSource();
                var token = cts.Token;

                // Progress handler auto-marshals to UI thread
                var progress = new Progress<TestProgress>(update =>
                {
                    lblStatus.Text = update.Message;
                    lstLog.Items.Add($"{DateTime.Now:HH:mm:ss} - {update.Message}");
                    lstLog.TopIndex = lstLog.Items.Count - 1;
                });

                // Create the separate Test Class
                var tester = new Tester(progress, comboBox1.Text, tbSlno.Text);

                try
                {
                    await Task.Run(() => tester.Run(token), token);
                }
                catch (OperationCanceledException)
                {
                    lstLog.Items.Add("Test cancelled.");
                    lblStatus.Text = "Cancelled";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            } 
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void tbSlno_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            testTimeCounter++;
            if (testStart == false) return;
            if (testAbort) // follow test abort procedure ..
            {
                return;
            }
            
            if(testStepCounter == 1)
            {
                switch (testStage)
                {
                    case 0: //set mode of operation, set voltage/current or resistance of DC load
                            //set o/p voltage of DC power supply
                        testStage++;
                        break;

                    case 1: //wait for instruments ready 
                    case 2: //wait for instruments ready 
                            //wait for DUT o/p
                    case 3: //measure th o/p 
                         
                        break;
                }
            }
            return;
        }

        private async void button1_Click_1(object sender, EventArgs e)
        {
            
            var spreadsheetId = "1_3cDxcSHSdVIVKhtAydKvc1Ku2OMwuUPl9R0HttSmkY"; // Stpl_data/Salcomp-opertions 
            var range = "Sheet2!A1:B10";

            var data = await GSheet.ReadSheetAsync(spreadsheetId, range);
            /*    
            textBox3.Clear();
            foreach (var row in data)
            {
                textBox3.AppendText(string.Join(" | ", row) + Environment.NewLine);
            }*/
         }

        private async void buttonWrite_Click(object sender, EventArgs e)
        {

                string inputText = "Test String";

                if (string.IsNullOrWhiteSpace(inputText))
                {
                    MessageBox.Show("Please enter some text.");
                    return;
                }

                var spreadsheetId = "1_3cDxcSHSdVIVKhtAydKvc1Ku2OMwuUPl9R0HttSmkY";
                var cell = "Sheet2!A1";

                var row = new List<object> { inputText, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") };

                try
                {
                    await GSheet.AppendRowAsync(spreadsheetId, cell, row);
                    MessageBox.Show("Row written to Google Sheet!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
        }
        private async void load_MOID()
        {
            var spreadsheetId = "1c8AtGsWnx8nz1D-Y1D47_zEg0C7G9pCX5BGlmXf-AY8";
            var range = "Sheet1!C1:C100";

            var data = await GSheet.ReadSheetAsync(spreadsheetId, range);

            var result = new List<string>();

            if (data != null && data.Count > 0)
            {
                foreach (var row in data)
                {
                    if (row.Count > 0 && row[0] != null && row[0].ToString() != "")
                    {
                        result.Add(row[0].ToString());
                    }
                }
            }
            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(result.ToArray());
        }
        private async void load_FGs()
        {
            var spreadsheetId = "1bywiNQlosxR1cpeZ9O28hFcodmwpxwpZjRFCVdELo38";
            var range = "Sheet1!A1:K500";
            var data = await GSheet.ReadSheetAsync(spreadsheetId, range);

            comboBox1.Text = "";
            comboBox1.Items.Clear();
            comboBox1.DisplayMember = "Name";   // what user sees
            comboBox1.ValueMember = "Id";       // main value

            int idx = 0;            
            //var result = new List<string>();
                
            if (data != null && data.Count > 0)
            {
                foreach (var row in data)
                {
                    Console.WriteLine("console " + row[0].ToString() + " - " + row.Count.ToString());

                    if ((row.Count > 8) && (row[1].ToString() != null) && (row[1].ToString() != "") && (row[5].ToString() == comboBox3.Text))                        
                    {
                        comboBox1.Items.Add(new MyFGs{ Name = row[1].ToString(), Id = idx++, row2 = row[2].ToString(), row3 = row[3].ToString(), row4 = row[4].ToString(), row5 = row[5].ToString(), row6 = row[6].ToString(), row7 = row[7].ToString(), row8 = row[8].ToString(), row9 = row[9].ToString() });
                        // result.Add(row[1].ToString());
                    }
                }
            }            
            //comboBox1.Items.AddRange(result.ToArray());           
            
            if (comboBox1.Items.Count > 0)
            {
                comboBox1.SelectedIndex = 0;
            }            
        }


        private void button4_Click(object sender, EventArgs e)
        {
            //load_MOID();
            load_FGs();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void textBox13_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            load_FGs();
        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.Items.Count > 0)
            {
                dynamic myFgs = comboBox1.SelectedItem;
                tbModel.Text = myFgs.row2;
                tbCustomer.Text = myFgs.row8;
                tbFw.Text = myFgs.row9;
                tbDes.Text = myFgs.row6 + "/r/n" + myFgs.row6;
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var items = new List<TestItem>
            {
                new TestItem { SNo = 1, TestName = "Start Voltage Test", Expected = "40V ±2V", Measured = "41V", Result = "PASS" },
                new TestItem { SNo = 2, TestName = "Minimum Charging Voltage Test", Expected = "44V ± 1V", Measured = "44V", Result = "PASS" },
                new TestItem { SNo = 2, TestName = "Maximum Charging Voltage Test", Expected = "54V ± 1V", Measured = "54V", Result = "PASS" },
                new TestItem { SNo = 2, TestName = "Maximum Charging Current @ Nominal Voltage", Expected = "20A ± 1A", Measured = "16A", Result = "FAIL" },
            };

            var doc = new TestReport(items);
            var output = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "ats_table_report.pdf");
            doc.GeneratePdf(output);
            Process.Start(new ProcessStartInfo(output) { UseShellExecute = true });
            
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            IT8906 psu = new IT8906();
            if (psu.OpenSession())
            {
                lstLog.Items.Add(psu.query("*IDN?"));
                psu.CloseSession();
            }
        }

        private void lstLog_SelectedIndexChanged(object sender, EventArgs e)
        {


        }

        private void button5_Click(object sender, EventArgs e)
        {
            var f = new TestDataListForm();
            f.ShowDialog();
        }
    }
}
