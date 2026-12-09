#!/usr/bin/env python3
"""Exercise XLSX exports only inside smoke.sh's disposable Linux Compose stack."""
import io
import json
import os
from pathlib import Path
import platform
import posixpath
import re
import secrets
import subprocess
import sys
import uuid
import xml.etree.ElementTree as ET
import zipfile


SHEETS = ["班級學習歷程總覽", "各階段分類涵蓋統計", "階段版本歷程", "作業繳交及審閱歷程", "測驗紀錄", "一般作業紀錄", "報表資訊及欄位說明"]
MIME = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
NS = {"s": "http://schemas.openxmlformats.org/spreadsheetml/2006/main",
      "r": "http://schemas.openxmlformats.org/officeDocument/2006/relationships"}


def require(condition, message):
    if not condition:
        raise RuntimeError(message)


def validate_workbook(payload):
    """Validate actual download bytes with the standard library, without Excel/fonts."""
    with zipfile.ZipFile(io.BytesIO(payload)) as archive:
        book = ET.fromstring(archive.read("xl/workbook.xml"))
        sheets = book.findall("s:sheets/s:sheet", NS)
        require([sheet.get("name") for sheet in sheets] == SHEETS, "Unexpected XLSX worksheets.")
        relationships = ET.fromstring(archive.read("xl/_rels/workbook.xml.rels"))
        targets = {item.get("Id"): item.get("Target") for item in relationships}
        shared = []
        if "xl/sharedStrings.xml" in archive.namelist():
            shared = ["".join(item.itertext()) for item in ET.fromstring(archive.read("xl/sharedStrings.xml"))]

        def value(cell):
            if cell.get("t") == "inlineStr":
                return "".join(cell.find("s:is", NS).itertext())
            text = cell.findtext("s:v", "", NS)
            return shared[int(text)] if cell.get("t") == "s" else text

        documents = []
        for sheet in sheets:
            target = targets[sheet.get("{" + NS["r"] + "}id")]
            name = target.lstrip("/") if target.startswith("/") else posixpath.normpath("xl/" + target)
            require(name.startswith("xl/worksheets/") and ".." not in name.split("/"), "Unexpected worksheet path.")
            document = ET.fromstring(archive.read(name))
            require(document.find("s:autoFilter", NS) is not None, "Missing worksheet filter.")
            pane = document.find("s:sheetViews/s:sheetView/s:pane", NS)
            require(pane is not None and pane.get("ySplit") == "1" and pane.get("state", "").startswith("frozen"), "Missing frozen header.")
            require(document.find("s:mergeCells", NS) is None, "Unexpected merged cells.")
            require(not document.findall(".//s:f", NS) and not document.findall(".//s:hyperlink", NS), "Unexpected formulas or hyperlinks.")
            documents.append(document)
        require(not any("externallink" in name.lower() for name in archive.namelist()), "Unexpected external workbook link.")

        rows = documents[0].findall("s:sheetData/s:row", NS)
        require(len(rows) == 2, "Expected one synthetic student, including the empty-history row.")
        columns = {value(cell): re.sub(r"\d+$", "", cell.get("r")) for cell in rows[0]}
        values = {cell.get("r"): cell for cell in rows[1]}
        number = values[columns["學號"] + "2"]
        require(number.get("t") in ("s", "inlineStr") and value(number) == "000123", "Student number lost its text type or leading zeroes.")
        for header in ("總版本數", "正式繳交次數"):
            cell = values[columns[header] + "2"]
            require(cell.get("t", "n") == "n" and float(value(cell)) == 0, "Empty-history counts are not numeric zeroes.")

        generated = None
        for row in documents[SHEETS.index("報表資訊及欄位說明")].findall("s:sheetData/s:row", NS):
            cells = list(row)
            if cells and value(cells[0]) == "報表產生時間":
                generated = cells[1]
        require(generated is not None and generated.get("t", "n") == "n" and float(value(generated)) > 0, "Report time is not a native Excel date.")
        styles = ET.fromstring(archive.read("xl/styles.xml"))
        formats = {item.get("numFmtId"): item.get("formatCode", "") for item in styles.findall("s:numFmts/s:numFmt", NS)}
        cell_formats = styles.findall("s:cellXfs/s:xf", NS)
        format_id = cell_formats[int(generated.get("s", "0"))].get("numFmtId", "0")
        require(format_id in {str(n) for n in range(14, 23)} or "yy" in formats.get(format_id, "").lower(), "Report time lacks an Excel date format.")


