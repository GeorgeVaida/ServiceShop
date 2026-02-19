using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using ServiceShopMobile.Models;

// To avoid conflicts with ServiceShop.Models
using Device = ServiceShopMobile.Models.Device;


namespace ServiceShopMobile.Data
{
    internal class RestService
    {
        HttpClient client;
        string BaseUrl;

        public RestService()
        {
            if (DeviceInfo.Platform == DevicePlatform.Android)
            {
                BaseUrl = "https://192.168.1.137:45455/";
            }
            else
            {
                BaseUrl = "http://localhost:5142/";
            }

            var httpClientHandler = new HttpClientHandler();
            httpClientHandler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;

            client = new HttpClient(httpClientHandler);
        }



        // ____ Login method to authenticate user and retrieve token ____
        public async Task<bool> LoginAsync(string email, string password)
        {
            var loginData = new { email = email, password = password };
            string json = JsonConvert.SerializeObject(loginData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var response = await client.PostAsync(BaseUrl + "login?useCookies=false", content);
                if (response.IsSuccessStatusCode)
                {
                    string responseContent = await response.Content.ReadAsStringAsync();
                    var tokenResponse = JsonConvert.DeserializeObject<AuthResponse>(responseContent);

                    if (tokenResponse != null)
                    {
                        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokenResponse.accessToken);
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {

                Console.WriteLine($"Login failed: {ex.Message}");
            }
            return false;
        }




        // ========================================================
        // Ticket related metods
        // ========================================================
        public async Task<List<Ticket>> GetTicketsAsync()
        {
            try
            {
                var response = await client.GetAsync(BaseUrl + "api/Tickets");
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var tickets = JsonConvert.DeserializeObject<List<Ticket>>(json);
                    return tickets;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching tickets: {ex.Message}");
            }
            return new List<Ticket>();
        }

        public async Task SaveTicketAsync(Ticket ticket, bool create)
        {
            string json = JsonConvert.SerializeObject(ticket);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            try
            {
                HttpResponseMessage response;
                if (create)
                {
                    // Create new ticket
                    response = await client.PostAsync(BaseUrl + "api/Tickets", content);
                }
                else
                {
                    // Update existing ticket
                    response = await client.PutAsync(BaseUrl + $"api/Tickets/{ticket.ID}", content);
                }
                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Error saving ticket: {response.ReasonPhrase}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving ticket: {ex.Message}");
            }
        }

        public async Task DeleteTicketAsync(int ticketId)
        {
            try
            {
                var response = await client.DeleteAsync(BaseUrl + $"api/Tickets/{ticketId}");
                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Error deleting ticket: {response.ReasonPhrase}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting ticket: {ex.Message}");
            }
        }


        // ========================================================
        // Device related metods
        // ========================================================
        public async Task<List<Device>> GetDevicesAsync()
        {
            try
            {
                var response = await client.GetAsync(BaseUrl + "api/Devices");
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var devices = JsonConvert.DeserializeObject<List<Device>>(json);
                    return devices;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching devices: {ex.Message}");
            }
            return new List<Device>();
        }

        public async Task SaveDeviceAsync(Device device, bool create)
        {
            string json = JsonConvert.SerializeObject(device);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            try
            {
                HttpResponseMessage response;
                if (create)
                {
                    // Create new device
                    response = await client.PostAsync(BaseUrl + "api/Devices", content);
                }
                else
                {
                    // Update existing device
                    response = await client.PutAsync(BaseUrl + $"api/Devices/{device.ID}", content);
                }
                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Error saving device: {response.ReasonPhrase}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving device: {ex.Message}");
            }
        }

        public async Task DeleteDeviceAsync(int deviceId)
        {
            try
            {
                var response = await client.DeleteAsync(BaseUrl + $"api/Devices/{deviceId}");
                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Error deleting device: {response.ReasonPhrase}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting device: {ex.Message}");
            }
        }



        // ____ Category related metods   ____
        public async Task<List<Category>> GetCategoriesAsync()
        {
            try
            {
                var response = await client.GetAsync(BaseUrl + "api/Categories");
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var categories = JsonConvert.DeserializeObject<List<Category>>(json);
                    return categories;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching categories: {ex.Message}");
            }
            return new List<Category>();
        }


        // ========================================================
        // ____ Customer related metods   ____
        // ========================================================
        public async Task<List<Customer>> GetCustomersAsync()
        {
            try
            {
                var response = await client.GetAsync(BaseUrl + "api/Customers");
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var customers = JsonConvert.DeserializeObject<List<Customer>>(json);
                    return customers;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching customers: {ex.Message}");
            }
            return new List<Customer>();
        }

        // ========================================================
        // ____ Service related metods   ____
        // ========================================================
        public async Task<List<Service>> GetServicesAsync()
        {
            try
            {
                var response = await client.GetAsync(BaseUrl + "api/Services");
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var services = JsonConvert.DeserializeObject<List<Service>>(json);
                    return services;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching services: {ex.Message}");
            }
            return new List<Service>();
        }

        public async Task SaveServiceAsync(Service service, bool create)
        {
            string json = JsonConvert.SerializeObject(service);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            try
            {
                HttpResponseMessage response;
                if (create)
                {
                    // Create new service
                    response = await client.PostAsync(BaseUrl + "api/Services", content);
                }
                else
                {
                    // Update existing service
                    response = await client.PutAsync(BaseUrl + $"api/Services/{service.ID}", content);
                }
                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Error saving service: {response.ReasonPhrase}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving service: {ex.Message}");
            }

        }

        public async Task DeleteServiceAsync(int serviceId)
        {
            try
            {
                var response = await client.DeleteAsync(BaseUrl + $"api/Services/{serviceId}");
                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Error deleting service: {response.ReasonPhrase}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting service: {ex.Message}");
            }
        }
    }
}
