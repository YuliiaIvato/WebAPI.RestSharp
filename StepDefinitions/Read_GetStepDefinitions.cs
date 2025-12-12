using NUnit.Framework;
using Reqnroll;
using RestSharp;
using System;
using System.Net;

namespace Lab3Test.StepDefinitions
{
    [Binding]
    public class Read_GetStepDefinitions
    {
        private RestClient client;
        private RestRequest request;
        private RestResponse response;

        [Given("connect to API")]
        public void GivenConnectToAPI()
        {
            client = new RestClient("https://restful-booker.herokuapp.com/");
        }

        [Given("create get request")]
        public void GivenCreateGetRequest()
        {
            request = new RestRequest("booking/5", Method.Get);
            request.AddHeader("Accept", "application/json");
        }

        [When("send request")]
        public void WhenSendRequest()
        {
            response = client.Execute(request);
        }

        [Then("response is success")]
        public void ThenResponseIsSuccess()
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

    }
}
