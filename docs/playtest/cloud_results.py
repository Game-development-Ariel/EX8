#!/usr/bin/env python3
"""
Prints what every playtester really did, as a Markdown table, from the saves in Unity Cloud.

Usage:  python3 cloud_results.py Name1 Name2 Name3

It signs in as each player, the same way the game does (a name, and the one password of UnityAccount.cs),
and reads the "progress" item of that player from Cloud Save. It only reads: it never signs up and never saves.
A name that never played is reported as "not found".
"""
import json
import sys
import urllib.error
import urllib.request

# The Unity Cloud project of the game (ProjectSettings.asset, cloudProjectId).
PROJECT_ID = "1b19726b-09f7-4b47-bdc6-b1c93e860d9f"
# The password that goes with every name (UnityAccount.SharedPassword). It is not a secret.
SHARED_PASSWORD = "Tunnel-Light-738"
# The key of the save in Cloud Save (UnityAccount.SaveKey).
SAVE_KEY = "progress"

SIGN_IN_URL = "https://player-auth.services.api.unity.com/v1/authentication/usernamepassword/sign-in"
SAVE_URL = "https://cloud-save.services.api.unity.com/v1/data/projects/{project}/players/{player}/items?keys={key}"

SECONDS_IN_MINUTE = 60
TIMEOUT_SECONDS = 20

# The scenes in the order they are played, with the name the report uses.
STAGES = [
    ("Tutorial", "לימוד"),
    ("LevelEasy", "קלה"),
    ("LevelMedium", "בינונית"),
    ("LevelHard", "קשה"),
]


def request(url, body=None, token=None):
    """Sends one request and returns the answer as a dictionary."""
    headers = {"Content-Type": "application/json", "ProjectId": PROJECT_ID}
    if token:
        headers["Authorization"] = "Bearer " + token
    data = json.dumps(body).encode() if body is not None else None
    with urllib.request.urlopen(urllib.request.Request(url, data=data, headers=headers), timeout=TIMEOUT_SECONDS) as answer:
        return json.loads(answer.read())


def load_save(name):
    """The save of one player, or None when the name does not exist or has no save."""
    try:
        session = request(SIGN_IN_URL, {"username": name, "password": SHARED_PASSWORD})
    except urllib.error.HTTPError:
        return None
    url = SAVE_URL.format(project=PROJECT_ID, player=session["userId"], key=SAVE_KEY)
    items = request(url, token=session["idToken"]).get("results", [])
    if not items:
        return None
    value = items[0]["value"]
    return json.loads(value) if isinstance(value, str) else value


def minutes(seconds):
    return f"{seconds / SECONDS_IN_MINUTE:.1f}"


def stage_cell(record):
    """One cell of the table: tries, catches, lost days, wins and minutes of one stage."""
    if record is None or record.get("tries", 0) == 0:
        return "לא שיחק"
    cell = (f"{record['tries']} ניסיונות, {record['catches']} תפיסות, {record['daysLost']} ימים אבדו, "
            f"{record['wins']} ניצחונות, {minutes(record['secondsPlayed'])} דק'")
    if record.get("wins", 0) > 0:
        cell += f", הכי מהיר {minutes(record['fastestWinSeconds'])} דק'"
    return cell


def main(names):
    if not names:
        sys.exit(__doc__)
    print("| שחקן | שלבים שסיים | " + " | ".join(label for _, label in STAGES) + " | סך הכול דקות | סך הכול תפיסות |")
    print("|---|---|" + "---|" * (len(STAGES) + 2))
    for name in names:
        save = load_save(name)
        if save is None:
            print(f"| {name} | not found |" + " |" * (len(STAGES) + 2))
            continue
        by_stage = {record["stage"]: record for record in save.get("stages", [])}
        cells = [stage_cell(by_stage.get(scene)) for scene, _ in STAGES]
        total_seconds = sum(record.get("secondsPlayed", 0) for record in by_stage.values())
        total_catches = sum(record.get("catches", 0) for record in by_stage.values())
        print(f"| {name} | {save.get('stagesDone', 0)} | " + " | ".join(cells)
              + f" | {minutes(total_seconds)} | {total_catches} |")


if __name__ == "__main__":
    main(sys.argv[1:])
