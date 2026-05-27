using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Playwright;

namespace ApiTests.Clients
{
    public class ImageApiClient
    {

        private readonly IAPIRequestContext request;

        public ImageApiClient(IAPIRequestContext request)
        {
            this.request = request;
        }

        public async Task<IAPIResponse> GetImages()
        {
            return await request.GetAsync("api/images");
        }
    }
}
