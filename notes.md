## Engine will expose api endpoints
- GET: /alerts: -> pageNumber, pageLength -> list of alerts, totalPages
- GET: /alerts?id=: get -> id -> alert
- PUT: /alerts?id=: get -> id, alertUpdated -> success
- GET: alerts/search?q=: query -> results

- GET: /stats/totalAlerts -> totalAlerts
- GET: /stats/ruleHealth -> ruleHealth
- GET: /stats/map -> list of locations
- GET: /stats/httpTrafic -> datetimefrom, datetimeto, period(hourly, daily, weekly, monthly ...) -> list of number of http requests for timeframe
- GET: /stats/appLogs -> datetimefrom, datetimeto, period(hourly, daily, weekly, monthly ...) -> list of number of app logs for timeframe
- GET: /stats/ruleLeaderboard -> datetimefrom, datetimeto -> map of which rules are hit the most often

- GET: /rules: -> pageNumber, pageLength -> list of rules, totalPages, successCompiling
- GET: /rules?id=: -> id -> rules
- POST:/rules -> newRule -> success
- PUT: /rules?id=: -> id -> success
- DELETE: /rules?id=: -> id -> success

- GET: rules/search?q=: query -> results (TIME WILL TELL)

- GET: /health -> status

- GET: /settings -> settings
- PUT: /settings -> updatedSettings

- GET: /logs -> pageNumber, pageLength -> list of logs, totalPages
- GET: /logs?id=: -> id -> log
- GET: /logs/search?q=: query -> list of results

- GET: /traffic -> pageNumber, pageLength -> list of httpTrafic, totalPages
- GET: /traffic?id=: -> id -> httpTraffic
- GET: /traffic/search?q=: query -> list of results

- POST /api/logs or something to injest app logs from.


- Authentication When possible

### The backend will send email when a new alert is generated, if severity is higher than X (User Configurable) 


## 11.12
- use generics in rule compilation

- implement eval in IOperant. which will be used to compile the rules

- hold concrete generics in the runtime, as not reflection (optional)

- implement event handling, multithreading
- implement rule checker, 
- api

- UI

## For Jan 7
- 2-3 min demo
- filled in questionare


## Demo plan
- live demo of IDS catching attack and issuing alert
- stats
- dashboard
- more entertaining than just product showcase

- scenario -> attacker and sys admin
- admin sets up environment
- attacker showcases some some malicious scripts he's gonna try
- attacker's gonna be represented by a black hat, defender by image something


- option 2 -> admin + red team tester, admin adds new rule, texts tester to test, tester does, then the admin sees many alerts poping up.

- option 2 is the one we go with

