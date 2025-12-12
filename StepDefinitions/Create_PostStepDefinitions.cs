using Lab3Test.Model;
using Newtonsoft.Json;
using NUnit.Framework;
using Reqnroll;
using RestSharp;
using System;
using System.Net;

namespace Lab3Test.StepDefinitions
{
    [Binding]
    public class Create_PostStepDefinitions
    {
        private RestClient client;
        private RestRequest request;
        private RestResponse response;

        [Given("connect to API")]
        public void GivenConnectToAPI()
        {
            client = new RestClient("https://restful-booker.herokuapp.com/");
        }

        [Given("create post request")]
        public void GivenCreatePostRequest()
        {
            request = new RestRequest("booking", Method.Post);
            request.AddHeader("Accept", "application/json");

            var body = new BookingModel
            {
                firstname = "Jim",
                lastname = "Brown",
                totalprice = 111,
                depositpaid = true,
                bookingdates = new BookingDatesModel
                {
                    checkin = "2018-01-01",
                    checkout = "2019-01-01"
                },
                additionalneeds = "Breakfast"
            };
            request.AddJsonBody(body);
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
