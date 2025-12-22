import pandas as pd
import sys
import numpy as np

def load_and_validate_data(file_path):
    # 1. Beklenen sütun listesi
    REQUIRED_FEATURES = [
        'radius_mean',
        'area_mean',
        'compactness_mean',
        'concavity_mean',
        'concave points_mean',
        'perimeter_worst'
    ]
    TARGET_COLUMN = 'diagnosis'
    ALL_REQUIRED_COLUMNS = REQUIRED_FEATURES + [TARGET_COLUMN]

    #print(f"Adım 1: '{file_path}' dosyası okunuyor...")
    
    try:
        # CSV Yükleme
        df = pd.read_csv(file_path)
    except FileNotFoundError:
        sys.exit(f"HATA: '{file_path}' dosyası bulunamadı.")
    except Exception as e:
        sys.exit(f"HATA: Dosya okunurken beklenmedik bir sorun oluştu: {e}")

    # 2. Sütun Varlığı Kontrolü
    missing_columns = [col for col in ALL_REQUIRED_COLUMNS if col not in df.columns]
    if missing_columns:
        sys.exit(f"HATA: CSV dosyasında şu sütunlar eksik: {missing_columns}")

    # 3. Sütun Seçimi
    df = df[ALL_REQUIRED_COLUMNS]
    #print("Adım 2: Gerekli sütunlar seçildi.")

    # 4. Target Dönüşümü (B->0, M->1)
    # Eşleşmeyen değerler NaN olur
    mapping = {'B': 0, 'M': 1}
    df[TARGET_COLUMN] = df[TARGET_COLUMN].map(mapping)
    
    # Target Dönüşüm Kontrolü
    if df[TARGET_COLUMN].isnull().any():
        invalid_rows = df[df[TARGET_COLUMN].isnull()]
        sys.exit(f"HATA: 'diagnosis' sütununda 'B' veya 'M' dışında geçersiz değerler var.\nÖrnek: {invalid_rows.head()}")

    # 5. Genel NaN ve Sayısal Tip Kontrolü
    if df.isnull().any().any():
        sys.exit("HATA: Veri setinde boş değerler (NaN) tespit edildi.")

    # Featureların hepsi sayısal olmalı (Target zaten int yapıldı)
    # Sayısal olmayanları tespit etmeye çalış
    non_numeric_cols = []
    for col in REQUIRED_FEATURES:
        if not pd.api.types.is_numeric_dtype(df[col]):
            non_numeric_cols.append(col)
    
    if non_numeric_cols:
        sys.exit(f"HATA: Şu sütunlar sayısal olmayan veriler içeriyor: {non_numeric_cols}")

    #print("Adım 3: Tüm veri doğrulamaları başarıyla geçti.")
    #print("-" * 30)
    
    return df

# --- KODUN ÇALIŞTIRILMASI ---
# Dosya yolunun 'data.csv' olduğu varsayılmıştır (yüklenen dosya)
df_clean = load_and_validate_data('data.csv')

# Sonuçları göster
#print("MODÜL 1 ÇIKTISI (İlk 5 Satır):")
#print(df_clean.head())
#print("\nVeri Bilgisi:")
#print(df_clean.info())
import numpy as np
from sklearn.model_selection import train_test_split
from sklearn.preprocessing import StandardScaler

def preprocess_and_split(df):
    # 1. X ve y Ayrımı
    target_col = 'diagnosis'
    X = df.drop(columns=[target_col])
    y = df[target_col]
    
    # 2. Train/Test Split (%80 Train, %20 Test)
    # stratify=y -> Train ve Test setlerinde kanser oranını (M/B) eşit tutar.
    X_train, X_test, y_train, y_test = train_test_split(
        X, y, 
        test_size=0.2, 
        stratify=y, 
        random_state=42
    )
    
    # 3. Scaling (Standardizasyon)
    # KRİTİK: fit() işlemi SADECE X_train üzerinde yapılır.
    scaler = StandardScaler()
    scaler.fit(X_train)  # Train verisinin ortalamasını ve sapmasını öğren
    
    # Öğrenilen parametrelerle hem Train hem Test setini dönüştür
    X_train_scaled = scaler.transform(X_train)
    X_test_scaled = scaler.transform(X_test)
    
    return X_train_scaled, X_test_scaled, y_train, y_test, scaler

# --- YÜRÜTME (Önceki modülden gelen df_clean kullanılıyor) ---
# df_clean = load_and_validate_data('data.csv') # Modül 1 çıktısı
X_train_s, X_test_s, y_train, y_test, scaler_obj = preprocess_and_split(df_clean)
import sys
from sklearn.ensemble import RandomForestClassifier
from sklearn.neighbors import KNeighborsClassifier
from sklearn.naive_bayes import GaussianNB

# XGBoost opsiyonel olabilir, yoksa hata vermeden geçmek için try-except bloğu ile import ediyoruz
try:
    from xgboost import XGBClassifier
    xgboost_available = True
