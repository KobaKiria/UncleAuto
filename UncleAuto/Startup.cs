using Microsoft.Owin;
using Owin;

[assembly: OwinStartup(typeof(UncleAuto.StartupOwin))]

namespace UncleAuto
{
    public partial class StartupOwin
    {
        public void Configuration(IAppBuilder app)
        {
            //AuthStartup.ConfigureAuth(app);
        }
    }
}
