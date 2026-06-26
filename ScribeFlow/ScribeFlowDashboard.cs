using System;
using System.Drawing;
using System.Windows.Forms;

namespace ScribeFlow
{
    // =========================================================================
    // PART 1: THE BACKEND (BUSINESS LOGIC)
    // =========================================================================

    public abstract class ProjectDeliverable
    {
        private string _title;
        private decimal _baseRate;

        protected ProjectDeliverable(string title, decimal baseRate)
        {
            if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Deliverable title cannot be empty.");
            if (baseRate <= 0) throw new ArgumentException("Base rate must be greater than zero.");

            _title = title;
            _baseRate = baseRate;
        }

        public string Title => _title;
        protected decimal BaseRate => _baseRate;

        public abstract decimal CalculateInvoice();
        public abstract string GenerateQuoteSummary();
    }

    public class TechnicalReport : ProjectDeliverable
    {
        private decimal _researchHours;
        private decimal _complexityMultiplier;

        public TechnicalReport(string title, decimal hourlyRate, decimal researchHours, decimal complexityMultiplier)
            : base(title, hourlyRate)
        {
            if (researchHours < 0) throw new ArgumentException("Research hours cannot be negative.");
            if (complexityMultiplier < 1.0m) throw new ArgumentException("Complexity multiplier must be at least 1.0.");

            _researchHours = researchHours;
            _complexityMultiplier = complexityMultiplier;
        }

        public override decimal CalculateInvoice() => (BaseRate * _researchHours) * _complexityMultiplier;

        public override string GenerateQuoteSummary()
        {
            return $"--- QUOTE: TECHNICAL REPORT ---\n" +
                   $"Title: '{Title}'\n" +
                   $"Research Hours: {_researchHours} hrs\n" +
                   $"Hourly Rate: {BaseRate:C}/hr\n" +
                   $"Complexity Multiplier: {_complexityMultiplier}x\n" +
                   $"-------------------------------\n" +
                   $"FINAL INVOICE: {CalculateInvoice():C}\n";
        }
    }

    public class SEOBlogPost : ProjectDeliverable
    {
        private int _wordCount;
        private decimal _keywordDensityTarget;

        public SEOBlogPost(string title, decimal perWordRate, int wordCount, decimal keywordDensityTarget)
            : base(title, perWordRate)
        {
            if (wordCount <= 0) throw new ArgumentException("Word count must be greater than zero.");
            if (keywordDensityTarget < 0) throw new ArgumentException("Keyword density cannot be negative.");

            _wordCount = wordCount;
            _keywordDensityTarget = keywordDensityTarget;
        }

        public override decimal CalculateInvoice()
        {
            decimal baseCost = BaseRate * _wordCount;
            decimal seoPremium = _keywordDensityTarget > 2.5m ? baseCost * 0.15m : 0m;
            return baseCost + seoPremium;
        }

        public override string GenerateQuoteSummary()
        {
            decimal total = CalculateInvoice();
            string premiumNote = _keywordDensityTarget > 2.5m ? "\n* Includes 15% High-Density SEO Premium" : "";

            return $"--- QUOTE: SEO BLOG POST ---\n" +
                   $"Title: '{Title}'\n" +
                   $"Word Count: {_wordCount} words\n" +
                   $"Rate per Word: {BaseRate:C}\n" +
                   $"Target Keyword Density: {_keywordDensityTarget}%{premiumNote}\n" +
                   $"-------------------------------\n" +
                   $"FINAL INVOICE: {total:C}\n";
        }
    }

    // =========================================================================
    // PART 2: THE FRONTEND (PROGRAMMATIC UI)
    // =========================================================================

    public class ScribeFlowDashboard : Form
    {
        private ComboBox cmbDeliverableType;
        private TextBox txtTitle;
        private NumericUpDown numMetric1;
        private NumericUpDown numMetric2;
        private Label lblMetric1;
        private Label lblMetric2;
        private Button btnGenerate;
        private RichTextBox rtbOutput;

        // Modern "Primary Blend" Theme Colors
        private Color bgDark = Color.FromArgb(15, 23, 42);         // Deep Navy Blue Background
        private Color cardDark = Color.FromArgb(30, 41, 59);       // Slate Blue-Grey for Panels
        private Color inputDark = Color.FromArgb(51, 65, 85);      // Lighter Slate for Textboxes
        private Color textLight = Color.FromArgb(248, 250, 252);   // Crisp Ice-White Text
        private Color textMuted = Color.FromArgb(148, 163, 184);   // Cool Grey for Subtitles

        // Your Blue, Green, Red Accents
        private Color accentBlue = Color.FromArgb(56, 189, 248);   // Vibrant Sky Blue (Main Buttons)
        private Color moneyGreen = Color.FromArgb(52, 211, 153);   // Emerald Green (Invoice Output)
        private Color dangerRed = Color.FromArgb(248, 113, 113);   // Soft Coral Red (Errors)

        public ScribeFlowDashboard()
        {
            ConfigureForm();
            InitializeControls();
        }

