using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace EASYPROJECT01.EASY_CALLENDER01.MODEL.WEB_MODEL.SCIENCE_VIEW_MODEL
{
  public class Science_View_Model01
  {

    [BindProperty]
    public string input01 { get; set; } = string.Empty;
    [BindProperty]
    public string StatusMessage01 { get; set; } = string.Empty;
    [BindProperty]
    public string? SelectedProject { get; set; }
    [BindProperty]
    public string? SelectedProject01 { get; set; }
    [BindProperty]
    public string label01 { get; set; } = string.Empty;
    [BindProperty]
    public string label02 { get; set; } = string.Empty;
    [BindProperty]
    public string Pickerlabel01 { get; set; } = string.Empty;
    [BindProperty]
    public string Pickerlabel02 { get; set; } = string.Empty;
    [BindProperty]
    public List<SelectListItem> ProjectOptions { get; set; } = new List<SelectListItem>();
    [BindProperty]
    public List<SelectListItem> ProjectOptions01 { get; set; } = new List<SelectListItem>();
    [BindProperty]
    public bool ShowInput01 { get; set; }
    [BindProperty]
    public bool ShowInput02 { get; set; }
    [BindProperty]
    public bool ShowInput03 { get; set; }

    [BindProperty]
    public int neutrons { get; set; }
    [BindProperty]
    public int protons { get; set; }

    [BindProperty]
    public int electons { get; set; }

    [BindProperty]
    public double atomic_mass { get; set; }

    [BindProperty]
    public int atomic_number { get; set; }

    [BindProperty]
    public string element_symboles { get; set; } = string.Empty;

    [BindProperty]
    public string element_name { get; set; } = string.Empty;


  }
}