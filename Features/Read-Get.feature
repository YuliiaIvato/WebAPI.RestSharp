Feature: Read-Get

Scenario: Get request and receive success response
  Given connect to API
  And create get request 
  When send request
  Then response is success



