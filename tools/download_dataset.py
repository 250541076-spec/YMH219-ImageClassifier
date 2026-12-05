"""STL-10 veri setinden kedi / köpek / kuş görüntülerini indirir.

Kaynak: STL-10 (Stanford, Coates vd. 2011), Hugging Face: tanganke/stl10
Kullanım:  python3 tools/download_dataset.py
Çıktı:     data/images/<kategori>/*.jpg  (eğitim)  ve  samples/*.jpg  (deneme)
"""
import json
import pathlib
import time
import urllib.request

API = "https://datasets-server.huggingface.co/filter?dataset=tanganke/stl10&config=default"
CLASSES = {"kus": 1, "kedi": 3, "kopek": 5}  # STL-10 etiket numaraları
TRAIN_PER_CLASS = 100
SAMPLES_PER_CLASS = 4
ROOT = pathlib.Path(__file__).resolve().parent.parent


def download(url, attempts=5):
    """Sunucu geçici hata verirse (ör. 503) birkaç kez tekrar dener."""
    for i in range(attempts):
        try:
            with urllib.request.urlopen(url, timeout=60) as r:
                return r.read()
        except Exception:
            if i == attempts - 1:
                raise
            time.sleep(3 * (i + 1))


def fetch_rows(split, label, count):
    url = f"{API}&split={split}&where=%22label%22={label}&offset=0&length={count}"
    return json.loads(download(url))["rows"]


def save(url, path):
    if not path.exists():  # yeniden çalıştırınca inenleri atla
        path.write_bytes(download(url))


for name, label in CLASSES.items():
    folder = ROOT / "data" / "images" / name
    folder.mkdir(parents=True, exist_ok=True)
    rows = fetch_rows("train", label, TRAIN_PER_CLASS)
    for i, row in enumerate(rows):
        save(row["row"]["image"]["src"], folder / f"{name}_{i:03d}.jpg")
    print(f"{name}: {len(rows)} eğitim görüntüsü")

    samples = ROOT / "samples"
    samples.mkdir(exist_ok=True)
    for i, row in enumerate(fetch_rows("test", label, SAMPLES_PER_CLASS)):
        save(row["row"]["image"]["src"], samples / f"test_{name}_{i}.jpg")

print("Tamamlandı.")
