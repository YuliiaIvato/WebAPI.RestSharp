Feature: Create-Post

Scenario: Post request and receive success response
  Given connect to API
  And create post request 
  When send request
  Then response is success