        private void ConfigureForm()
        {
            this.Text = "ScribeFlow Workflow Manager";
            this.Size = new Size(520, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = bgDark;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
        }

        private void InitializeControls()
        {
            Label lblHeader = new Label { Text = "ScribeFlow Studio", Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold), ForeColor = textLight, Location = new Point(25, 20), AutoSize = true };
            this.Controls.Add(lblHeader);

            Label lblSubHeader = new Label { Text = "Freelance Quote & Invoice Generator", Font = new Font("Segoe UI", 10F, FontStyle.Regular), ForeColor = accentBlue, Location = new Point(28, 55), AutoSize = true };
            this.Controls.Add(lblSubHeader);

            Panel pnlInputCard = new Panel { Location = new Point(25, 95), Size = new Size(450, 350), BackColor = cardDark, BorderStyle = BorderStyle.None };
            this.Controls.Add(pnlInputCard);

            Label lblType = CreateLabel("Content Type:", 20, 20);
            cmbDeliverableType = new ComboBox { Location = new Point(20, 45), Width = 410, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = inputDark, ForeColor = textLight, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 11F) };
            cmbDeliverableType.Items.AddRange(new string[] { "Technical Report", "SEO Blog Post" });
            cmbDeliverableType.SelectedIndexChanged += CmbDeliverableType_SelectedIndexChanged;
            pnlInputCard.Controls.Add(lblType);
            pnlInputCard.Controls.Add(cmbDeliverableType);

            Label lblTitle = CreateLabel("Project Title:", 20, 90);
            txtTitle = new TextBox { Location = new Point(20, 115), Width = 410, BackColor = inputDark, ForeColor = textLight, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 11F) };
            pnlInputCard.Controls.Add(lblTitle);
            pnlInputCard.Controls.Add(txtTitle);

            lblMetric1 = CreateLabel("Metric 1:", 20, 160);
            numMetric1 = CreateNumericInput(20, 185);
            pnlInputCard.Controls.Add(lblMetric1);
            pnlInputCard.Controls.Add(numMetric1);

            lblMetric2 = CreateLabel("Metric 2:", 20, 230);
            numMetric2 = CreateNumericInput(20, 255);
            pnlInputCard.Controls.Add(lblMetric2);
            pnlInputCard.Controls.Add(numMetric2);

            btnGenerate = new Button { Text = "GENERATE INVOICE", Location = new Point(20, 305), Width = 410, Height = 45, BackColor = accentBlue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Cursor = Cursors.Hand };
            btnGenerate.FlatAppearance.BorderSize = 0;
            btnGenerate.Click += BtnGenerate_Click;
            pnlInputCard.Controls.Add(btnGenerate);

            Label lblOutput = new Label { Text = "Invoice Summary", Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold), ForeColor = textLight, Location = new Point(25, 470), AutoSize = true };
            this.Controls.Add(lblOutput);

            rtbOutput = new RichTextBox { Location = new Point(25, 500), Width = 450, Height = 180,
                ReadOnly = true, 
                BackColor = cardDark,
                ForeColor = Color.FromArgb(166, 226, 46),
                BorderStyle = BorderStyle.None,
                Font = new Font("Consolas", 11F,
                FontStyle.Regular) };
            this.Controls.Add(rtbOutput);

            cmbDeliverableType.SelectedIndex = 0;
        }

        private Label CreateLabel(string text, int x, int y)
        {
            return new Label { Text = text, Location = new Point(x, y), ForeColor = textMuted, Font = new Font("Segoe UI", 9.5F), AutoSize = true };
        }

        private NumericUpDown CreateNumericInput(int x, int y)
        {
            return new NumericUpDown { Location = new Point(x, y), Width = 410, BackColor = inputDark, ForeColor = textLight, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 11F) };
        }

        private void CmbDeliverableType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDeliverableType.SelectedItem.ToString() == "Technical Report")
            {
                lblMetric1.Text = "Research Hours (Base Rate: $65.00/hr):";
                numMetric1.DecimalPlaces = 1; numMetric1.Minimum = 0.5M; numMetric1.Maximum = 1000M; numMetric1.Value = 10M;

                lblMetric2.Text = "Complexity Multiplier (e.g., 1.5x):";
                numMetric2.DecimalPlaces = 2; numMetric2.Minimum = 1M; numMetric2.Maximum = 5M; numMetric2.Value = 1.0M;
            }
            else
            {
                lblMetric1.Text = "Word Count (Base Rate: $0.15/word):";
                numMetric1.DecimalPlaces = 0; numMetric1.Minimum = 100M; numMetric1.Maximum = 50000M; numMetric1.Value = 1200M;

                lblMetric2.Text = "Target Keyword Density (%):";
                numMetric2.DecimalPlaces = 1; numMetric2.Minimum = 0M; numMetric2.Maximum = 15M; numMetric2.Value = 2.0M;
            }
        }

        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                ProjectDeliverable deliverable;
                string title = txtTitle.Text;

                if (cmbDeliverableType.SelectedItem.ToString() == "Technical Report")
                {
                    deliverable = new TechnicalReport(title, 65.00m, numMetric1.Value, numMetric2.Value);
                }
                else
                {
                    deliverable = new SEOBlogPost(title, 0.15m, (int)numMetric1.Value, numMetric2.Value);
                }

                rtbOutput.AppendText(deliverable.GenerateQuoteSummary() + "\n\n");
                rtbOutput.SelectionStart = rtbOutput.Text.Length;
                rtbOutput.ScrollToCaret();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }

    // =========================================================================
    // PART 3: APPLICATION ENTRY POINT (REPLACES PROGRAM.CS)
    // =========================================================================
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new ScribeFlowDashboard());
        }
    }
}