def main():
    require(platform.system() == "Linux", "Run this runtime check on Linux through smoke.sh.")
    require(len(sys.argv) == 2, "Pass smoke.sh's disposable scratch directory.")
    root = Path(__file__).resolve().parents[2]
    scratch = Path(sys.argv[1]).resolve()
    require(scratch.parent == root / ".codex-build" and scratch.name.startswith("docker-smoke.") and scratch.is_dir(), "Refusing a non-smoke scratch directory.")
    project = os.environ.get("COMPOSE_PROJECT_NAME", "")
    require(re.fullmatch(r"csmu-docker-smoke-[a-z0-9_-]+", project) is not None, "Refusing a non-smoke Compose project.")
    require(Path(os.environ.get("COMPOSE_FILE", "")).resolve() == root / "compose.yaml", "Refusing a Compose override.")
    token_path = Path(os.environ.get("PORTAL_BOOTSTRAP_TOKEN_FILE", "")).resolve()
    require(token_path == scratch / "secrets" / "portal_bootstrap_token" and token_path.is_file(), "Refusing a bootstrap token outside this smoke run.")
    compose = ["docker", "compose", "--project-directory", str(root), "-f", str(root / "compose.yaml"), "-p", project, "exec", "-T", "web"]
    cookie = "/tmp/csmu-learning-export-" + uuid.uuid4().hex + ".cookies"
    csrf = None

    def quote(text):
        return '"' + text.replace("\\", "\\\\").replace('"', '\\"').replace("\n", "\\n").replace("\r", "\\r").replace("\t", "\\t") + '"'

    def request(method, path, body=None, binary=False):
        require(path.startswith("/api/") and "\n" not in path, "Unexpected API path.")
        config = ["silent", "show-error", "ipv4", "connect-timeout = 10", "max-time = 90",
                  "url = " + quote("http://localhost:8080" + path), "request = " + quote(method),
                  "cookie = " + quote(cookie), "cookie-jar = " + quote(cookie),
                  'header = "X-Forwarded-For: 127.0.0.1"', 'header = "X-Forwarded-Proto: https"',
                  'write-out = "\\n%{http_code}\\n%{content_type}"']
        if method != "GET":
            require(bool(csrf), "Missing anti-forgery token.")
            config.append("header = " + quote("X-CSRF-TOKEN: " + csrf))
        if body is not None:
            config += ['header = "Content-Type: application/json"', "data-binary = " + quote(json.dumps(body, ensure_ascii=False))]
        # Passwords, setup/CSRF tokens and JSON bodies travel only over stdin;
        # never place them in argv, files, failure messages or process output.
        result = subprocess.run(compose + ["sh", "-c", "umask 077; exec curl -q --config -"],
                                input=("\n".join(config) + "\n").encode(), capture_output=True, timeout=120)
        require(result.returncode == 0, "Container HTTP request failed (details withheld).")
        chunks = result.stdout.rsplit(b"\n", 2)
        require(len(chunks) == 3 and chunks[1].isdigit(), "Invalid container HTTP result.")
        payload, status, content_type = chunks
        require(200 <= int(status) < 300, "Smoke API request returned HTTP " + status.decode() + ".")
        if binary:
            require(content_type.decode().split(";")[0] == MIME, "Export returned an unexpected content type.")
            return payload
        return json.loads(payload) if payload else None

    try:
        # This refusal is before reading the setup secret or making any mutation.
        session = request("GET", "/api/auth/session")
        require(session.get("needsSetup") is True and session.get("user") is None, "Refusing initialization: this stack already has users.")
        csrf = request("GET", "/api/auth/csrf")["token"]
        password = "Smoke-" + secrets.token_urlsafe(32) + "!9a"
        request("POST", "/api/auth/bootstrap", {"email": "teacher@smoke.invalid", "password": password,
                "displayName": "Linux 合成教師", "setupToken": token_path.read_text().strip()})
        csrf = request("GET", "/api/auth/csrf")["token"]
        student = request("POST", "/api/accounts", {"email": "student@smoke.invalid", "password": "Student-" + secrets.token_urlsafe(32) + "!9a",
                "displayName": "Linux 合成學生", "studentNumber": "000123", "role": "Member"})
        course = request("POST", "/api/courses", {"code": "LINUX-XLSX", "title": "Linux 合成個案課程", "termCode": "smoke"})
        course_id, student_id = str(uuid.UUID(course["id"])), str(uuid.UUID(student["id"]))
        request("POST", "/api/courses/" + course_id + "/activate")
        request("PUT", "/api/courses/" + course_id + "/case-analysis/settings", {"enabled": True})
        request("POST", "/api/courses/" + course_id + "/members", {"userId": student_id, "courseRole": "student"})
        endpoint = "/api/courses/" + course_id + "/case-analysis/learning-export"
        for name, query in (("class", "?status=all"), ("individual", "?studentId=" + student_id)):
            payload = request("GET", endpoint + query, binary=True)
            validate_workbook(payload)
            (scratch / (name + "-learning.xlsx")).write_bytes(payload)
        print("Linux runtime class and individual XLSX downloads validated: seven sheets, text student number, numeric counts, native date, filters/freeze; no formulas or LLM calls.")
    finally:
        # Exact generated cookie path only; the parent smoke trap owns volumes.
        subprocess.run(compose + ["rm", "-f", "--", cookie], capture_output=True, timeout=30)


if __name__ == "__main__":
    try:
        main()
    except RuntimeError as error:
        # Only our fixed validation messages; never include captured HTTP data.
        print("Disposable Linux Excel check failed: " + str(error), file=sys.stderr)
        sys.exit(1)
    except Exception:
        # Never dump HTTP payloads, setup tokens, request configs or cookie state.
        print("Disposable Linux Excel check failed; no credentials or response bodies were logged.", file=sys.stderr)
        sys.exit(1)
