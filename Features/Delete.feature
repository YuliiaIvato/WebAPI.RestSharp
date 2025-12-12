Feature: Delete

Scenario: Delete request and receive success response
  Given connect to API
  And create token
  And create delete request 
  When send request
  Then response is success