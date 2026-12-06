using ANC25_WEBAPI_DLL;
using DAL_Celebrity;
using DAL_Celebrity_MSSQL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace ASPA007_1.Pages
{
    public class CelebritiesModel : PageModel
    {

        private IRepository repo;
        public string PhotoRequestPath { get; set; }
        public List<Celebrity> Celebrities { get; set; } = new List<Celebrity>();

        public CelebritiesModel(IRepository repo, IOptions<CelebritiesConfig> config)
        {
            this.repo = repo;
            this.PhotoRequestPath = config.Value.PhotosRequestPath;
        }
        public static string Test(string str) => str;

        public void OnGet()
        {
            this.Celebrities = this.repo.GetAllCelebrities();
        }
    }
}