except ImportError:
    xgboost_available = False
    #print("UYARI: XGBoost kütüphanesi bulunamadı. Bu model atlanacak.")

def train_models(X_train, y_train):
    #print("MODÜL 3 BAŞLIYOR: Model Eğitimi...")
    
    # 1. Modellerin Tanımlanması
    models_to_train = {
        'Random Forest': RandomForestClassifier(n_estimators=100, random_state=42),
        'KNN': KNeighborsClassifier(n_neighbors=5),
        'Naive Bayes': GaussianNB()
    }
    
    # XGBoost varsa listeye ekle
    if xgboost_available:
        pass
        # eval_metric='logloss' uyarısı almamak için açıkça belirtiyoruz
        models_to_train['XGBoost'] = XGBClassifier(use_label_encoder=False, eval_metric='logloss', random_state=42)
    
    trained_models = {}

    # 2. Eğitim Döngüsü
    for name, model in models_to_train.items():
        
            #print(f"   -> {name} eğitiliyor...", end=" ")
            model.fit(X_train, y_train)
            trained_models[name] = model
            #print("BAŞARILI.")
       
            #print(f"BAŞARISIZ. Hata: {e}")
            
    #print(f"Adım 1: Toplam {len(trained_models)} model başarıyla eğitildi.")
    #print("-" * 30)
    
    return trained_models


# --- YÜRÜTME ---
# Önceki modüllerden gelen değişkenler: X_train_s (scaled), y_train
# Not: Eğer önceki adımları tek seferde çalıştırıyorsanız bu değişkenler hafızadadır.
# Değilse, Modül 1 ve 2'nin çıktılarını kullandığımızı varsayıyoruz.

if 'X_train_s' in locals() and 'y_train' in locals():
    models = train_models(X_train_s, y_train)
    
    # Çıktı Kontrolü
    #print("\nMODÜL 3 ÇIKTILARI (Model Nesneleri):")
   
        #print(f"   - {name}: {type(model)}")

    #print("HATA: Modül 2 çıktıları (X_train_s, y_train) bulunamadı. Lütfen önce Modül 2'yi çalıştırın.")
    
from sklearn.metrics import accuracy_score, roc_auc_score

def evaluate_models(trained_models, X_test, y_test):
    #print("MODÜL 4 BAŞLIYOR: Performans Değerlendirme...")
    
    results_list = []
    
    # Her model için döngü
    for name, model in trained_models.items():
        
            # 1. Sınıf Tahmini (0 veya 1)
            y_pred = model.predict(X_test)
            
            # 2. Olasılık Tahmini (0.0 - 1.0 arası)
            # AUC hesaplaması için pozitif sınıfın (1 - M) olasılığını alıyoruz
            # predict_proba çıktısı [[olasılık_0, olasılık_1], ...] şeklindedir
            if hasattr(model, "predict_proba"):
                y_proba = model.predict_proba(X_test)[:, 1]
            else:
                # Seçtiğimiz algoritmaların hepsi bunu destekler ama genel güvenlik için:
                y_proba = None 
            
            # 3. Metriklerin Hesaplanması
            acc = accuracy_score(y_test, y_pred)
            
            auc = 0.0
            if y_proba is not None:
                auc = roc_auc_score(y_test, y_proba)
                
            # Sonuçları listeye ekle
            results_list.append({
                "Model": name,
                "Accuracy": acc,
                "AUC": auc
            })
            
       
            #print(f"HATA: {name} değerlendirilirken sorun oluştu: {e}")

    # 4. Tablo Oluşturma ve Sıralama
    results_df = pd.DataFrame(results_list)
    
    if not results_df.empty:
        # AUC skoruna göre büyükten küçüğe sırala
        results_df = results_df.sort_values(by="AUC", ascending=False).reset_index(drop=True)
        
        #print("\n--- PERFORMANS SONUÇLARI ---")
        #print(results_df)
        
        # En iyi modeli seç (Listenin başındaki)
        best_model_name = results_df.iloc[0]["Model"]
        #print(f"\nSEÇİLEN EN İYİ MODEL: {best_model_name}")
        
        return results_df, best_model_name
    else:
        #print("HATA: Hiçbir model değerlendirilemedi.")
        return None, None

# --- YÜRÜTME ---
# Gerekli değişkenler hafızada mı kontrol et
if 'models' in locals() and 'X_test_s' in locals() and 'y_test' in locals():
    results_table, best_model_name = evaluate_models(models, X_test_s, y_test)
else:
    #print("HATA: Gerekli girdiler (models, X_test_s, y_test) bulunamadı. Lütfen önce Modül 3'ü çalıştırın.")
    import numpy as np
    import sys

# Not: Bu fonksiyonun çalışması için önceki modüllerden (1-4) gelen şu nesnelerin hafızada olması gerekir:
# 1. scaler_obj (Eğitim setine fit edilmiş Scaler)
# 2. models (Eğitilmiş modeller sözlüğü)
# 3. best_model_name (En yüksek AUC skoruna sahip modelin adı)

