using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(NeurogenClient.Startup))]
namespace NeurogenClient
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
