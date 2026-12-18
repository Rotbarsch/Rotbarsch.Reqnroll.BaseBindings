Feature: Test States

Demonstrates Test State Bindings

Scenario: Pass
	Then mark the test instantly as passed with the following message:
		"""
		Passed instantly
		"""

Scenario: Fail
	Then mark the test instantly as failed with the following message:
		"""
		Failed instantly
		"""

Scenario: Inconclusive
	Then mark the test instantly as inconclusive with the following message:
		"""
		Inconclusive instantly
		"""

Scenario: Ignore
	Then mark the test instantly as ignored with the following message:
		"""
		Ignored instantly
		"""