# ==== MODÜL 5 – Canlı Tahmin Motoru (Inference) ====

# NOT: scaler_obj, models, best_model_name daha önceki modüllerden gelmiş olmalı.

FEATURE_NAMES = [
    'radius_mean',
    'area_mean',
    'compactness_mean',
    'concavity_mean',
    'concave points_mean',
    'perimeter_worst'
]

def predict_cancer_risk(radius_mean, area_mean, compactness_mean, concavity_mean, concave_points_mean, perimeter_worst):
    """
    Kullanıcıdan alınan 6 fiziksel ölçümü değerlendirip kanser riskini hesaplar.

    Bağımlılıklar:
    - Global 'scaler_obj' nesnesi (Eğitim setine fit edilmiş)
    - Global 'models' sözlüğü ve 'best_model_name' değişkeni
    """

    # 1. GİRDİ LİSTESİ (Sıralama kritik!)
    input_values = [radius_mean, area_mean, compactness_mean, concavity_mean, concave_points_mean, perimeter_worst]

    #print("\n--- ANALİZ RAPORU ---")
    #print(f"Girdiler: {input_values}")

    # 2. VALIDASYON
    if any(v < 0 for v in input_values):
        #print("HATA: Değerler negatif olamaz.")
        return None
    if not all(isinstance(v, (int, float)) for v in input_values):
        #print("HATA: Değerler sayısal olmalıdır.")
        return None

    # 3. ÖN İŞLEME (Preprocessing)
    try:
        # 🔧 DÜZELTİLEN KISIM:
        # NumPy array yerine, scaler'ın fit edildiği gibi feature isimleri taşıyan DataFrame kullanıyoruz.
        input_df = pd.DataFrame([input_values], columns=FEATURE_NAMES)

        # Eğitilmiş scaler ile ölçekle
        features_scaled = scaler_obj.transform(input_df)

    except NameError:
        return "KRİTİK HATA: 'scaler_obj' bulunamadı. Lütfen önce Modül 2'yi çalıştırın."
    except Exception as e:
        return f"ÖN İŞLEME HATASI: {e}"

    # 4. MODEL TAHMİNİ
    try:
        model = models[best_model_name]

        # Olasılık tahmini (Sınıf 1 - Malignant olma ihtimali)
        probability = model.predict_proba(features_scaled)[0][1]

        diagnosis = "RİSKLİ (Malignant)" if probability >= 0.5 else "TEMİZ (Benign)"

    except Exception as e:
        return f"TAHMİN HATASI: {e}"

    # 5. SONUÇ ÇIKTISI
    #print(f"Kullanılan Algoritma: {best_model_name}")
    #print(f"Kanser Riski: %{probability*100:.2f}")
    #print(f"SONUÇ: {diagnosis}")
    #print("-" * 30)

    return diagnosis, probability


# --- TEST ÖRNEKLERİ ---
predict_cancer_risk(
    radius_mean=11.42,
    area_mean=398.5,
    compactness_mean=0.08,
    concavity_mean=0.03,
    concave_points_mean=0.02,
    perimeter_worst=75.0
)

predict_cancer_risk(
    radius_mean=20.57,
    area_mean=1326.0,
    compactness_mean=0.16,
    concavity_mean=0.18,
    concave_points_mean=0.10,
    perimeter_worst=150.0
)
import joblib
import os

os.makedirs("artifacts", exist_ok=True)

joblib.dump(scaler_obj, "artifacts/scaler.pkl")
joblib.dump(models, "artifacts/models.pkl")
joblib.dump(models[best_model_name], "artifacts/best_model.pkl")

#print("MODELLER KAYDEDİLDİ")
import sys
import json

def run_ui_prediction():
    # sys.argv ile gelen değerleri al
    r = float(sys.argv[1])
    a = float(sys.argv[2])
    comp = float(sys.argv[3])
    conc = float(sys.argv[4])
    cp = float(sys.argv[5])
    pw = float(sys.argv[6])

    # TAHMİN YAPAN FONKSİYONUN
    result = predict_cancer_risk(
        r, a, comp, conc, cp, pw
    )

    # ❗ SADECE JSON BAS
    print(json.dumps({
        "ok": True,
        "best_model": result["model"],
        "cancer_prob": result["probability"],
        "best_pred": 1 if "RİSKLİ" in result["prediction"] else 0,
        "best_accuracy": BEST_ACCURACY,
        "best_auc": BEST_AUC,
        "all_probs": ALL_MODEL_PROBS
    }))

# 🔴 KRİTİK BLOK
if __name__ == "__main__":
    # UI'dan mı çağrıldık?
    if len(sys.argv) == 7:
        run_ui_prediction()
    else:
        # NORMAL (EĞİTİM / TEST) ÇALIŞMASI
        main_pipeline()
