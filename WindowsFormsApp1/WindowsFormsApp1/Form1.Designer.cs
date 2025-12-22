namespace WindowsFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea6 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend6 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series6 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea7 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend7 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series7 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea8 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend8 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series8 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea9 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend9 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series9 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea10 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend10 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series10 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtRadiusMean = new System.Windows.Forms.TextBox();
            this.txtAreaMean = new System.Windows.Forms.TextBox();
            this.txtCompactnessMean = new System.Windows.Forms.TextBox();
            this.txtConcavityMean = new System.Windows.Forms.TextBox();
            this.txtConcavePointsMean = new System.Windows.Forms.TextBox();
            this.btnTahminEt = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.lblSonucBaslik = new System.Windows.Forms.Label();
            this.lblKanserRiski = new System.Windows.Forms.Label();
            this.lblKullanilanAlgoritma = new System.Windows.Forms.Label();
            this.lblModelMetrikleri = new System.Windows.Forms.Label();
            this.lblTani = new System.Windows.Forms.Label();
            this.chartOlasiliklar = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.XGBoostTab = new System.Windows.Forms.TabPage();
            this.lblXGBoostAUC = new System.Windows.Forms.Label();
            this.lblXGBoostAccuracy = new System.Windows.Forms.Label();
            this.chartXGBoost = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.RandomForestTab = new System.Windows.Forms.TabPage();
            this.lblRandomForestAUC = new System.Windows.Forms.Label();
            this.lblRandomForestAccuracy = new System.Windows.Forms.Label();
            this.chartRandomForest = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.KNNTab = new System.Windows.Forms.TabPage();
            this.lblKNNAUC = new System.Windows.Forms.Label();
            this.lblKNNAccuracy = new System.Windows.Forms.Label();
            this.chartKNN = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.NaiveBayesTab = new System.Windows.Forms.TabPage();
            this.lblNaiveBayesAUC = new System.Windows.Forms.Label();
            this.lblNaiveBayesAccuracy = new System.Windows.Forms.Label();
            this.chartNaiveBayes = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.groupBoxHastaOlcumleri = new System.Windows.Forms.GroupBox();
            this.btnMetrikleriYukle = new System.Windows.Forms.Button();
            this.PictureBox = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.chartOlasiliklar)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.XGBoostTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartXGBoost)).BeginInit();
            this.RandomForestTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartRandomForest)).BeginInit();
            this.KNNTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartKNN)).BeginInit();
            this.NaiveBayesTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartNaiveBayes)).BeginInit();
            this.groupBoxHastaOlcumleri.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(19, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(112, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ortalama Yarıçap";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(19, 47);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Ortalama Alan";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(19, 78);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(121, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Ortalama Yoğunluk";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(19, 115);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(116, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Ortalama Çukurluk";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(19, 153);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(148, 16);
            this.label5.TabIndex = 4;
            this.label5.Text = "Ortalama Çukur Noktası";
            // 
            // txtRadiusMean
            // 
            this.txtRadiusMean.Location = new System.Drawing.Point(226, 16);
            this.txtRadiusMean.Name = "txtRadiusMean";
            this.txtRadiusMean.Size = new System.Drawing.Size(100, 22);
            this.txtRadiusMean.TabIndex = 6;
            // 
            // txtAreaMean
            // 
            this.txtAreaMean.Location = new System.Drawing.Point(226, 47);
            this.txtAreaMean.Name = "txtAreaMean";
            this.txtAreaMean.Size = new System.Drawing.Size(100, 22);
            this.txtAreaMean.TabIndex = 7;
            // 
            // txtCompactnessMean
            // 
            this.txtCompactnessMean.Location = new System.Drawing.Point(226, 78);
            this.txtCompactnessMean.Name = "txtCompactnessMean";
            this.txtCompactnessMean.Size = new System.Drawing.Size(100, 22);
            this.txtCompactnessMean.TabIndex = 8;
            // 
            // txtConcavityMean
            // 
            this.txtConcavityMean.Location = new System.Drawing.Point(226, 115);
            this.txtConcavityMean.Name = "txtConcavityMean";
            this.txtConcavityMean.Size = new System.Drawing.Size(100, 22);
            this.txtConcavityMean.TabIndex = 9;
            // 
            // txtConcavePointsMean
            // 
            this.txtConcavePointsMean.Location = new System.Drawing.Point(226, 153);
            this.txtConcavePointsMean.Name = "txtConcavePointsMean";
            this.txtConcavePointsMean.Size = new System.Drawing.Size(100, 22);
            this.txtConcavePointsMean.TabIndex = 10;
            // 
            // btnTahminEt
            // 
            this.btnTahminEt.Location = new System.Drawing.Point(273, 228);
            this.btnTahminEt.Name = "btnTahminEt";
            this.btnTahminEt.Size = new System.Drawing.Size(75, 23);
            this.btnTahminEt.TabIndex = 12;
            this.btnTahminEt.Text = "Hesapla";
            this.btnTahminEt.UseVisualStyleBackColor = true;
            this.btnTahminEt.Click += new System.EventHandler(this.btnTahminEt_Click);
            // 
            // btnTemizle
            // 
            this.btnTemizle.Location = new System.Drawing.Point(183, 228);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(75, 23);
            this.btnTemizle.TabIndex = 13;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.UseVisualStyleBackColor = true;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // 
            // lblSonucBaslik
            // 
            this.lblSonucBaslik.AutoSize = true;
            this.lblSonucBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSonucBaslik.Location = new System.Drawing.Point(568, 24);
            this.lblSonucBaslik.Name = "lblSonucBaslik";
            this.lblSonucBaslik.Size = new System.Drawing.Size(74, 20);
            this.lblSonucBaslik.TabIndex = 14;
            this.lblSonucBaslik.Text = "SONUÇ";
            // 
            // lblKanserRiski
            // 
            this.lblKanserRiski.AutoSize = true;
            this.lblKanserRiski.Location = new System.Drawing.Point(555, 59);
            this.lblKanserRiski.Name = "lblKanserRiski";
            this.lblKanserRiski.Size = new System.Drawing.Size(108, 16);
            this.lblKanserRiski.TabIndex = 15;
            this.lblKanserRiski.Text = "Kanser Riski: %--";
            // 
            // lblKullanilanAlgoritma
            // 
            this.lblKullanilanAlgoritma.AutoSize = true;
            this.lblKullanilanAlgoritma.Location = new System.Drawing.Point(543, 90);
            this.lblKullanilanAlgoritma.Name = "lblKullanilanAlgoritma";
            this.lblKullanilanAlgoritma.Size = new System.Drawing.Size(134, 16);
            this.lblKullanilanAlgoritma.TabIndex = 16;
            this.lblKullanilanAlgoritma.Text = "Kullanılan Algoritma: -";
            // 
            // lblModelMetrikleri
            // 
            this.lblModelMetrikleri.AutoSize = true;
            this.lblModelMetrikleri.Location = new System.Drawing.Point(527, 127);
            this.lblModelMetrikleri.Name = "lblModelMetrikleri";
            this.lblModelMetrikleri.Size = new System.Drawing.Size(150, 16);
            this.lblModelMetrikleri.TabIndex = 17;
            this.lblModelMetrikleri.Text = "Accuracy: -, ROC/AUC: -";
            // 
            // lblTani
            // 
            this.lblTani.AutoSize = true;
            this.lblTani.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTani.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblTani.Location = new System.Drawing.Point(568, 165);
            this.lblTani.Name = "lblTani";
            this.lblTani.Size = new System.Drawing.Size(69, 20);
            this.lblTani.TabIndex = 18;
            this.lblTani.Text = "TANI: -";
            // 
            // chartOlasiliklar
            // 
            chartArea6.Name = "ChartArea1";
            this.chartOlasiliklar.ChartAreas.Add(chartArea6);
            legend6.Name = "Legend1";
            this.chartOlasiliklar.Legends.Add(legend6);
            this.chartOlasiliklar.Location = new System.Drawing.Point(12, 279);
            this.chartOlasiliklar.Name = "chartOlasiliklar";
            series6.ChartArea = "ChartArea1";
            series6.Legend = "Legend1";
            series6.Name = "Series1";
            this.chartOlasiliklar.Series.Add(series6);
            this.chartOlasiliklar.Size = new System.Drawing.Size(625, 516);
            this.chartOlasiliklar.TabIndex = 19;
            this.chartOlasiliklar.Text = "chart1";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.XGBoostTab);
            this.tabControl1.Controls.Add(this.RandomForestTab);
            this.tabControl1.Controls.Add(this.KNNTab);
            this.tabControl1.Controls.Add(this.NaiveBayesTab);
            this.tabControl1.Location = new System.Drawing.Point(643, 254);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(623, 532);
            this.tabControl1.TabIndex = 21;
            // 
            // XGBoostTab
            // 
            this.XGBoostTab.Controls.Add(this.lblXGBoostAUC);
            this.XGBoostTab.Controls.Add(this.lblXGBoostAccuracy);
            this.XGBoostTab.Controls.Add(this.chartXGBoost);
            this.XGBoostTab.Location = new System.Drawing.Point(4, 25);
            this.XGBoostTab.Name = "XGBoostTab";
            this.XGBoostTab.Padding = new System.Windows.Forms.Padding(3);
            this.XGBoostTab.Size = new System.Drawing.Size(615, 503);
            this.XGBoostTab.TabIndex = 0;
            this.XGBoostTab.Text = "XGBoost Confusion Matrix";
            this.XGBoostTab.UseVisualStyleBackColor = true;
            // 
            // lblXGBoostAUC
            // 
            this.lblXGBoostAUC.AutoSize = true;
            this.lblXGBoostAUC.Location = new System.Drawing.Point(394, 58);
            this.lblXGBoostAUC.Name = "lblXGBoostAUC";
            this.lblXGBoostAUC.Size = new System.Drawing.Size(88, 16);
            this.lblXGBoostAUC.TabIndex = 3;
            this.lblXGBoostAUC.Text = "AUC SKORU:";
            // 
            // lblXGBoostAccuracy
            // 
            this.lblXGBoostAccuracy.AutoSize = true;
            this.lblXGBoostAccuracy.Location = new System.Drawing.Point(394, 31);
            this.lblXGBoostAccuracy.Name = "lblXGBoostAccuracy";
            this.lblXGBoostAccuracy.Size = new System.Drawing.Size(87, 16);
            this.lblXGBoostAccuracy.TabIndex = 2;
            this.lblXGBoostAccuracy.Text = "ACC SKORU:";
            // 
            // chartXGBoost
            // 
            chartArea7.Name = "ChartArea1";
            this.chartXGBoost.ChartAreas.Add(chartArea7);
            legend7.Name = "Legend1";
            this.chartXGBoost.Legends.Add(legend7);
            this.chartXGBoost.Location = new System.Drawing.Point(6, 6);
            this.chartXGBoost.Name = "chartXGBoost";
            series7.ChartArea = "ChartArea1";
            series7.Legend = "Legend1";
            series7.Name = "Series1";
            this.chartXGBoost.Series.Add(series7);
            this.chartXGBoost.Size = new System.Drawing.Size(382, 312);
            this.chartXGBoost.TabIndex = 0;
            this.chartXGBoost.Text = "chart1";
            // 
            // RandomForestTab
            // 
            this.RandomForestTab.Controls.Add(this.lblRandomForestAUC);
            this.RandomForestTab.Controls.Add(this.lblRandomForestAccuracy);
            this.RandomForestTab.Controls.Add(this.chartRandomForest);
            this.RandomForestTab.Location = new System.Drawing.Point(4, 25);
            this.RandomForestTab.Name = "RandomForestTab";
            this.RandomForestTab.Padding = new System.Windows.Forms.Padding(3);
            this.RandomForestTab.Size = new System.Drawing.Size(615, 503);
            this.RandomForestTab.TabIndex = 1;
            this.RandomForestTab.Text = "Random Forest";
            this.RandomForestTab.UseVisualStyleBackColor = true;
            // 
            // lblRandomForestAUC
            // 
            this.lblRandomForestAUC.AutoSize = true;
            this.lblRandomForestAUC.Location = new System.Drawing.Point(258, 69);
            this.lblRandomForestAUC.Name = "lblRandomForestAUC";
            this.lblRandomForestAUC.Size = new System.Drawing.Size(88, 16);
            this.lblRandomForestAUC.TabIndex = 3;
            this.lblRandomForestAUC.Text = "AUC SKORU:";
            // 
            // lblRandomForestAccuracy
            // 
            this.lblRandomForestAccuracy.AutoSize = true;
            this.lblRandomForestAccuracy.Location = new System.Drawing.Point(258, 36);
            this.lblRandomForestAccuracy.Name = "lblRandomForestAccuracy";
            this.lblRandomForestAccuracy.Size = new System.Drawing.Size(87, 16);
            this.lblRandomForestAccuracy.TabIndex = 2;
            this.lblRandomForestAccuracy.Text = "ACC SKORU:";
            // 
            // chartRandomForest
            // 
            chartArea8.Name = "ChartArea1";
            this.chartRandomForest.ChartAreas.Add(chartArea8);
            legend8.Name = "Legend1";
            this.chartRandomForest.Legends.Add(legend8);
            this.chartRandomForest.Location = new System.Drawing.Point(6, 6);
            this.chartRandomForest.Name = "chartRandomForest";
            series8.ChartArea = "ChartArea1";
            series8.Legend = "Legend1";
            series8.Name = "Series1";
            this.chartRandomForest.Series.Add(series8);
            this.chartRandomForest.Size = new System.Drawing.Size(245, 186);
            this.chartRandomForest.TabIndex = 1;
            this.chartRandomForest.Text = "chart1";
            // 
            // KNNTab
            // 
            this.KNNTab.Controls.Add(this.lblKNNAUC);
            this.KNNTab.Controls.Add(this.lblKNNAccuracy);
            this.KNNTab.Controls.Add(this.chartKNN);
            this.KNNTab.Location = new System.Drawing.Point(4, 25);
            this.KNNTab.Name = "KNNTab";
            this.KNNTab.Size = new System.Drawing.Size(615, 503);
            this.KNNTab.TabIndex = 2;
            this.KNNTab.Text = "KNN";
            this.KNNTab.UseVisualStyleBackColor = true;
            // 
            // lblKNNAUC
            // 
            this.lblKNNAUC.AutoSize = true;
            this.lblKNNAUC.Location = new System.Drawing.Point(254, 63);
            this.lblKNNAUC.Name = "lblKNNAUC";
            this.lblKNNAUC.Size = new System.Drawing.Size(88, 16);
            this.lblKNNAUC.TabIndex = 3;
            this.lblKNNAUC.Text = "AUC SKORU:";
            // 
            // lblKNNAccuracy
            // 
            this.lblKNNAccuracy.AutoSize = true;
            this.lblKNNAccuracy.Location = new System.Drawing.Point(254, 21);
            this.lblKNNAccuracy.Name = "lblKNNAccuracy";
            this.lblKNNAccuracy.Size = new System.Drawing.Size(87, 16);
            this.lblKNNAccuracy.TabIndex = 2;
            this.lblKNNAccuracy.Text = "ACC SKORU:";
            // 
            // chartKNN
            // 
            chartArea9.Name = "ChartArea1";
            this.chartKNN.ChartAreas.Add(chartArea9);
            legend9.Name = "Legend1";
            this.chartKNN.Legends.Add(legend9);
            this.chartKNN.Location = new System.Drawing.Point(3, 3);
            this.chartKNN.Name = "chartKNN";
            series9.ChartArea = "ChartArea1";
            series9.Legend = "Legend1";
            series9.Name = "Series1";
            this.chartKNN.Series.Add(series9);
            this.chartKNN.Size = new System.Drawing.Size(245, 186);
            this.chartKNN.TabIndex = 1;
            this.chartKNN.Text = "chart1";
            // 
            // NaiveBayesTab
            // 
            this.NaiveBayesTab.Controls.Add(this.lblNaiveBayesAUC);
            this.NaiveBayesTab.Controls.Add(this.lblNaiveBayesAccuracy);
            this.NaiveBayesTab.Controls.Add(this.chartNaiveBayes);
            this.NaiveBayesTab.Location = new System.Drawing.Point(4, 25);
            this.NaiveBayesTab.Name = "NaiveBayesTab";
            this.NaiveBayesTab.Size = new System.Drawing.Size(615, 503);
            this.NaiveBayesTab.TabIndex = 3;
            this.NaiveBayesTab.Text = "Naive Bayes";
            this.NaiveBayesTab.UseVisualStyleBackColor = true;
            // 
            // lblNaiveBayesAUC
            // 
            this.lblNaiveBayesAUC.AutoSize = true;
            this.lblNaiveBayesAUC.Location = new System.Drawing.Point(258, 52);
            this.lblNaiveBayesAUC.Name = "lblNaiveBayesAUC";
            this.lblNaiveBayesAUC.Size = new System.Drawing.Size(88, 16);
            this.lblNaiveBayesAUC.TabIndex = 3;
            this.lblNaiveBayesAUC.Text = "AUC SKORU:";
            // 
            // lblNaiveBayesAccuracy
            // 
            this.lblNaiveBayesAccuracy.AutoSize = true;
            this.lblNaiveBayesAccuracy.Location = new System.Drawing.Point(255, 17);
            this.lblNaiveBayesAccuracy.Name = "lblNaiveBayesAccuracy";
            this.lblNaiveBayesAccuracy.Size = new System.Drawing.Size(87, 16);
            this.lblNaiveBayesAccuracy.TabIndex = 2;
            this.lblNaiveBayesAccuracy.Text = "ACC SKORU:";
            // 
            // chartNaiveBayes
            // 
            chartArea10.Name = "ChartArea1";
            this.chartNaiveBayes.ChartAreas.Add(chartArea10);
            legend10.Name = "Legend1";
            this.chartNaiveBayes.Legends.Add(legend10);
            this.chartNaiveBayes.Location = new System.Drawing.Point(3, 3);
            this.chartNaiveBayes.Name = "chartNaiveBayes";
            series10.ChartArea = "ChartArea1";
            series10.Legend = "Legend1";
            series10.Name = "Series1";
            this.chartNaiveBayes.Series.Add(series10);
            this.chartNaiveBayes.Size = new System.Drawing.Size(245, 186);
            this.chartNaiveBayes.TabIndex = 1;
            this.chartNaiveBayes.Text = "chart1";
            // 
            // groupBoxHastaOlcumleri
            // 
            this.groupBoxHastaOlcumleri.Controls.Add(this.btnTemizle);
            this.groupBoxHastaOlcumleri.Controls.Add(this.btnTahminEt);
            this.groupBoxHastaOlcumleri.Controls.Add(this.txtConcavePointsMean);
            this.groupBoxHastaOlcumleri.Controls.Add(this.txtConcavityMean);
            this.groupBoxHastaOlcumleri.Controls.Add(this.txtCompactnessMean);
            this.groupBoxHastaOlcumleri.Controls.Add(this.txtAreaMean);
            this.groupBoxHastaOlcumleri.Controls.Add(this.txtRadiusMean);
            this.groupBoxHastaOlcumleri.Controls.Add(this.label5);
            this.groupBoxHastaOlcumleri.Controls.Add(this.label4);
            this.groupBoxHastaOlcumleri.Controls.Add(this.label3);
            this.groupBoxHastaOlcumleri.Controls.Add(this.label2);
            this.groupBoxHastaOlcumleri.Controls.Add(this.label1);
            this.groupBoxHastaOlcumleri.Location = new System.Drawing.Point(22, 12);
            this.groupBoxHastaOlcumleri.Name = "groupBoxHastaOlcumleri";
            this.groupBoxHastaOlcumleri.Size = new System.Drawing.Size(391, 257);
            this.groupBoxHastaOlcumleri.TabIndex = 22;
            this.groupBoxHastaOlcumleri.TabStop = false;
            this.groupBoxHastaOlcumleri.Text = "Hücre Değerleri";
            // 
            // btnMetrikleriYukle
            // 
            this.btnMetrikleriYukle.Location = new System.Drawing.Point(643, 225);
            this.btnMetrikleriYukle.Name = "btnMetrikleriYukle";
            this.btnMetrikleriYukle.Size = new System.Drawing.Size(114, 23);
            this.btnMetrikleriYukle.TabIndex = 23;
            this.btnMetrikleriYukle.Text = "Grafikleri Yükle";
            this.btnMetrikleriYukle.UseVisualStyleBackColor = true;
            this.btnMetrikleriYukle.Click += new System.EventHandler(this.btnMetrikleriYukle_Click);
            // 
            // PictureBox
            // 
            this.PictureBox.Location = new System.Drawing.Point(1070, 606);
            this.PictureBox.Name = "PictureBox";
            this.PictureBox.Size = new System.Drawing.Size(320, 239);
            this.PictureBox.TabIndex = 20;
            this.PictureBox.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1636, 1055);
            this.Controls.Add(this.btnMetrikleriYukle);
            this.Controls.Add(this.groupBoxHastaOlcumleri);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.PictureBox);
            this.Controls.Add(this.chartOlasiliklar);
            this.Controls.Add(this.lblTani);
            this.Controls.Add(this.lblModelMetrikleri);
            this.Controls.Add(this.lblKullanilanAlgoritma);
            this.Controls.Add(this.lblKanserRiski);
            this.Controls.Add(this.lblSonucBaslik);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.chartOlasiliklar)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.XGBoostTab.ResumeLayout(false);
            this.XGBoostTab.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartXGBoost)).EndInit();
            this.RandomForestTab.ResumeLayout(false);
            this.RandomForestTab.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartRandomForest)).EndInit();
            this.KNNTab.ResumeLayout(false);
            this.KNNTab.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartKNN)).EndInit();
            this.NaiveBayesTab.ResumeLayout(false);
            this.NaiveBayesTab.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartNaiveBayes)).EndInit();
            this.groupBoxHastaOlcumleri.ResumeLayout(false);
            this.groupBoxHastaOlcumleri.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtRadiusMean;
        private System.Windows.Forms.TextBox txtAreaMean;
        private System.Windows.Forms.TextBox txtCompactnessMean;
        private System.Windows.Forms.TextBox txtConcavityMean;
        private System.Windows.Forms.TextBox txtConcavePointsMean;
        private System.Windows.Forms.Button btnTahminEt;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Label lblSonucBaslik;
        private System.Windows.Forms.Label lblKanserRiski;
        private System.Windows.Forms.Label lblKullanilanAlgoritma;
        private System.Windows.Forms.Label lblModelMetrikleri;
        private System.Windows.Forms.Label lblTani;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartOlasiliklar;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage XGBoostTab;
        private System.Windows.Forms.TabPage RandomForestTab;
        private System.Windows.Forms.TabPage KNNTab;
        private System.Windows.Forms.TabPage NaiveBayesTab;
        private System.Windows.Forms.GroupBox groupBoxHastaOlcumleri;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartXGBoost;
        private System.Windows.Forms.Label lblXGBoostAUC;
        private System.Windows.Forms.Label lblXGBoostAccuracy;
        private System.Windows.Forms.Label lblRandomForestAUC;
        private System.Windows.Forms.Label lblRandomForestAccuracy;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartRandomForest;
        private System.Windows.Forms.Label lblKNNAccuracy;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartKNN;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartNaiveBayes;
        private System.Windows.Forms.Label lblKNNAUC;
        private System.Windows.Forms.Label lblNaiveBayesAUC;
        private System.Windows.Forms.Label lblNaiveBayesAccuracy;
        private System.Windows.Forms.Button btnMetrikleriYukle;
        private System.Windows.Forms.PictureBox PictureBox;
    }
}

