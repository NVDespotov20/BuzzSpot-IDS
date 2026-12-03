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



- Authentication When possible

### The backend will send email when a new alert is generated, if severity is higher than X (User Configurable) 
