using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BelovedSchoolWeb.Pages
{
    public class StudentRegistrationModel : PageModel
    {
        [BindProperty]
        public string Name { get; set; }

        [BindProperty]
        public string Email { get; set; }

        public bool Submitted { get; set; }

        public void OnPost()
        {
            Submitted = true;
        }
    }
}
