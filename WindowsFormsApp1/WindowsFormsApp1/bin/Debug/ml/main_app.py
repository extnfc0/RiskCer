import pandas as pd
import sys
import numpy as np
import json
import os
from sklearn.model_selection import train_test_split
from sklearn.preprocessing import StandardScaler
from sklearn.ensemble import RandomForestClassifier
from sklearn.neighbors import KNeighborsClassifier
from sklearn.naive_bayes import GaussianNB
from sklearn.metrics import accuracy_score, roc_auc_score
import joblib
from sklearn.metrics import roc_curve, auc as sk_auc, accuracy_score
BASE_DIR = os.path.dirname(os.path.abspath(__file__))

def load_and_validate_data(file_path):
    REQUIRED_FEATURES = [
        'radius_mean',
        'area_mean',
        'compactness_mean',
        'concavity_mean',
        'concave points_mean',
        
    ]
    TARGET_COLUMN = 'diagnosis'
    ALL_REQUIRED_COLUMNS = REQUIRED_FEATURES + [TARGET_COLUMN]
    
    try:
        df = pd.read_csv(file_path)
    except FileNotFoundError:
        sys.exit(f"HATA: '{file_path}' dosyası bulunamadı.")
    except Exception as e:
        sys.exit(f"HATA: Dosya okunurken beklenmedik bir sorun oluştu: {e}")

    missing_columns = [col for col in ALL_REQUIRED_COLUMNS if col not in df.columns]
    if missing_columns:
        sys.exit(f"HATA: CSV dosyasında şu sütunlar eksik: {missing_columns}")

    df = df[ALL_REQUIRED_COLUMNS]
    
    mapping = {'B': 0, 'M': 1}
    df[TARGET_COLUMN] = df[TARGET_COLUMN].map(mapping)
    
    if df[TARGET_COLUMN].isnull().any():
        invalid_rows = df[df[TARGET_COLUMN].isnull()]
        sys.exit(f"HATA: 'diagnosis' sütununda 'B' veya 'M' dışında geçersiz değerler var.\nÖrnek: {invalid_rows.head()}")

    if df.isnull().any().any():
        sys.exit("HATA: Veri setinde boş değerler (NaN) tespit edildi.")

    non_numeric_cols = []
    for col in REQUIRED_FEATURES:
        if not pd.api.types.is_numeric_dtype(df[col]):
            non_numeric_cols.append(col)
    
    if non_numeric_cols:
        sys.exit(f"HATA: Şu sütunlar sayısal olmayan veriler içeriyor: {non_numeric_cols}")
    
    return df

def preprocess_and_split(df):
    target_col = 'diagnosis'
    X = df.drop(columns=[target_col])
    y = df[target_col]
    
    X_train, X_test, y_train, y_test = train_test_split(
        X, y, 
        test_size=0.2, 
        stratify=y, 
        random_state=42
    )
    
    scaler = StandardScaler()
    scaler.fit(X_train)
    
    X_train_scaled = scaler.transform(X_train)
    X_test_scaled = scaler.transform(X_test)
    
    return X_train_scaled, X_test_scaled, y_train, y_test, scaler

def train_models(X_train, y_train):
    try:
        from xgboost import XGBClassifier
        xgboost_available = True
    except ImportError:
        xgboost_available = False
    
    models_to_train = {
        'Random Forest': RandomForestClassifier(n_estimators=100, random_state=42),
        'KNN': KNeighborsClassifier(n_neighbors=5),
        'Naive Bayes': GaussianNB()
    }
    
    if xgboost_available:
        models_to_train['XGBoost'] = XGBClassifier(use_label_encoder=False, eval_metric='logloss', random_state=42)
    
    trained_models = {}

    for name, model in models_to_train.items():
        try:
            model.fit(X_train, y_train)
            trained_models[name] = model
        except Exception as e:
            print(f"UYARI: {name} eğitilirken hata: {e}", file=sys.stderr)
    
    if not trained_models:
        raise RuntimeError("HİÇBİR MODEL EĞİTİLEMEDİ (trained_models boş)")
    
    return trained_models

