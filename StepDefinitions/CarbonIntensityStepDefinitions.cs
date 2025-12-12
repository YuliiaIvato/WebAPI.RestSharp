using System;
using NUnit.Framework;
using System.Net;
using Reqnroll;
using RestSharp;

namespace Lab3._2Test.StepDefinitions
{
    [Binding]
    public class CarbonIntensityStepDefinitions
    {
        private RestClient client;
        private RestRequest request;
        private RestResponse response;

        [Given("connect to the Carbon Intensity API API")]
        public void GivenConnectToTheCarbonIntensityAPIAPI()
        {
            client = new RestClient("https://api.carbonintensity.org.uk/");
        }

        [Given("create get request")]
        public void GivenCreateGetRequest()
        {
            request = new RestRequest("regional/scotland", Method.Get);
        }

        [When("send request")]
        public void WhenSendRequest()
        {
            response = client.Execute(request);
        }

        [Then("response is success")]
        public void ThenResponseIsSuccess()
        {
            NUnit.Framework.Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }
    }
}
