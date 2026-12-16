#!/usr/bin/env python3
"""Provision only absent operation-specific Reports keys; never print secret values."""
import argparse
import os
import re
import secrets
import stat
import tempfile
from pathlib import Path

KEYS = ("DHOLE_REPORTS_TEMPLATE_KEY", "DHOLE_REPORTS_QUOTE_GROUP_KEY", "DHOLE_REPORTS_TABULAR_KEY")
PATTERN = re.compile(r"^[ \t]*(?:export[ \t]+)?(" + "|".join(KEYS) + r")[ \t]*=(.*)$")
SAFE = re.compile(r"[A-Za-z0-9_+/=.-]{32,}")

def entries(raw):
    result = {}
    for index, line in enumerate(raw.splitlines()):
        match = PATTERN.fullmatch(line)
        if not match:
            continue
        key, value = match.groups()
        if key in result:
            raise ValueError("Duplicate Reports key declaration")
        value = value.strip()
        if len(value) >= 2 and value[0] == value[-1] and value[0] in ("'", '"'):
            value = value[1:-1]
        if value and not SAFE.fullmatch(value):
            raise ValueError("Invalid existing Reports key; operator must inspect")
        result[key] = (index, value)
    values = [v for _, v in result.values() if v]
    if len(values) != len(set(values)):
        raise ValueError("Existing Reports keys are not distinct")
    return result

def provision(source, staging, apply=False):
    if source.is_symlink() or staging.is_symlink() or source.resolve() == staging.resolve():
        raise ValueError("Invalid environment sources")
    original = source.read_bytes()
    original_stat = source.stat()
    if not stat.S_ISREG(original_stat.st_mode) or original_stat.st_mode & 0o007:
        raise ValueError("Production environment source must be a protected regular file")
    raw = original.decode("utf-8")
    prod = entries(raw)
    stage = entries(staging.read_text(encoding="utf-8"))
    used = {v for _, v in prod.values() if v}
    stage_keys = {v for _, v in stage.values() if v}
    if used & stage_keys:
        raise ValueError("Production and staging Reports credentials must be independent")
    missing = [k for k in KEYS if not prod.get(k, (None, ""))[1]]
    if not missing:
        return 0
    if not apply:
        raise ValueError("Production Reports credentials are missing")
    lines = raw.splitlines(keepends=True)
    newline = "\r\n" if "\r\n" in raw else "\n"
    for key in missing:
        value = secrets.token_hex(32)
        while value in used or value in stage_keys:
            value = secrets.token_hex(32)
        used.add(value)
        entry = key + "=" + value + newline
        if key in prod:
            lines[prod[key][0]] = entry
        else:
            if lines and not lines[-1].endswith(("\n", "\r")):
                lines[-1] += newline
            lines.append(entry)
    updated = "".join(lines).encode("utf-8")
    # Same-directory atomic replacement; preserve ownership and restrictive mode.
    fd, tmp = tempfile.mkstemp(prefix=".reports-credentials-", dir=source.parent)
    try:
        with os.fdopen(fd, "wb") as out:
            os.fchmod(out.fileno(), stat.S_IMODE(original_stat.st_mode))
            temp_stat = os.fstat(out.fileno())
            if (temp_stat.st_uid, temp_stat.st_gid) != (original_stat.st_uid, original_stat.st_gid):
                os.fchown(out.fileno(), original_stat.st_uid, original_stat.st_gid)
            out.write(updated)
            out.flush()
            os.fsync(out.fileno())
        if source.read_bytes() != original or source.stat().st_ino != original_stat.st_ino:
            raise ValueError("Production environment changed concurrently")
        os.replace(tmp, source)
        dir_fd = os.open(source.parent, os.O_DIRECTORY)
        try:
            os.fsync(dir_fd)
        finally:
            os.close(dir_fd)
    finally:
        if os.path.exists(tmp):
            os.unlink(tmp)
    return len(missing)

def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--source", required=True, type=Path)
    parser.add_argument("--staging", required=True, type=Path)
    parser.add_argument("--provision-missing", action="store_true")
    args = parser.parse_args()
    try:
        count = provision(args.source, args.staging, args.provision_missing)
    except (OSError, ValueError, UnicodeError):
        # Do not expose paths, exception text, or environment contents.
        raise SystemExit("::error::Reports credential provisioning/validation failed; no secret values logged")
    print(f"Reports credential source validated; {count} missing keys provisioned (values hidden)")

if __name__ == "__main__":
    main()
