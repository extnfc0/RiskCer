import json
import os

ART_DIR = "artifacts"
os.makedirs(ART_DIR, exist_ok=True)

metrics = {
    "best_model_name": best_model_name,
    "results": []
}

for _, row in results_df.iterrows():
    metrics["results"].append({
        "Model": row["Model"],
        "Accuracy": float(row["Accuracy"]),
        "AUC": float(row["AUC"])
    })

with open(os.path.join(ART_DIR, "metrics.json"), "w", encoding="utf-8") as f:
    json.dump(metrics, f, indent=4)

print("metrics.json başarıyla oluşturuldu.")
