using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(GameRentalAndTradeInSystem.Startup))]
namespace GameRentalAndTradeInSystem
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
