using AtsData.Models;
using AtsData;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STPL_ATS
{
    public partial class TestDataListForm : Form
    {
        private AtsRepository _repo;
        private DataGridView _grid;
        private TextBox _txtSerialFilter;
        private Button _btnSearch;
        private Button _btnClear;
        private Button _btnExport;
        private BindingSource _bsRuns;
        private ListBox _lstMeasurements;
        private Label _lblDetails;

        // constructor
        public TestDataListForm()
        {
            Text = "ATS Test Data";
            Width = 1100;
            Height = 700;
            StartPosition = FormStartPosition.CenterScreen;
            InitializeComponent();
            _repo = new AtsRepository();
            InitialiseMore();
        }

        private void InitialiseMore()
        {
            // top panel for filters
            var panelTop = new Panel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(8) };
            

            var lblSerial = new Label { Text = "Serial Number:", AutoSize = true, Left = 8, Top = 14 };
            panelTop.Controls.Add(lblSerial);

            _txtSerialFilter = new TextBox { Left = 110, Top = 10, Width = 220 };
            panelTop.Controls.Add(_txtSerialFilter);

            _btnSearch = new Button { Text = "Search", Left = 340, Top = 8, Width = 80 };
            _btnSearch.Click += BtnSearch_Click;
            panelTop.Controls.Add(_btnSearch);

            _btnClear = new Button { Text = "Clear", Left = 430, Top = 8, Width = 80 };
            _btnClear.Click += BtnClear_Click;
            panelTop.Controls.Add(_btnClear);

            _btnExport = new Button { Text = "Export CSV", Left = 520, Top = 8, Width = 100 };
            _btnExport.Click += BtnExport_Click;
            panelTop.Controls.Add(_btnExport);

            // Split container for grid and details
            var split = new SplitContainer { Dock = DockStyle.Fill,  Orientation = Orientation.Vertical, Padding = new Padding(100) , SplitterDistance = 100 };
            

            // DataGridView
            _grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoGenerateColumns = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };

            // grid columns
            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "Run ID", DataPropertyName = "Id", Width = 60 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Serial", HeaderText = "SerialNumber", DataPropertyName = "SerialNumber", Width = 140 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Plan", HeaderText = "Test Plan", DataPropertyName = "PlanName", Width = 200 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "TestCaseExId", HeaderText = "TestCase", DataPropertyName = "TestCaseExId", Width = 140 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "StartTime", HeaderText = "Start Time", DataPropertyName = "StartTime", Width = 150 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Result", HeaderText = "Result", DataPropertyName = "Result", Width = 80 });

            _grid.CellDoubleClick += Grid_CellDoubleClick;
            _grid.SelectionChanged += Grid_SelectionChanged;

            _bsRuns = new BindingSource();
            _grid.DataSource = _bsRuns;

            split.Panel1.Controls.Add(_grid);


            // lower panel: left measurements list, right details
            var leftPanel = new Panel { Dock = DockStyle.Top, Width = 450, Padding = new Padding(8) };
            

            var lblMeas = new Label { Text = "Measurements for selected run:", Dock = DockStyle.Top, Height = 18 };
            _lstMeasurements = new ListBox { Dock = DockStyle.Fill };

            leftPanel.Controls.Add(_lstMeasurements);
            leftPanel.Controls.Add(lblMeas);


            var rightPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8) };
            split.Panel2.Controls.Add(rightPanel);
            split.Panel2.Controls.Add(leftPanel);

            _lblDetails = new Label { Text = "Run details:", Dock = DockStyle.Top, Height = 18 };
            var txtDetails = new TextBox { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical };
            rightPanel.Controls.Add(txtDetails);
            rightPanel.Controls.Add(_lblDetails);

            // expose details textbox later
            _detailsTextBox = txtDetails;           
            
            Controls.Add(split);
            Controls.Add(panelTop);

            // load initial data
            LoadRuns();
        }

        private TextBox _detailsTextBox;

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            LoadRuns(_txtSerialFilter.Text.Trim());
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            _txtSerialFilter.Text = "";
            LoadRuns();
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            ExportToCsv();
        }

        private void Grid_SelectionChanged(object sender, EventArgs e)
        {
            var row = _bsRuns.Current as RunGridRow;
            if (row == null)
            {
                _lstMeasurements.Items.Clear();
                _detailsTextBox.Text = "";
                return;
            }

            // load measurements for this run (we already included them in the query)
            var run = row.Run;
            _lstMeasurements.Items.Clear();
            foreach (var m in run.Measurements)
            {
                _lstMeasurements.Items.Add($"{m.MetricName} = {m.Value} {m.Unit} (tol {m.ToleranceLower}-{m.ToleranceUpper}) at {m.Timestamp}");
            }

            // details
            var sb = new StringBuilder();
            sb.AppendLine($"Run ID: {run.Id}");
            sb.AppendLine($"Plan: {run.TestCase?.TestPlan?.Name} ");
            sb.AppendLine($"Case: {run.TestCase?.Name} ");
            sb.AppendLine($"Start: {run.StartTime}");
            sb.AppendLine($"End: {run.EndTime}");
            sb.AppendLine($"Result: {run.Result}");
            sb.AppendLine($"Operator: {run.Operator}");
            sb.AppendLine($"Firmware: {run.FirmwareVersion}");
            sb.AppendLine($"SerialNumber: {run.SerialNumber}");
            if (!string.IsNullOrWhiteSpace(run.Notes)) sb.AppendLine();
            sb.AppendLine("Notes:");
            sb.AppendLine(run.Notes ?? "");

            _detailsTextBox.Text = sb.ToString();
        }

        private void Grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // open details (already shown below) or add more actions
            var row = _bsRuns.Current as RunGridRow;
            if (row != null)
            {
                MessageBox.Show($"Run {row.Run.Id}\nResult: {row.Run.Result}\nMeasurements: {row.Run.Measurements.Count}", "Run info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        /// <summary>
        /// Loads runs optionally filtered by serial number.
        /// </summary>
        private void LoadRuns(string serialFilter = null)
        {
            try
            {
                var runs = _repo.GetTestRuns(serialFilter, 500); // limit to 500
                var rows = runs.Select(r => new RunGridRow
                {
                    Run = r,
                    Id = r.Id,                    
                    StartTime = r.StartTime,
                    Result = r.Result,
                    PlanName = r.TestCase?.TestPlan?.Name ?? "",
                    CaseName = r.TestCase?.Name ?? "",
                    SerialNumber = r.SerialNumber ?? "",
                    MeasurementsSummary = BuildMeasurementSummary(r),
                    TestCaseExId = r.TestCase.ExternalCaseId
                }).ToList();

                _bsRuns.DataSource = rows;
                //if (rows.Count > 0) _grid.Rows[0].Selected = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading runs: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string BuildMeasurementSummary(TestRun run)
        {
            if (run?.Measurements == null || run.Measurements.Count == 0) return "";
            // show first 3 metrics with values
            var first = run.Measurements.Take(3).Select(m => $"{m.MetricName}:{m.Value}");
            var summary = string.Join(", ", first);
            if (run.Measurements.Count > 3) summary += $" (+{run.Measurements.Count - 3} more)";
            return summary;
        }

        private void ExportToCsv()
        {
            try
            {
                if (_bsRuns.Count == 0)
                {
                    MessageBox.Show("No runs to export.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (var sfd = new SaveFileDialog { Filter = "CSV files|*.csv", FileName = "test_runs_export.csv" })
                {
                    if (sfd.ShowDialog() != DialogResult.OK) return;
                    var path = sfd.FileName;
                    using (var sw = new StreamWriter(path, false, Encoding.UTF8))
                    {
                        // header
                        sw.WriteLine("RunId,StartTime,EndTime,Result,Plan,Case,SerialNumber,Operator,Firmware,MeasurementCount,Measurements");

                        foreach (RunGridRow row in _bsRuns.List)
                        {
                            var r = row.Run;
                            var meas = string.Join(" | ", r.Measurements.Select(m => $"{m.MetricName}:{m.Value}"));
                            // escape quotes and commas
                            Func<string, string> safe = s => (s ?? "").Replace("\"", "\"\"");

                            sw.WriteLine(
                                $"\"{r.Id}\",\"{r.StartTime}\",\"{r.EndTime}\",\"{safe(r.Result)}\"," +
                                $"\"{safe(r.TestCase?.TestPlan?.Name)}\",\"{safe(r.TestCase?.Name)}\"," +
                                $"\"{safe(r.SerialNumber)}\",\"{safe(r.Operator)}\",\"{safe(r.FirmwareVersion)}\"," +
                                $"\"{r.Measurements.Count}\",\"{safe(meas)}\""
                            );
                        }
                    }
                }

                MessageBox.Show("Export completed.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Export failed: " + ex.Message, "Export", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // helper wrapper to bind full TestRun + computed fields
        private class RunGridRow
        {
            public TestRun Run { get; set; }
            public int Id { get; set; }
            public DateTime StartTime { get; set; }
            public string Result { get; set; }
            public string PlanName { get; set; }
            public string CaseName { get; set; }
            public string SerialNumber { get; set; }
            public string MeasurementsSummary { get; set; }
            public string TestCaseExId { get; set; }
        }

        private void TestDataListForm_Load(object sender, EventArgs e)
        {
        }
    }
}
