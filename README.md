# RiskCer

A small Windows desktop app that estimates whether a breast tumour measurement looks benign or malignant, and shows how four classifiers compare on the same data. It is a learning project and **not a medical tool**.

You type five measurements into the form. The app calls a Python script, which returns the predicted malignancy probability from the best model, plus accuracy and ROC charts for all four models.

## Data and question

- Data: Breast Cancer Wisconsin (Diagnostic), 569 samples (357 benign, 212 malignant), in [`ml/data.csv`](WindowsFormsApp1/WindowsFormsApp1/ml/data.csv).
- Question: how well can five cell-nucleus measurements (`radius_mean`, `area_mean`, `compactness_mean`, `concavity_mean`, `concave points_mean`) separate benign from malignant tumours, and which of four standard models does it best?

## Results

Stratified 80/20 split, `random_state=42`, so the test set has **114 samples**. The scaler is fitted on the training set only. Re-running the training script reproduces these numbers.

| Model | Accuracy (test) | ROC AUC (test) |
|---|---|---|
| Random Forest | 0.921 | 0.980 |
| KNN | 0.912 | 0.979 |
| XGBoost | 0.912 | 0.970 |
| Naive Bayes | 0.895 | 0.976 |

How much to trust the ranking: with 114 test samples, one sample is about 0.9 points of accuracy. Random Forest beats KNN and XGBoost by exactly one sample, so the four models are not clearly separated by this single split. A fair comparison would use cross-validation. The model also uses only 5 of the 30 available features.

## Run the Python part

```bash
cd WindowsFormsApp1/WindowsFormsApp1/ml
pip install -r requirements.txt
python main_app.py          # trains the models, writes artifacts/ (metrics.json, *.pkl)
python main_app.py 17.99 1001 0.2776 0.3001 0.1471   # radius, area, compactness, concavity, concave points
```

The last command prints JSON with the probability from each model. The example values are the first row of `data.csv`, a malignant case. Tested with Python 3.13, scikit-learn 1.9, pandas 3.0 and XGBoost 3.4.

## Run the Windows app

Open `WindowsFormsApp1/WindowsFormsApp1.sln` in Visual Studio, restore NuGet packages (Newtonsoft.Json) and build. The build copies `ml/main_app.py` and `ml/data.csv` next to the executable. Then:

1. Run `python main_app.py` once inside the output `ml` folder (for example `bin/Debug/ml`) to create the model files.
2. The app starts Python from your `PATH`. To use a specific interpreter, set the environment variable `RISKCER_PYTHON` to its full path.

I could not build or run the Windows app while preparing this README, so the build and copy steps are based on the project files, not on a test run. The Python script was run and checked.

## Notes

- The model files (`*.pkl`) and `artifacts/` are generated and not stored in the repo.
- The user interface is in Turkish.
