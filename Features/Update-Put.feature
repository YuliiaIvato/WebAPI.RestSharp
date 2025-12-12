Feature: Update-Put

Scenario: Put request and receive success response
	Given connect to API
	And create token
	And create put request 
	When send request
	Then response is success
