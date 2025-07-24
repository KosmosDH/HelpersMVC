using Microsoft.AspNetCore.Razor.TagHelpers;

namespace HelpersMVC.Helpers.Tag
{
    [HtmlTargetElement("bootstrap-button")]
    public class BootstrapTagHelper : TagHelper
    {
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "button";
            output.Attributes.Add("class", "btn btn-primary");
        }
    }
}
