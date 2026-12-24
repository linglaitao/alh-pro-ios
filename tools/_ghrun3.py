import re, json
h = open(r"alh-mobile/actions.html", encoding="utf-8").read()
m = re.search(r'data-target="react-app\.embeddedData">(.*?)</script>', h, re.S)
j = json.loads(m.group(1))
for r in j["payload"]["allWorkflowRunsRoute"]["workflowRuns"][:3]:
    print(r.get("runNumber"), r["state"].get("status"), r["state"].get("conclusion"), r.get("id"))
