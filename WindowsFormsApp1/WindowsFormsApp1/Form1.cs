using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Newtonsoft.Json;


namespace WindowsFormsApp1
{
    public class RocData
    {
        public List<double> fpr { get; set; }
        public List<double> tpr { get; set; }
        public double auc { get; set; }
    }

    public class ModelMetrics
    {
        public double accuracy { get; set; }
        public double auc { get; set; }
        public RocData roc { get; set; }
    }

    public class MetricsResponse
    {
        public bool ok { get; set; }
        public string best_model_name { get; set; }
        public Dictionary<string, ModelMetrics> models { get; set; }
    }

    public partial class Form1 : Form
    {   

        public Form1()
        {
            InitializeComponent();
        }
        
        /// <summary>
        /// Verilen Chart kontrolüne ROC Curve çizer
        /// </summary>
        private void DrawRocCurve(Chart chart, List<double> fpr, List<double> tpr, string modelName, double auc)
        {
            chart.Series.Clear();
            chart.ChartAreas.Clear();

            // ChartArea oluştur
            var chartArea = new ChartArea("MainArea");
            chartArea.AxisX.Title = "False Positive Rate (FPR)";
            chartArea.AxisY.Title = "True Positive Rate (TPR)";
            chartArea.AxisX.Minimum = 0;
            chartArea.AxisX.Maximum = 1;
            chartArea.AxisY.Minimum = 0;
            chartArea.AxisY.Maximum = 1;
            chartArea.AxisX.MajorGrid.LineColor = Color.LightGray;
            chartArea.AxisY.MajorGrid.LineColor = Color.LightGray;
            chart.ChartAreas.Add(chartArea);

            // ROC Curve serisi
            var rocSeries = new Series($"ROC Curve (AUC={auc:0.000})")
            {
                ChartType = SeriesChartType.Line,
                BorderWidth = 3,
                Color = Color.Blue
            };

            for (int i = 0; i < fpr.Count; i++)
            {
                rocSeries.Points.AddXY(fpr[i], tpr[i]);
            }

            // Diagonal çizgi (random classifier)
            var diagonalSeries = new Series("Random Classifier")
            {
                ChartType = SeriesChartType.Line,
                BorderWidth = 2,
                BorderDashStyle = ChartDashStyle.Dash,
                Color = Color.Red
            };
            diagonalSeries.Points.AddXY(0, 0);
            diagonalSeries.Points.AddXY(1, 1);

            chart.Series.Add(rocSeries);
            chart.Series.Add(diagonalSeries);

            // Legend
            chart.Legends.Clear();
            var legend = new Legend("Legend1");
            legend.Docking = Docking.Bottom;
            chart.Legends.Add(legend);
        }

        // Uses python from PATH, or the executable named in RISKCER_PYTHON.
        private static string PythonExe()
        {
            string custom = Environment.GetEnvironmentVariable("RISKCER_PYTHON");
            return string.IsNullOrWhiteSpace(custom) ? "python" : custom;
        }

