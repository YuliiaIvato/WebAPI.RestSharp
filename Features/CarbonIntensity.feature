Feature: CarbonIntensity

Scenario: Get request and receive success response
	Given connect to the Carbon Intensity API API
	And create get request 
	When send request
	Then response is success
