Test Project: Geo IP API
-----------------------------------------------------------------------------------

[Setup]
- Please replace connection strings with your Sql Server in appsettings.Development.json

[API Routing & Testing]
- Please find and import a postman collection in docs/Postman for testing
- Also you can use scalar: https://localhost:7038/scalar/v1

[API Endpoints]
- First endpoint (GET): https://localhost:7038/GeoIp/geolocation?ipAddress={ipaddress}
- Second endpoint (POST): https://localhost:7038/GeoIp/geolocations
- Third endpoint (GET): https://localhost:7038/GeoIp/geolocations/{jobid}

[Notes]
- FreeGeoIP service https://freegeoip.app redirects to https://ipbase.com/ which is not free so I used other free service: http://ip-api.com/

[Bonus]
- Background processing & monitoring using Hangfire
- URL: https://localhost:7038/jobs

-----------------------------------------------------------------------------------
