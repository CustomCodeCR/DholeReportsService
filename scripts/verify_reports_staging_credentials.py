#!/usr/bin/env python3
"""Fail closed on missing, short, reused or mismatched Reports credentials."""
import json
import sys
from pathlib import Path

CAPABILITIES = ("Template", "QuoteGroup", "Tabular")

def validate(reports, clients):
    keys = [reports.get("Reports__InternalKeys__" + cap) for cap in CAPABILITIES]
    for cap, key in zip(CAPABILITIES, keys):
        if not isinstance(key, str) or len(key) < 32:
            raise ValueError("Reports " + cap + " credential missing or too short")
        for client in clients:
            if client.get("Reports__Client__InternalKeys__" + cap) != key:
                raise ValueError("Reports/Pricing " + cap + " credential mismatch")
    if len(set(keys)) != len(keys):
        raise ValueError("Reports credentials must be distinct")

def env(container):
    return dict(item.split("=", 1) for item in container["Config"]["Env"] if "=" in item)

def self_test():
    workflow = Path(".github/workflows/deploy-staging.yml").read_text()
    assert "git clone --depth 1 --branch develop https://github.com/CustomCodeCR/DholeSystem.git" in workflow
    assert "git clone --depth 1 --branch master https://github.com/CustomCodeCR/DholeSystem.git" not in workflow
    assert "if: github.ref == 'refs/heads/develop' && github.event_name != 'pull_request'" in workflow
    assert workflow.index("Validate Reports credential mappings before replacement") < workflow.index("Deploy Reports API staging")
    r = {"Reports__InternalKeys__" + cap: str(i) * 32 for i, cap in enumerate(CAPABILITIES)}
    p = {k.replace("Reports__InternalKeys__", "Reports__Client__InternalKeys__"): v for k, v in r.items()}
    validate(r, [p, p])
    bad = [
        ({}, [p]),
        (r, [{}]),
        ({**r, "Reports__InternalKeys__Template": "short"}, [p]),
        (dict.fromkeys(r, "a" * 32), [dict.fromkeys(p, "a" * 32)]),
    ]
    for reports, clients in bad:
        try:
            validate(reports, clients)
        except ValueError:
            continue
        raise AssertionError("Invalid credentials accepted")
    print("PASS: staging branch isolation and credential regression tests")

if __name__ == "__main__":
    if "--self-test" in sys.argv:
        self_test()
    else:
        try:
            data = json.load(sys.stdin)
            if "--runtime" in sys.argv:
                validate(env(data[0]), [env(data[1])])
            else:
                services = data["services"]
                validate(services["reports-api"]["environment"],
                         [services[name]["environment"] for name in ("pricing-api", "pricing-workers")])
        except (ValueError, KeyError, IndexError, TypeError):
            # Never log rendered Compose, docker inspect, or exception payloads.
            print("::error::Reports credential validation failed (missing, short, reused or mismatched credentials; values not logged)", file=sys.stderr)
            sys.exit(1)
        print("PASS: distinct Reports credentials match Pricing (values not logged)")
