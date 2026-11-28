#!/usr/bin/env python3
"""
Orchestrator for the 10-microservice SdnMonitoring architecture. Its only
job is launching all 10 processes at (approximately) the same moment so
Group A's independently-ticking pollers derive matching wall-clock cycleIds
(see Sdn.Shared/CycleClock.cs) — it never participates in the choreography
that follows.

Run from anywhere:
    python3 scripts/start_all.py [--configuration Release]
"""

import argparse
import subprocess
import sys
from pathlib import Path

REPO_ROOT = Path(__file__).resolve().parent.parent

PROJECTS = [
    "src/RoutingRequestProcessing",
    "src/RoutingMatrix",
    "src/ChannelCapacityMatrix",
    "src/SpeedMatrix",
    "src/NetworkStructure",
    "src/SwitchIdentifier",
    "src/ChannelIdentification",
    "src/ChannelCapacity",
    "src/HostIdentifier",
    "src/TransmissionRate",
]


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--configuration", default="Debug")
    args = parser.parse_args()

    processes = []
    for project in PROJECTS:
        project_dir = REPO_ROOT / project
        print(f"*** Запуск {project_dir.name}...")
        proc = subprocess.Popen(
            ["dotnet", "run", "--no-build", "--configuration", args.configuration, "--project", str(project_dir)],
            cwd=REPO_ROOT,
        )
        processes.append((project_dir.name, proc))

    print(f"*** Усі {len(processes)} мікросервісів запущено. Ctrl+C тут зупинить оркестратор і всі дочірні процеси.")

    try:
        for _, proc in processes:
            proc.wait()
    except KeyboardInterrupt:
        print("\n*** Зупинка всіх мікросервісів...")
        for name, proc in processes:
            proc.terminate()
        for name, proc in processes:
            try:
                proc.wait(timeout=5)
            except subprocess.TimeoutExpired:
                proc.kill()
        print("*** Зупинено.")
        sys.exit(0)


if __name__ == "__main__":
    main()
