using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BelovedSchoolWeb.Pages
{
    public class ContactModel : PageModel
    {
        [BindProperty]
        public string Name { get; set; }

        [BindProperty]
        public string Message { get; set; }

        public bool Sent { get; set; }

        public void OnPost()
        {
            Sent = true;
        }
    }
}
