using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq.Expressions;

namespace HelpersMVC.Helpers.Html
{
    public static class BootstrapHtmlHelper
    {
        public static IHtmlContent ColoredText(this IHtmlHelper htmlHelper, string text = "", string color = "black")
        {
            TagBuilder span = new TagBuilder("span");
            span.Attributes.Add("style", $"color: {color};");
            span.InnerHtml.Append(text);

            return span;
        }
    }
}
