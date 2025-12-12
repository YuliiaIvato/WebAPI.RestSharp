using Lab3Test.Model;
using NUnit.Framework;
using Reqnroll;
using RestSharp;
using System;
using System.Net;

namespace Lab3Test.StepDefinitions
{
    [Binding]
    public class Update_PutStepDefinitions
    {
        private RestClient client;
        private RestRequest request;
        private RestResponse response;

        private RestRequest requestfotoken;
        private RestResponse<Token> responsefotoken;
        private string createdtoken;

        [Given("connect to API")]
        public void GivenConnectToAPI()
        {
            client = new RestClient("https://restful-booker.herokuapp.com/");
        }

        [Given("create token")]
        public void GivenCreateToken()
        {
            requestfotoken = new RestRequest("auth", Method.Post);
            requestfotoken.AddHeader("Accept", "application/json");
            var body = new ModelUsernamePass
            {
                Username = "admin",
                Password = "password123"
            };
            requestfotoken.AddJsonBody(body);
            responsefotoken = client.Execute<Token>(requestfotoken);

            Assert.That(responsefotoken.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            if (responsefotoken.Data != null)
            {
                Console.WriteLine("token = " + responsefotoken.Data.token);
                createdtoken = responsefotoken.Data.token;
            }
            else
            {
                Assert.Fail("Token was null. Response content: " + responsefotoken.Content);
            }
        }

        [Given("create put request")]
        public void GivenCreatePutRequest()
        {
            request = new RestRequest("booking/5", Method.Put);
            request.AddHeader("Accept", "application/json");
            var body = new BookingModel
            {
                firstname = "Jess",
                lastname = "Mariano",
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
            request.AddHeader("Cookie", $"token={createdtoken}");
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