def evaluate_models(trained_models, X_test, y_test):
    results_list = []
    
    for name, model in trained_models.items():
        try:
            y_pred = model.predict(X_test)
            
            if hasattr(model, "predict_proba"):
                y_proba = model.predict_proba(X_test)[:, 1]
            else:
                y_proba = None 
            
            acc = accuracy_score(y_test, y_pred)
            
            auc = 0.0
            if y_proba is not None:
                auc = roc_auc_score(y_test, y_proba)
                
            results_list.append({
                "Model": name,
                "Accuracy": acc,
                "AUC": auc
            })
            
        except Exception as e:
            print(f"UYARI: {name} değerlendirilirken hata: {e}", file=sys.stderr)

    results_df = pd.DataFrame(results_list)
    
    if not results_df.empty:
        results_df = results_df.sort_values(by="AUC", ascending=False).reset_index(drop=True)
        best_model_name = results_df.iloc[0]["Model"]
        return results_df, best_model_name
    else:
        raise RuntimeError("Hiçbir model değerlendirilemedi.")
def calculate_roc_data(trained_models, X_test, y_test):
    """
    Her model için ROC Curve noktalarını hesaplar.
    Returns: Dict[model_name, {"fpr": list, "tpr": list, "auc": float}]
    """
    roc_data = {}
    
    for name, model in trained_models.items():
        try:
            if hasattr(model, "predict_proba"):
                y_proba = model.predict_proba(X_test)[:, 1]
                fpr, tpr, _ = roc_curve(y_test, y_proba)
                auc_score = sk_auc(fpr, tpr)
                
                roc_data[name] = {
                    "fpr": fpr.tolist(),  # numpy array → list
                    "tpr": tpr.tolist(),
                    "auc": float(auc_score)
                }
            else:
                # predict_proba yoksa (nadiren)
                roc_data[name] = {
                    "fpr": [],
                    "tpr": [],
                    "auc": 0.0
                }
        except Exception as e:
            print(f"UYARI: {name} için ROC hesaplanamadı: {e}", file=sys.stderr)
            roc_data[name] = {"fpr": [], "tpr": [], "auc": 0.0}
    
    return roc_data    

def export_metrics_json(results_df, best_model_name, roc_data, art_dir):
    """
    ROC Curve verilerini de içeren metrics.json oluşturur
    """
    os.makedirs(art_dir, exist_ok=True)

    payload = {
        "ok": True,
        "best_model_name": str(best_model_name),
        "models": {}
    }

    for _, row in results_df.iterrows():
        model_name = str(row["Model"])
        
        payload["models"][model_name] = {
            "accuracy": float(row["Accuracy"]),
            "auc": float(row["AUC"]),
            "roc": roc_data.get(model_name, {"fpr": [], "tpr": [], "auc": 0.0})
        }

    metrics_path = os.path.join(art_dir, "metrics.json")
    with open(metrics_path, "w", encoding="utf-8") as f:
        json.dump(payload, f, indent=4, ensure_ascii=False)

    return metrics_path
FEATURE_NAMES = [
    'rs_adiumean',
    'area_mean',
    'compactness_mean',
    'concavity_mean',
    'concave points_mean',
]

def predict_cancer_risk(
    scaler_obj,
    models,
    best_model_name,
    radius_mean,
    area_mean,
    compactness_mean,
    concavity_mean,
    concave_points_mean
):
    input_values = [
        radius_mean,
        area_mean,
        compactness_mean,
        concavity_mean,
        concave_points_mean
    ]

    features_df = pd.DataFrame(
        [input_values],
        columns=[
            "radius_mean",
            "area_mean",
            "compactness_mean",
            "concavity_mean",
            "concave points_mean"
        ]
    )

    features_scaled = scaler_obj.transform(features_df)
    model = models[best_model_name]
    probability = model.predict_proba(features_scaled)[0][1]
    prediction = "RİSKLİ (Malignant)" if probability >= 0.5 else "TEMİZ (Benign)"

    return {
        "prediction": prediction,
        "probability": probability,
        "model": best_model_name,
        "all_probs": {
            name: mdl.predict_proba(features_scaled)[0][1]
            for name, mdl in models.items()
        }
    }


