using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ThePlanter
{
    public class BinWeevilsWebClient : WebClient
    {
        public BinWeevilsWebClient()
        {
            //HttpWebRequest.DefaultWebProxy = new WebProxy();
            this.Cookies = new CookieContainer();
            this.ResponseCookies = new CookieCollection();
        }

        public CookieContainer Cookies { get; set; }
        public CookieCollection ResponseCookies { get; private set; }

        protected override WebRequest GetWebRequest(Uri address)
        {
            var request = (HttpWebRequest)base.GetWebRequest(address);
            request.CookieContainer = Cookies;
            request.Timeout = 20 * 60 * 1000;
            request.AllowAutoRedirect = false;
            return request;
        }

        protected override WebResponse GetWebResponse(WebRequest request)
        {
            var response = (HttpWebResponse)base.GetWebResponse(request);
            this.ResponseCookies = response.Cookies;
            return response;
        }
    }
}