        private string PythonTahminCagir(
    double r, double a, double comp, double conc, double cp)
        {
            string pythonExe = PythonExe();

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string workingDir = Path.Combine(baseDir, "ml");
            string scriptName = "main_app.py";

            if (!Directory.Exists(workingDir))
                throw new Exception("ml klasörü bulunamadı: " + workingDir);

            if (!File.Exists(Path.Combine(workingDir, scriptName)))
                throw new Exception("main_app.py bulunamadı: " +
                    Path.Combine(workingDir, scriptName));

            // ✅ 5 parametre
            string arguments =
                $"{scriptName} {r.ToString(CultureInfo.InvariantCulture)} " +
                $"{a.ToString(CultureInfo.InvariantCulture)} " +
                $"{comp.ToString(CultureInfo.InvariantCulture)} " +
                $"{conc.ToString(CultureInfo.InvariantCulture)} " +
                $"{cp.ToString(CultureInfo.InvariantCulture)}";

            var psi = new ProcessStartInfo
            {
                FileName = pythonExe,
                Arguments = arguments,
                WorkingDirectory = workingDir,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using (var process = Process.Start(psi))
            {
                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();
                process.WaitForExit();

                if (!string.IsNullOrWhiteSpace(error))
                    throw new Exception(error);

                return output;
            }
        }

        private void GrafikCiz(Dictionary<string, double> olasiliklar)
        {
            chartOlasiliklar.Series.Clear();
            var seri = new Series("Kanser Olasılığı (%)")
            {
                ChartType = SeriesChartType.Column
            };

            foreach (var kv in olasiliklar)
            {
                seri.Points.AddXY(kv.Key, kv.Value * 100);
            }

            chartOlasiliklar.Series.Add(seri);
            chartOlasiliklar.ChartAreas[0].AxisY.Title = "Olasılık (%)";
        }

        private void btnTahminEt_Click(object sender, EventArgs e)
        {
            try
            {
                double r = double.Parse(txtRadiusMean.Text, CultureInfo.InvariantCulture);
                double a = double.Parse(txtAreaMean.Text, CultureInfo.InvariantCulture);
                double comp = double.Parse(txtCompactnessMean.Text, CultureInfo.InvariantCulture);
                double conc = double.Parse(txtConcavityMean.Text, CultureInfo.InvariantCulture);
                double cp = double.Parse(txtConcavePointsMean.Text, CultureInfo.InvariantCulture);

                // ✅ 5 parametre
                string json = PythonTahminCagir(r, a, comp, conc, cp);

                // JSON → NESNE
                TahminSonucu sonuc =
                    Newtonsoft.Json.JsonConvert.DeserializeObject<TahminSonucu>(json);

               

                lblKanserRiski.Text = $"Kanser Riski: %{sonuc.cancer_prob * 100:0.00}";
                lblKullanilanAlgoritma.Text = $"Kullanılan Algoritma: {sonuc.best_model}";
                lblModelMetrikleri.Text =
                    $"Accuracy: {sonuc.best_accuracy:0.000} | ROC/AUC: {sonuc.best_auc:0.000}";

                lblTani.Text = sonuc.best_pred == 1
                    ? "TANI: RİSKLİ (Malignant)"
                    : "TANI: TEMİZ (Benign)";

                lblTani.ForeColor = sonuc.best_pred == 1
                    ? Color.Red
                    : Color.Green;  

                GrafikCiz(sonuc.all_probs);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "GERÇEK HATA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            foreach (Control c in groupBoxHastaOlcumleri.Controls)
                if (c is TextBox) c.Text = "";

            lblKanserRiski.Text = "Kanser Riski: -";
            lblKullanilanAlgoritma.Text = "Kullanılan Algoritma: -";
            lblModelMetrikleri.Text = "Accuracy: - | ROC/AUC: -";
            lblTani.Text = "TANI: -";

            chartOlasiliklar.Series.Clear();
        }
        /// <summary>
        /// artifacts/metrics.json dosyasını okur ve tüm tab'lardaki grafikleri günceller
        /// </summary>
        private void LoadAndDisplayMetrics()
        {
            try
            {
                // ✅ Python'dan doğrudan JSON al
                string pythonExe = PythonExe();
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string workingDir = Path.Combine(baseDir, "ml");
                string scriptName = "main_app.py";

                var psi = new ProcessStartInfo
                {
                    FileName = pythonExe,
                    Arguments = $"{scriptName} export_metrics",
                    WorkingDirectory = workingDir,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                string json;
                using (var process = Process.Start(psi))
                {
                    json = process.StandardOutput.ReadToEnd();
                    string error = process.StandardError.ReadToEnd();
                    process.WaitForExit();

                    // ✅ Sadece kritik hatalarda exception at
                    if (process.ExitCode != 0)
                        throw new Exception($"Python hatası (Exit Code: {process.ExitCode})\n{error}");
                }

                // ✅ JSON temizleme: Ekstra whitespace ve satır sonları kaldır
                json = json.Trim();

                // ✅ DEBUG: İlk 200 karakteri göster (gerekirse aktif et)
                // MessageBox.Show(json.Substring(0, Math.Min(200, json.Length)), "DEBUG - JSON");

                // ✅ JSON Deserialize
                MetricsResponse metrics = null;
                try
                {
                    metrics = JsonConvert.DeserializeObject<MetricsResponse>(json);
                }
                catch (JsonException jsonEx)
                {
                    // ✅ JSON parse hatası detayı
                    MessageBox.Show(
                        $"JSON Parse Hatası:\n\n{jsonEx.Message}\n\nJSON İçeriği (ilk 500 karakter):\n{json.Substring(0, Math.Min(500, json.Length))}",
                        "JSON Hatası",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    return;
                }

                if (!metrics.ok || metrics.models == null)
                {
                    throw new Exception("JSON formatı hatalı");
                }

                // ✅ XGBoost Tab
                if (metrics.models.ContainsKey("XGBoost"))
                {
                    var m = metrics.models["XGBoost"];
                    DrawRocCurve(chartXGBoost, m.roc.fpr, m.roc.tpr, "XGBoost", m.roc.auc);
                    lblXGBoostAccuracy.Text = $"Accuracy: {m.accuracy:0.000}";
                    lblXGBoostAUC.Text = $"ROC/AUC: {m.auc:0.000}";
                }

                // ✅ Random Forest Tab
                if (metrics.models.ContainsKey("Random Forest"))
                {
                    var m = metrics.models["Random Forest"];
                    DrawRocCurve(chartRandomForest, m.roc.fpr, m.roc.tpr, "Random Forest", m.roc.auc);
                    lblRandomForestAccuracy.Text = $"Accuracy: {m.accuracy:0.000}";
                    lblRandomForestAUC.Text = $"ROC/AUC: {m.auc:0.000}";
                }

                // ✅ KNN Tab
                if (metrics.models.ContainsKey("KNN"))
                {
                    var m = metrics.models["KNN"];
                    DrawRocCurve(chartKNN, m.roc.fpr, m.roc.tpr, "KNN", m.roc.auc);
                    lblKNNAccuracy.Text = $"Accuracy: {m.accuracy:0.000}";
                    lblKNNAUC.Text = $"ROC/AUC: {m.auc:0.000}";
                }

                // ✅ Naive Bayes Tab
                if (metrics.models.ContainsKey("Naive Bayes"))
                {
                    var m = metrics.models["Naive Bayes"];
                    DrawRocCurve(chartNaiveBayes, m.roc.fpr, m.roc.tpr, "Naive Bayes", m.roc.auc);
                    lblNaiveBayesAccuracy.Text = $"Accuracy: {m.accuracy:0.000}";
                    lblNaiveBayesAUC.Text = $"ROC/AUC: {m.auc:0.000}";
                }

                MessageBox.Show(
                    "Model metrikleri başarıyla yüklendi!",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Metrikler yüklenirken hata:\n{ex.Message}",
                    "HATA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void btnMetrikleriYukle_Click(object sender, EventArgs e)
        {
            LoadAndDisplayMetrics();
        }

    }
}
