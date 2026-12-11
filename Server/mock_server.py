import argparse
import json
import math
import random
import sys
import time
from datetime import datetime
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from pathlib import Path

REPORTS_FILE = Path(__file__).with_name("reports.json")

SENSORS = [
    {"id": "temp", "name": "Температура в цеху", "unit": "°C", "min": 18, "max": 26, "base": 22.5, "noise": 0.4, "digits": 1},
    {"id": "humidity", "name": "Вологість повітря", "unit": "%", "min": 30, "max": 60, "base": 46, "noise": 1.5, "digits": 0},
    {"id": "pressure", "name": "Тиск у пневмосистемі", "unit": "бар", "min": 5.5, "max": 7.0, "base": 6.3, "noise": 0.15, "digits": 2},
    {"id": "vibration", "name": "Вібрація верстата ТВ-16", "unit": "мм/с", "min": 0, "max": 4.5, "base": 3.2, "noise": 0.5, "digits": 1},
    {"id": "spindle", "name": "Оберти шпинделя", "unit": "об/хв", "min": 50, "max": 2000, "base": 1450, "noise": 60, "digits": 0},
    {"id": "hopper", "name": "Деталей у бункері", "unit": "шт", "min": 5, "max": 30, "base": 18, "noise": 0, "digits": 0},
]


def load_reports():
    if REPORTS_FILE.exists():
        return json.loads(REPORTS_FILE.read_text(encoding="utf-8"))
    return []


def save_reports(reports):
    REPORTS_FILE.write_text(json.dumps(reports, ensure_ascii=False, indent=2), encoding="utf-8")


def read_sensors():
    t = time.time()
    result = []
    for s in SENSORS:
        if s["id"] == "hopper":
            value = 30 - int(t / 4) % 28
        else:
            value = s["base"] + math.sin(t / 7) * s["noise"] * 2 + random.uniform(-s["noise"], s["noise"])
            if s["id"] == "vibration" and int(t / 10) % 4 == 0:
                value += 2.0
        value = round(value, s["digits"]) if s["digits"] else int(round(value))
        result.append({"id": s["id"], "name": s["name"], "value": value, "unit": s["unit"], "min": s["min"], "max": s["max"]})
    return result


class Handler(BaseHTTPRequestHandler):
    delay = 0.0

    def send_json(self, code, data):
        body = json.dumps(data, ensure_ascii=False).encode("utf-8")
        self.send_response(code)
        self.send_header("Content-Type", "application/json; charset=utf-8")
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        self.wfile.write(body)

    def do_GET(self):
        time.sleep(self.delay)
        if self.path == "/api/sensors":
            reports = load_reports()
            self.send_json(200, {
                "workshop": "Механічний цех №2",
                "time": datetime.now().strftime("%H:%M:%S"),
                "sensors": read_sensors(),
                "reports_received": len(reports),
                "last_report": reports[-1]["summary"] if reports else "",
            })
        elif self.path == "/api/reports":
            self.send_json(200, {"reports": load_reports()})
        else:
            self.send_json(404, {"status": "error", "message": "not found"})

    def do_POST(self):
        time.sleep(self.delay)
        if self.path != "/api/reports":
            self.send_json(404, {"status": "error", "message": "not found"})
            return
        length = int(self.headers.get("Content-Length", 0))
        try:
            report = json.loads(self.rfile.read(length).decode("utf-8"))
        except (ValueError, UnicodeDecodeError):
            self.send_json(400, {"status": "error", "message": "invalid json"})
            return
        required = ["session_id", "operator_id", "duration_sec", "mistakes", "passed"]
        missing = [f for f in required if f not in report]
        if missing:
            self.send_json(400, {"status": "error", "message": "missing fields: " + ", ".join(missing)})
            return
        reports = load_reports()
        received = datetime.now().strftime("%Y-%m-%d %H:%M:%S")
        report_id = len(reports) + 1
        summary = "№{} оператор {}, помилок {}, {:.1f} с".format(report_id, report["operator_id"] or "-", report["mistakes"], report["duration_sec"])
        reports.append({"id": report_id, "received_at": received, "summary": summary, "report": report})
        save_reports(reports)
        print("Отримано звіт:", json.dumps(report, ensure_ascii=False))
        self.send_json(201, {"status": "ok", "id": report_id, "received_at": received})


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    parser = argparse.ArgumentParser()
    parser.add_argument("--host", default="127.0.0.1")
    parser.add_argument("--port", type=int, default=8080)
    parser.add_argument("--delay", type=float, default=0.8)
    args = parser.parse_args()
    Handler.delay = args.delay
    server = ThreadingHTTPServer((args.host, args.port), Handler)
    print("Мок-сервер датчиків: http://{}:{}".format(args.host, args.port))
    server.serve_forever()


if __name__ == "__main__":
    main()
