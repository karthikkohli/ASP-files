using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.UI;

namespace WebApplication2
{
    public partial class Index : Page
    {
        protected async void btnGetToken_Click(object sender, EventArgs e)
        {
            try
            {
                string token = await GetTokenAsync();
                lblToken.Text = "Token: " + token;
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
            }
        }

        private async Task<string> GetTokenAsync()
        {
            using (HttpClient client = new HttpClient())
            {
                var loginRequest = new
                {
                    ClientId = "myClientId",
                    ClientSecret = "mySecret",
                    GrantType = "client_credentials"
                };

                HttpResponseMessage tokenResponse = await client.PostAsJsonAsync(
                    "http://localhost:51504/api/token",
                    loginRequest
                );

                if (!tokenResponse.IsSuccessStatusCode)
                    throw new Exception("Failed to get token");

                dynamic tokenData = await tokenResponse.Content.ReadAsAsync<dynamic>();
                return tokenData.access_token;
            }
        }
    }
}
 