def run_ui_prediction():
    BASE_DIR = os.path.dirname(os.path.abspath(__file__))
    ART_DIR = os.path.join(BASE_DIR, "artifacts")

    with open(os.path.join(ART_DIR, "metrics.json"), "r", encoding="utf-8") as f:
        metrics_data = json.load(f)

    best_model_name = metrics_data["best_model_name"]
    
    # ✅ DÜZELTME: Yeni JSON formatına uygun okuma
    best_model_data = metrics_data["models"][best_model_name]
    BEST_ACCURACY = best_model_data["accuracy"]
    BEST_AUC = best_model_data["auc"]

    scaler_obj = joblib.load(os.path.join(ART_DIR, "scaler.pkl"))
    models = joblib.load(os.path.join(ART_DIR, "models.pkl"))

    r = float(sys.argv[1])
    a = float(sys.argv[2])
    comp = float(sys.argv[3])
    conc = float(sys.argv[4])
    cp = float(sys.argv[5])

    result = predict_cancer_risk(
        scaler_obj, models, best_model_name,
        r, a, comp, conc, cp
    )
    print(json.dumps({
        "ok": True,
        "best_model": result["model"],
        "cancer_prob": float(result["probability"]),
        "best_pred": 1 if "RİSKLİ" in result["prediction"] else 0,
        "best_accuracy": float(BEST_ACCURACY),
        "best_auc": float(BEST_AUC),
        "all_probs": {k: float(v) for k, v in result["all_probs"].items()}
    }))
def export_metrics_for_ui():
    """
    UI için metrics.json'ı stdout'a yazdırır
    """
    try:
        BASE_DIR = os.path.dirname(os.path.abspath(__file__))
        ART_DIR = os.path.join(BASE_DIR, "artifacts")
        
        metrics_path = os.path.join(ART_DIR, "metrics.json")
        
        if not os.path.exists(metrics_path):
            print(json.dumps({"ok": False, "error": "metrics.json bulunamadı"}, ensure_ascii=False))
            sys.exit(0)
        
        with open(metrics_path, "r", encoding="utf-8") as f:
            data = json.load(f)
        
        # ✅ Tek satırda, temiz JSON çıktısı
        print(json.dumps(data, ensure_ascii=False))
        sys.exit(0)
    except Exception as e:
        print(json.dumps({"ok": False, "error": str(e)}, ensure_ascii=False))
        sys.exit(1)
if __name__ == "__main__":
    if len(sys.argv) == 2 and sys.argv[1] == "export_metrics":
        export_metrics_for_ui()
    elif len(sys.argv) == 6:  # ✅ 7 değil, 6 argüman
        run_ui_prediction()
    else:
        # Eğitim modu
        df_clean = load_and_validate_data('data.csv')
        X_train_s, X_test_s, y_train, y_test, scaler_obj = preprocess_and_split(df_clean)
        models = train_models(X_train_s, y_train)
        results_table, best_model_name = evaluate_models(models, X_test_s, y_test)
        
        roc_data = calculate_roc_data(models, X_test_s, y_test)
        
        ART_DIR = os.path.join(BASE_DIR, "artifacts")
        export_metrics_json(results_table, best_model_name, roc_data, ART_DIR)
        
        os.makedirs(ART_DIR, exist_ok=True)
        joblib.dump(scaler_obj, os.path.join(ART_DIR, "scaler.pkl"))
        joblib.dump(models, os.path.join(ART_DIR, "models.pkl"))
        joblib.dump(models[best_model_name], os.path.join(ART_DIR, "best_model.pkl"))
        
        print("Eğitim tamamlandı. Modeller kaydedildi.")
